using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
public record PaymentDocument([Required(ErrorMessage = "Document name is mandatory")] string DocumentName, [Required(ErrorMessage = "Document reference is mandatory")] string EvidenceOrDocumentReference, [RegularExpression("^(INVOICE|MEASUREMENT_SHEET|QUALITY_CERTIFICATE|SUPPORTING_DOC)$")] string? DocumentType);
public record CreatePaymentRequestDto([Required(ErrorMessage = "Invoice number is mandatory")] string InvoiceNumber, [Required(ErrorMessage = "Invoice date is mandatory")] DateOnly? InvoiceDate, [Required(ErrorMessage = "Requested amount is mandatory"), Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Requested amount must be greater than zero")] decimal? RequestedAmount, string? Description, string? SupportingDocumentUrl, PaymentDocument[]? SupportingDocuments, string? Currency = "USD");
public abstract class FinanceOps(InfraDb context, AuditService recorder) : MilestoneOps(context, recorder)
{
    protected async Task<VendorPaymentRequestsRow> FindRequest(string id) => await db.VendorPaymentRequests.FindAsync(id) ?? throw new ApiFailure("Payment request not found with id: " + id, 404);
    protected IQueryable<object> History(string id) => from d in db.FinancialApprovalDecisions join u in db.Users on d.ReviewerId equals u.Id where d.PaymentRequestId == id orderby d.DecidedAt descending select new { d.Id, d.PaymentRequestId, d.ReviewerId, reviewerName = u.FullName, d.ReviewerRole, d.DecisionType, d.Reason, d.Comments, d.ApprovedAmount, d.PreviousDecisionId, d.DecidedAt };
    protected async Task<object> RequestDto(VendorPaymentRequestsRow r)
    {
        var m = await Milestone(r.MilestoneId);
        var p = await Project(r.ProjectId);
        var g = await Agreement(r.AgreementId);
        var v = await Vendor(r.VendorId);
        var previousAuthorizedAmount = await Authorized(m.Id);
        var previousSettledAmount = await Settled(m.Id);
        var value = Rounded(r.RequestedAmount);
        var retentionAmount = Rounded(value * g.RetentionPercentage / 100m);
        var taxAmount = Rounded(value * g.TaxPercentage / 100m);
        var netPayableAmount = Rounded(value - retentionAmount + taxAmount);
        var calculationBreakdown = new
        {
            requestedAmount = value,
            contractualMilestoneValue = m.MilestoneValue,
            previousAuthorizedAmount,
            previousSettledAmount,
            remainingBalance = Math.Max(0, m.MilestoneValue - previousAuthorizedAmount),
            g.RetentionPercentage,
            retentionAmount,
            g.TaxPercentage,
            taxAmount,
            deductions = retentionAmount,
            approvedAmount = value,
            netPayableAmount,
            g.Currency,
            calculationExplanation = $"Base requested: {g.Currency} {value:F2} - Retention ({g.RetentionPercentage}%): {retentionAmount:F2} + Tax ({g.TaxPercentage}%): {taxAmount:F2} = Net Payable: {g.Currency} {netPayableAmount:F2}"
        };
        var invoiceVerification = await (from i in db.InvoiceVerifications join u in db.Users on i.VerifiedBy equals u.Id where i.PaymentRequestId == r.Id orderby i.VerifiedAt descending select new { verifiedById = u.Id, verifiedByName = u.FullName, status = i.VerificationStatus, reason = i.VerificationReason, i.VerifiedAt }).FirstOrDefaultAsync();
        var documents = await db.PaymentRequestDocuments.Where(d => d.PaymentRequestId == r.Id).Select(d => new { d.Id, d.PaymentRequestId, d.DocumentName, d.EvidenceOrDocumentReference, d.DocumentType, uploadedById = d.UploadedBy, uploadedByName = db.Users.Where(u => u.Id == d.UploadedBy).Select(u => u.FullName).FirstOrDefault(), d.UploadedAt }).ToListAsync();
        var first = await db.MilestoneWorkAssignments.Where(x => x.MilestoneId == m.Id).Select(x => x.AssignmentId).FirstOrDefaultAsync();
        var q = await db.QualityAssessments.Where(x => x.AssignmentId == first).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();
        var h = await db.HumanInspectionDecisions.Where(x => x.AssignmentId == first).OrderByDescending(x => x.DecidedAt).FirstOrDefaultAsync();
        return new
        {
            r.Id,
            r.PaymentRequestCode,
            r.ProjectId,
            p.ProjectName,
            r.AgreementId,
            g.AgreementCode,
            r.MilestoneId,
            m.MilestoneCode,
            milestoneName = m.Name,
            r.VendorId,
            v.VendorCode,
            vendorName = v.CompanyName,
            r.InvoiceNumber,
            r.InvoiceDate,
            r.RequestedAmount,
            r.Currency,
            r.Description,
            r.SupportingDocumentUrl,
            r.Status,
            r.SubmittedAt,
            r.FinanceReviewerId,
            financeReviewerName = (await db.Users.FindAsync(r.FinanceReviewerId))?.FullName,
            r.DecisionReason,
            invoiceVerification,
            calculationBreakdown,
            documents,
            decisions = await History(r.Id).ToListAsync(),
            qualityAssessmentSummary = q == null ? null : $"{q.AssessmentCode} ({q.Status}, Passed: {q.PassedCriteriaCount}/{q.TotalCriteriaEvaluated})",
            humanInspectionDecisionType = h?.DecisionType,
            humanInspectionReviewerName = (await db.Users.FindAsync(h?.ReviewerId))?.FullName,
            createdById = r.CreatedBy,
            createdByName = (await db.Users.FindAsync(r.CreatedBy))?.FullName,
            r.CreatedAt,
            r.UpdatedAt
        };
    }
    protected async Task<object> Payment(PaymentAuthorizationsRow a)
    {
        var r = await FindRequest(a.PaymentRequestId);
        var m = await Milestone(a.MilestoneId);
        var v = await Vendor(a.VendorId);
        var p = await Project(a.ProjectId);
        return new
        {
            a.Id,
            a.PaymentCode,
            a.PaymentRequestId,
            r.PaymentRequestCode,
            a.ProjectId,
            p.ProjectName,
            a.MilestoneId,
            m.MilestoneCode,
            milestoneName = m.Name,
            a.VendorId,
            v.VendorCode,
            vendorName = v.CompanyName,
            a.AuthorizedAmount,
            a.Currency,
            a.AuthorizationReference,
            a.Status,
            a.SimulationDisclaimer,
            authorizedById = a.AuthorizedBy,
            authorizedByName = (await db.Users.FindAsync(a.AuthorizedBy))?.FullName,
            a.AuthorizedAt,
            a.SettledAt,
            a.FailureReason,
            a.IdempotencyKey,
            transactions = await db.FinancialTransactions.Where(t => t.PaymentAuthorizationId == a.Id).OrderByDescending(t => t.CreatedAt).ToListAsync(),
            a.CreatedAt
        };
    }
    protected static string Reference(string prefix) => prefix + NewId()[..8].ToUpperInvariant();
    protected void Transaction(PaymentAuthorizationsRow a, bool settlement, string description) => db.Add(new FinancialTransactionsRow { Id = NewId(), PaymentAuthorizationId = a.Id, TransactionType = settlement ? "SIMULATED_SETTLEMENT" : "SIMULATED_AUTHORIZATION", Amount = a.AuthorizedAmount, Currency = a.Currency, TransactionReference = Reference(settlement ? "TXN-SETTLE-" : "TXN-SIM-"), Status = "SUCCESS", Description = description, SimulationMode = true, CreatedAt = DateTimeOffset.UtcNow });
    protected static void CheckAmount(string kind, decimal amount, decimal balance, string currency)
    {
        if (amount > balance)
            throw new ApiFailure($"{kind} amount ({currency} {amount}) exceeds remaining milestone balance ({currency} {balance})");
    }
}
[Route("api/v1/payment-requests")]
public class VendorPaymentRequestController(InfraDb context, AuditService recorder) : FinanceOps(context, recorder)
{
    async Task Validate(ProjectMilestonesRow m, VendorsRow v, VendorAgreementsRow g, CreatePaymentRequestDto x)
    {
        if (v.Status == "SUSPENDED")
            throw new ApiFailure($"Vendor {v.CompanyName} is currently SUSPENDED", 403);
        if (!await Active(m.ProjectId, v.Id))
            throw new ApiFailure("Vendor is not actively associated with project " + (await Project(m.ProjectId)).ProjectName);
        if (g.Status != "ACTIVE")
            throw new ApiFailure("Milestone commercial agreement is not in ACTIVE status");
        var today = DateOnly.FromDateTime(DateTime.Now);
        if (today > g.EndDate)
            throw new ApiFailure($"Vendor agreement expired on {g.EndDate:yyyy-MM-dd}");
        if (x.Currency != null && !x.Currency.Equals(g.Currency, StringComparison.OrdinalIgnoreCase))
            throw new ApiFailure($"Payment currency ({x.Currency}) does not match agreement currency ({g.Currency})");
        if (m.Status == "PAID")
            throw new ApiFailure($"Milestone {m.MilestoneCode} has already been fully PAID");
        if (m.Status == "CANCELLED")
            throw new ApiFailure($"Milestone {m.MilestoneCode} is CANCELLED");
        var check = await Evaluate(m);
        if (!check.Eligible)
            throw new ApiFailure("Milestone is not eligible for payment: " + check.Reason);
        CheckAmount("Requested", x.RequestedAmount!.Value, check.RemainingPayableAmount, g.Currency);
        if (m.PaymentPolicy == "SINGLE_PAYMENT" && x.RequestedAmount != check.RemainingPayableAmount)
            throw new ApiFailure($"Milestone policy is SINGLE_PAYMENT. Requested amount must equal remaining balance ({g.Currency} {check.RemainingPayableAmount})");
        if (x.InvoiceDate > today.AddDays(1))
            throw new ApiFailure("Invoice date cannot be in the future");
        if (await db.VendorPaymentRequests.AnyAsync(r => r.VendorId == v.Id && r.ProjectId == m.ProjectId && r.InvoiceNumber == x.InvoiceNumber))
            throw new ApiFailure($"Invoice number '{x.InvoiceNumber}' has already been submitted for this project and vendor", 409);
    }
    [HttpPost("milestone/{milestoneId}"), Authorize("SUBMIT_PAYMENT_REQUEST")]
    public async Task<IActionResult> Submit(string milestoneId, CreatePaymentRequestDto x)
    {
        await using var tx = db.Database.CurrentTransaction == null ? await db.Database.BeginTransactionAsync() : null;
        var m = await Milestone(milestoneId);
        var v = Role == "VENDOR" ? await db.Vendors.FirstOrDefaultAsync(v => v.UserId == Actor) ?? throw new ApiFailure("Authenticated user is not linked to any registered vendor record", 403) : await Vendor(m.VendorId);
        if (v.Id != m.VendorId)
            throw new ApiFailure("Vendor does not own milestone " + m.MilestoneCode, 403);
        await Validate(m, v, await Agreement(m.AgreementId), x);
        var now = DateTimeOffset.UtcNow;
        var r = new VendorPaymentRequestsRow { Id = NewId(), PaymentRequestCode = $"PRQ-{await Number("REQ"):D4}", ProjectId = m.ProjectId, AgreementId = m.AgreementId, MilestoneId = m.Id, VendorId = v.Id, InvoiceNumber = x.InvoiceNumber.Trim(), InvoiceDate = x.InvoiceDate!.Value, RequestedAmount = x.RequestedAmount!.Value, Currency = x.Currency ?? m.Currency, Description = x.Description, SupportingDocumentUrl = x.SupportingDocumentUrl, Status = "SUBMITTED", CreatedBy = Actor, SubmittedAt = now, CreatedAt = now, UpdatedAt = now };
        db.Add(r);
        foreach (var d in x.SupportingDocuments ?? [])
            db.Add(new PaymentRequestDocumentsRow { Id = NewId(), PaymentRequestId = r.Id, DocumentName = d.DocumentName, EvidenceOrDocumentReference = d.EvidenceOrDocumentReference, DocumentType = d.DocumentType ?? "INVOICE", UploadedBy = Actor, UploadedAt = now });
        if (m.Status == "ELIGIBLE_FOR_PAYMENT")
        {
            m.Status = "PAYMENT_REQUESTED";
            m.UpdatedAt = now;
        }
        await Save("PAYMENT_REQUEST_SUBMITTED", "PAYMENT_REQUEST", r.Id, $"Vendor submitted payment request {r.PaymentRequestCode} for invoice {r.InvoiceNumber}", $"Requested amount: {r.Currency} {r.RequestedAmount}");
        if(tx!=null) await tx.CommitAsync();
        return StatusCode(201, Envelope.Ok(await RequestDto(r), "Payment request submitted successfully"));
    }
    [HttpGet("{requestId}"), Authorize(Roles = "VENDOR,FINANCE_OFFICER,PROJECT_MANAGER,PLATFORM_ADMIN")]
    public async Task<Envelope> Get(string requestId)
    {
        var r = await FindRequest(requestId);
        if (Role == "VENDOR" && !await db.Vendors.AnyAsync(v => v.Id == r.VendorId && v.UserId == Actor))
            throw new ApiFailure("Access denied: Vendors may only view their own payment requests", 403);
        return Envelope.Ok(await RequestDto(r), "Payment request retrieved successfully");
    }
    [HttpGet, Authorize("REVIEW_PAYMENT_REQUEST")]
    public Task<Envelope> List(string? projectId, int page = 0, int size = 20, string sort = "submittedAt,desc") => Pages.Map(db.VendorPaymentRequests.Where(x => string.IsNullOrWhiteSpace(projectId) || x.ProjectId == projectId).Sort(sort), page, size, RequestDto, "Payment requests retrieved successfully");
    [HttpGet("vendor/me"), Authorize(Roles = "PLATFORM_ADMIN,VENDOR")]
    public async Task<Envelope> Mine(int page = 0, int size = 20, string sort = "submittedAt,desc")
    {
        var v = await db.Vendors.FirstOrDefaultAsync(v => v.UserId == Actor) ?? throw new ApiFailure("Authenticated user is not linked to any vendor profile", 403);
        return await Pages.Map(db.VendorPaymentRequests.Where(x => x.VendorId == v.Id).Sort(sort), page, size, RequestDto, "Vendor payment requests retrieved successfully");
    }
    [HttpPost("{requestId}/clarification"), Authorize("SUBMIT_PAYMENT_REQUEST")]
    public async Task<Envelope> Clarify(string requestId, SubmitClarificationRequest x)
    {
        var r = await FindRequest(requestId);
        if (Role == "VENDOR" && !await db.Vendors.AnyAsync(v => v.Id == r.VendorId && v.UserId == Actor))
            throw new ApiFailure("You are not authorized to respond to this payment request", 403);
        if (r.Status != "CLARIFICATION_REQUIRED")
            throw new ApiFailure($"Payment request is not in CLARIFICATION_REQUIRED status (current: {r.Status})");
        r.DecisionReason = (r.DecisionReason == null ? "" : r.DecisionReason + "\n") + $"[Vendor Response {(await Current()).FullName}]: {x.Clarification}";
        r.Status = "UNDER_FINANCIAL_REVIEW";
        r.UpdatedAt = DateTimeOffset.UtcNow;
        if (!string.IsNullOrWhiteSpace(x.SupportingDocumentUrl))
            r.SupportingDocumentUrl = x.SupportingDocumentUrl;
        await Save("PAYMENT_REQUEST_CLARIFIED", "PAYMENT_REQUEST", r.Id, "Vendor submitted clarification for payment request " + r.PaymentRequestCode, x.Clarification);
        return Envelope.Ok(await RequestDto(r), "Clarification submitted successfully");
    }
}