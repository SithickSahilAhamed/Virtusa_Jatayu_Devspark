using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/v1/finance")]
public class FinanceReviewController(InfraDb context, AuditService recorder) : FinanceOps(context, recorder)
{
    [HttpGet("review-queue"), Authorize("REVIEW_PAYMENT_REQUEST")]
    public Task<Envelope> Queue(int page = 0, int size = 20, string sort = "submittedAt,desc") => Pages.Map(db.VendorPaymentRequests.Where(r => r.Status == "SUBMITTED" || r.Status == "UNDER_FINANCIAL_REVIEW" || r.Status == "CLARIFICATION_REQUIRED").Sort(sort), page, size, RequestDto, "Finance review queue retrieved successfully");
    [HttpGet("payment-requests/{requestId}"), Authorize("REVIEW_PAYMENT_REQUEST")]
    public async Task<Envelope> Get(string requestId) => Envelope.Ok(await RequestDto(await FindRequest(requestId)), "Payment request detail retrieved successfully");
    [HttpPost("payment-requests/{requestId}/verify-invoice"), Authorize("REVIEW_PAYMENT_REQUEST")]
    public async Task<Envelope> Verify(string requestId, VerifyInvoiceRequest x)
    {
        var r = await FindRequest(requestId);
        db.Add(new InvoiceVerificationsRow { Id = NewId(), PaymentRequestId = r.Id, VerifiedBy = Actor, VerificationStatus = x.VerificationStatus, VerificationReason = x.VerificationReason, VerifiedAt = DateTimeOffset.UtcNow });
        r.FinanceReviewerId = Actor;
        r.UpdatedAt = DateTimeOffset.UtcNow;
        if (r.Status == "SUBMITTED")
            r.Status = "UNDER_FINANCIAL_REVIEW";
        await Save("INVOICE_VERIFIED", "PAYMENT_REQUEST", r.Id, $"Invoice {r.InvoiceNumber} verification recorded: {x.VerificationStatus}", x.VerificationReason);
        return Envelope.Ok(await RequestDto(r), "Invoice verification recorded successfully");
    }
    [HttpGet("payment-requests/{requestId}/decision-history"), Authorize("REVIEW_PAYMENT_REQUEST")]
    public async Task<Envelope> Decisions(string requestId) => Envelope.Ok(await History(requestId).ToListAsync(), "Decision history retrieved successfully");
    [HttpPost("payment-requests/{requestId}/decisions"), Authorize("REVIEW_PAYMENT_REQUEST")]
    public async Task<Envelope> Decide(string requestId, FinancialDecisionRequest x)
    {
        await using var tx = db.Database.CurrentTransaction == null ? await db.Database.BeginTransactionAsync() : null;
        var r = await FindRequest(requestId);
        if (r.CreatedBy == Actor)
            throw new ApiFailure("Separation of duties violation: You cannot review or approve a payment request that you submitted", 403);
        if (r.Status == "AUTHORIZED")
            throw new ApiFailure("Cannot modify a payment request that has already been AUTHORIZED");
        var d = new FinancialApprovalDecisionsRow { Id = NewId(), PaymentRequestId = r.Id, ReviewerId = Actor, ReviewerRole = Role, DecisionType = x.DecisionType, Reason = x.Reason, Comments = x.Comments, DecidedAt = DateTimeOffset.UtcNow, PreviousDecisionId = await db.FinancialApprovalDecisions.Where(x => x.PaymentRequestId == requestId).OrderByDescending(x => x.DecidedAt).Select(x => x.Id).FirstOrDefaultAsync() };
        if (x.DecisionType == "APPROVE")
        {
            var m = await Milestone(r.MilestoneId);
            var eligibility = await Evaluate(m);
            if (!eligibility.Eligible)
                throw new ApiFailure("Cannot approve payment request: Milestone is not eligible. Reason: " + eligibility.Reason);
            var amount = x.ApprovedAmount ?? r.RequestedAmount;
            CheckAmount("Approved", amount, eligibility.RemainingPayableAmount, m.Currency);
            d.ApprovedAmount = amount;
            m.Status = "PAYMENT_APPROVED";
            m.UpdatedAt = d.DecidedAt;
        }
        db.Add(d);
        r.FinanceReviewerId = Actor;
        r.DecisionReason = (x.DecisionType == "HOLD" ? "[ON HOLD]: " : "") + x.Reason;
        r.UpdatedAt = d.DecidedAt;
        r.Status = x.DecisionType switch
        {
            "APPROVE" => "APPROVED",
            "REJECT" => "REJECTED",
            "REQUEST_CLARIFICATION" => "CLARIFICATION_REQUIRED",
            "HOLD" => "UNDER_FINANCIAL_REVIEW",
            _ => throw new ApiFailure("Malformed JSON request payload or unreadable input")
        };
        await Save("FINANCIAL_DECISION_" + x.DecisionType, "PAYMENT_REQUEST", r.Id, $"Finance decision recorded: {x.DecisionType} for request {r.PaymentRequestCode}", x.Reason);
        if(tx!=null) await tx.CommitAsync();
        return Envelope.Ok(await RequestDto(r), "Financial approval decision recorded successfully");
    }
    [HttpPost("payment-requests/{requestId}/authorize"), Authorize("AUTHORIZE_PAYMENTS")]
    public async Task<Envelope> Issue(string requestId, AuthorizePaymentRequest x)
    {
        const string message = "Simulated payment authorization issued successfully";
        await using var tx = db.Database.CurrentTransaction == null ? await db.Database.BeginTransactionAsync() : null;
        var prior = await db.PaymentAuthorizations.FromSqlInterpolated($"SELECT * FROM payment_authorizations WITH (UPDLOCK,HOLDLOCK) WHERE idempotency_key={x.IdempotencyKey}").FirstOrDefaultAsync();
        if (prior != null)
            return Envelope.Ok(await Payment(prior), message);
        var r = await FindRequest(requestId);
        if (r.Status != "APPROVED")
            throw new ApiFailure($"Payment request must be in APPROVED status to authorize payment (current: {r.Status})");
        if (r.CreatedBy == Actor)
            throw new ApiFailure("Separation of duties violation: You cannot authorize a payment request that you submitted", 403);
        var m = await db.ProjectMilestones.FromSqlInterpolated($"SELECT * FROM project_milestones WITH (UPDLOCK,HOLDLOCK) WHERE id={r.MilestoneId}").SingleAsync();
        var check = await Evaluate(m);
        if (!check.Eligible)
            throw new ApiFailure("Cannot authorize payment: Milestone eligibility check failed. Reason: " + check.Reason);
        decimal amount = x.AuthorizedAmount ?? r.RequestedAmount;
        if (amount <= 0)
            throw new ApiFailure("Authorized amount must be greater than zero");
        CheckAmount("Authorized", amount, check.RemainingPayableAmount, m.Currency);
        var now = DateTimeOffset.UtcNow;
        var pa = new PaymentAuthorizationsRow { Id = NewId(), PaymentCode = $"PAY-{await Number("PAY"):D4}", PaymentRequestId = r.Id, ProjectId = m.ProjectId, MilestoneId = m.Id, VendorId = m.VendorId, AuthorizedAmount = amount, Currency = m.Currency, AuthorizationReference = Reference("AUTH-SIM-"), Status = "AUTHORIZED", SimulationDisclaimer = "SIMULATED PAYMENT — NO REAL FUNDS TRANSFERRED", AuthorizedBy = Actor, AuthorizedAt = now, IdempotencyKey = x.IdempotencyKey, CreatedAt = now };
        db.Add(pa);
        Transaction(pa, false, "Simulated payment authorization for invoice " + r.InvoiceNumber);
        r.Status = "AUTHORIZED";
        r.UpdatedAt = m.UpdatedAt = now;
        m.Status = amount >= check.RemainingPayableAmount ? "PAYMENT_APPROVED" : "PARTIALLY_PAID";
        await Save("PAYMENT_AUTHORIZED_SIMULATED", "PAYMENT_AUTHORIZATION", pa.Id, $"Simulated payment authorization issued: {pa.PaymentCode} ({pa.AuthorizationReference})", $"Amount: {pa.Currency} {amount} [SIMULATED - NO REAL FUNDS TRANSFERRED]");
        if(tx!=null) await tx.CommitAsync();
        return Envelope.Ok(await Payment(pa), message);
    }
    [HttpGet("dashboard/summary"), Authorize("VIEW_MILESTONES")]
    public async Task<Envelope> Dashboard()
    {
        var contracts = await db.VendorAgreements.AsNoTracking().ToListAsync();
        var ms = await db.ProjectMilestones.AsNoTracking().ToListAsync();
        var requests = await db.VendorPaymentRequests.AsNoTracking().ToListAsync();
        var payments = await db.PaymentAuthorizations.AsNoTracking().Where(a => a.Status == "AUTHORIZED" || a.Status == "PROCESSING" || a.Status == "SETTLED_SIMULATED").ToListAsync();
        var authorized = payments.ToLookup(a => a.MilestoneId);
        var statusBreakdown = requests.GroupBy(r => r.Status).ToDictionary(g => g.Key, g => g.Count());
        var totalMilestoneValue = ms.Sum(m => m.MilestoneValue);
        var approvedPaymentAmount = payments.Sum(a => a.AuthorizedAmount);
        var eligibleMilestoneValue = ms.Where(m => m.Status is "ELIGIBLE_FOR_PAYMENT" or "PARTIALLY_PAID").Sum(m => Math.Max(0, m.MilestoneValue - authorized[m.Id].Sum(a => a.AuthorizedAmount)));
        var projectBreakdown = (await db.Projects.AsNoTracking().ToListAsync()).Select(p =>
        {
            var totalContractValue = contracts.Where(g => g.ProjectId == p.Id).Sum(g => g.ContractValue);
            var rows = payments.Where(a => a.ProjectId == p.Id);
            var authorizedAmount = rows.Sum(a => a.AuthorizedAmount);
            return new
            {
                projectId = p.Id,
                p.ProjectName,
                p.ProjectCode,
                totalContractValue,
                authorizedAmount,
                settledAmount = rows.Where(a => a.Status == "SETTLED_SIMULATED").Sum(a => a.AuthorizedAmount),
                outstandingBalance = Math.Max(0, totalContractValue - authorizedAmount)
            };
        }).ToList();
        var vendorBreakdown = (await db.Vendors.AsNoTracking().ToListAsync()).Select(v =>
        {
            var rows = payments.Where(a => a.VendorId == v.Id);
            var approvedAmount = rows.Sum(a => a.AuthorizedAmount);
            return new
            {
                vendorId = v.Id,
                vendorName = v.CompanyName,
                v.VendorCode,
                requestedAmount = requests.Where(r => r.VendorId == v.Id).Sum(r => r.RequestedAmount),
                approvedAmount,
                settledAmount = rows.Where(a => a.Status == "SETTLED_SIMULATED").Sum(a => a.AuthorizedAmount),
                outstandingBalance = Math.Max(0, ms.Where(m => m.VendorId == v.Id).Sum(m => m.MilestoneValue) - approvedAmount)
            };
        }).ToList();
        return Envelope.Ok(new
        {
            totalContractualValue = contracts.Sum(g => g.ContractValue),
            totalMilestoneValue,
            eligibleMilestoneValue,
            pendingPaymentRequests = statusBreakdown.GetValueOrDefault("SUBMITTED"),
            requestsUnderReview = statusBreakdown.GetValueOrDefault("UNDER_FINANCIAL_REVIEW"),
            approvedPaymentAmount,
            simulatedSettledAmount = payments.Where(a => a.Status == "SETTLED_SIMULATED").Sum(a => a.AuthorizedAmount),
            outstandingMilestoneBalance = Math.Max(0, totalMilestoneValue - approvedPaymentAmount),
            rejectedRequests = statusBreakdown.GetValueOrDefault("REJECTED"),
            onHoldRequests = statusBreakdown.GetValueOrDefault("CLARIFICATION_REQUIRED"),
            projectBreakdown,
            vendorBreakdown,
            statusBreakdown
        }, "Finance dashboard summary retrieved successfully");
    }
}
[Route("api/v1/payments")]
public class PaymentAuthorizationController(InfraDb context, AuditService recorder) : FinanceOps(context, recorder)
{
    [HttpGet, Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER,FINANCE_OFFICER")]
    public Task<Envelope> List(int page = 0, int size = 20, string sort = "authorizedAt,desc") => Pages.Map(db.PaymentAuthorizations.Sort(sort), page, size, Payment, "Payments retrieved successfully");
    [HttpGet("{paymentId}"), Authorize(Roles = "PLATFORM_ADMIN,PROJECT_MANAGER,FINANCE_OFFICER,VENDOR")]
    public async Task<Envelope> Get(string paymentId) => Envelope.Ok(await Payment(await db.PaymentAuthorizations.FindAsync(paymentId) ?? throw new ApiFailure("Payment authorization not found with id: " + paymentId, 404)), "Payment retrieved successfully");
    [HttpGet("milestone/{milestoneId}"), Authorize("VIEW_MILESTONES")]
    public async Task<Envelope> ForMilestone(string milestoneId)
    {
        List<object> result = [];
        foreach (var p in await db.PaymentAuthorizations.Where(a => a.MilestoneId == milestoneId).ToListAsync())
            result.Add(await Payment(p));
        return Envelope.Ok(result, "Milestone payment history retrieved successfully");
    }
    [HttpPost("{paymentId}/simulate-settlement"), Authorize("AUTHORIZE_PAYMENTS")]
    public async Task<Envelope> Settle(string paymentId)
    {
        await using var tx = db.Database.CurrentTransaction == null ? await db.Database.BeginTransactionAsync() : null;
        var pa = await db.PaymentAuthorizations.FromSqlInterpolated($"SELECT * FROM payment_authorizations WITH (UPDLOCK,HOLDLOCK) WHERE id={paymentId}").SingleOrDefaultAsync() ?? throw new ApiFailure("Payment authorization not found with id: " + paymentId, 404);
        if (pa.Status == "SETTLED_SIMULATED")
            throw new ApiFailure("Payment has already reached SETTLED_SIMULATED status");
        if (pa.Status is not ("AUTHORIZED" or "PROCESSING"))
            throw new ApiFailure("Cannot settle payment with status: " + pa.Status);
        pa.Status = "SETTLED_SIMULATED";
        pa.SettledAt = DateTimeOffset.UtcNow;
        Transaction(pa, true, "Simulated settlement completed [SIMULATED PAYMENT — NO REAL FUNDS TRANSFERRED]");
        var m = await Milestone(pa.MilestoneId);
        m.Status = await Settled(m.Id) + pa.AuthorizedAmount >= m.MilestoneValue ? "PAID" : "PARTIALLY_PAID";
        m.UpdatedAt = pa.SettledAt.Value;
        await Save("PAYMENT_SETTLED_SIMULATED", "PAYMENT_AUTHORIZATION", pa.Id, "Simulated settlement completed for payment " + pa.PaymentCode, $"Settled amount: {pa.Currency} {pa.AuthorizedAmount} [SIMULATED]");
        if(tx!=null) await tx.CommitAsync();
        return Envelope.Ok(await Payment(pa), "Simulated settlement completed successfully");
    }
}