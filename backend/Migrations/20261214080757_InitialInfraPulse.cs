using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InfraPulse.Migrations
{
    /// <inheritdoc />
    public partial class InitialInfraPulse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "agreement_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "ai_inference_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "audit_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "contract_code_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "corrective_action_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "defect_code_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "financial_txn_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "human_review_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "measurement_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "milestone_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "payment_auth_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "payment_request_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "quality_assessment_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "report_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "requirement_code_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "risk_alert_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "risk_assessment_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "work_assignment_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "work_evidence_seq",
                startValue: 1001L);

            migrationBuilder.CreateSequence(
                name: "worker_code_seq",
                startValue: 100001L);

            migrationBuilder.CreateSequence(
                name: "worker_incident_seq",
                startValue: 1001L);

            migrationBuilder.CreateTable(
                name: "audit_chain_heads",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    chain_scope = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    last_sequence = table.Column<long>(type: "bigint", nullable: false, defaultValueSql: "0"),
                    last_event_hash = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_audit_chain_heads", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "authentication_audit",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    email = table.Column<string>(type: "nvarchar(255)", nullable: true),
                    event_type = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    event_timestamp = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    ip_address = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    user_agent = table.Column<string>(type: "nvarchar(255)", nullable: true),
                    outcome = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    additional_metadata = table.Column<string>(type: "nvarchar(500)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_authentication_audit", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "quality_inspection_templates",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    template_code = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    work_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    name = table.Column<string>(type: "nvarchar(200)", nullable: false),
                    version = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'1.0.0'"),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    contract_reference = table.Column<string>(type: "nvarchar(128)", nullable: true),
                    effective_start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    effective_end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    passing_score_threshold = table.Column<decimal>(type: "numeric(5,2)", nullable: false, defaultValueSql: "85.00")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quality_inspection_templates", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "system_metadata",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    key = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    value = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system_metadata", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    full_name = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    email = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    password_hash = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    phone_number = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    role = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", nullable: false, defaultValueSql: "'ACTIVE'"),
                    email_verified = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "0"),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    last_login_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "quality_inspection_criteria",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    template_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    criterion_code = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    name = table.Column<string>(type: "nvarchar(200)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    category = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    is_mandatory = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    severity = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'HIGH'"),
                    target_detection_class = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    evaluation_rule_json = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    order_index = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quality_inspection_criteria", x => x.id);
                    table.ForeignKey(
                        name: "FK_quality_inspection_criteria_quality_inspection_templates_template_id",
                        column: x => x.template_id,
                        principalTable: "quality_inspection_templates",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "analytics_report_jobs",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    report_code = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    report_type = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    title = table.Column<string>(type: "nvarchar(200)", nullable: false),
                    requested_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    format = table.Column<string>(type: "nvarchar(16)", nullable: false, defaultValueSql: "'CSV'"),
                    status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'COMPLETED'"),
                    filter_parameters = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    record_count = table.Column<int>(type: "int", nullable: true, defaultValueSql: "0"),
                    output_reference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    error_message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    completed_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_analytics_report_jobs", x => x.id);
                    table.ForeignKey(
                        name: "FK_analytics_report_jobs_users_requested_by",
                        column: x => x.requested_by,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "audit_events",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    actor_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    event_type = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    entity_type = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    entity_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    summary = table.Column<string>(type: "nvarchar(500)", nullable: false),
                    reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    event_code = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    actor_role = table.Column<string>(type: "nvarchar(32)", nullable: true),
                    actor_name = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    event_category = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    action = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    entity_reference = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    outcome = table.Column<string>(type: "nvarchar(32)", nullable: true, defaultValueSql: "'SUCCESS'"),
                    correlation_id = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    source_module = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    before_state = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    after_state = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    event_payload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    previous_hash = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    event_hash = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    chain_scope = table.Column<string>(type: "nvarchar(100)", nullable: true, defaultValueSql: "'GLOBAL'"),
                    sequence_number = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_audit_events", x => x.id);
                    table.ForeignKey(
                        name: "FK_audit_events_users_actor_id",
                        column: x => x.actor_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "projects",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    project_code = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    project_name = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    project_type = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    client_name = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    region = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    state = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    district = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    primary_pincode = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    target_end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    actual_end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    budget = table.Column<decimal>(type: "numeric(15,2)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'PLANNED'"),
                    project_manager_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_projects", x => x.id);
                    table.CheckConstraint("chk_project_budget", "budget > 0");
                    table.CheckConstraint("chk_project_dates", "target_end_date >= start_date");
                    table.ForeignKey(
                        name: "FK_projects_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_projects_users_project_manager_id",
                        column: x => x.project_manager_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    user_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    token_hash = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    expires_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    revoked_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    device_information = table.Column<string>(type: "nvarchar(255)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_refresh_tokens", x => x.id);
                    table.ForeignKey(
                        name: "FK_refresh_tokens_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "vendor_scoring_configurations",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    configuration_name = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    version = table.Column<int>(type: "int", nullable: false),
                    quality_weight = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValueSql: "30.00"),
                    on_time_weight = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValueSql: "25.00"),
                    evidence_weight = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValueSql: "15.00"),
                    rework_weight = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValueSql: "20.00"),
                    completion_weight = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValueSql: "10.00"),
                    active = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vendor_scoring_configurations", x => x.id);
                    table.ForeignKey(
                        name: "FK_vendor_scoring_configurations_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "vendors",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    vendor_code = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    company_name = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    contact_person = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    email = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    phone_number = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    alternate_phone = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    address_line = table.Column<string>(type: "nvarchar(255)", nullable: true),
                    city = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    district = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    state = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    pincode = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    gst_number = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    registration_number = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'PENDING_VERIFICATION'"),
                    user_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vendors", x => x.id);
                    table.ForeignKey(
                        name: "FK_vendors_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_vendors_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "worker_notifications",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    recipient_user_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    notification_type = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    reference_type = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    reference_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    read_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_notifications", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_notifications_users_recipient_user_id",
                        column: x => x.recipient_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "workers",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    worker_code = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    full_name = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    photo_reference = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    mobile_number = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    email = table.Column<string>(type: "nvarchar(255)", nullable: true),
                    date_of_birth = table.Column<DateOnly>(type: "date", nullable: true),
                    current_status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'REGISTERED'"),
                    job_role = table.Column<string>(type: "nvarchar(100)", nullable: false, defaultValueSql: "'GENERAL_WORKER'"),
                    skills_experience = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    emergency_contact_name = table.Column<string>(type: "nvarchar(255)", nullable: true),
                    emergency_contact_phone = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_workers", x => x.id);
                    table.ForeignKey(
                        name: "FK_workers_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "project_manager_assignments",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    manager_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assigned_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    assigned_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    active = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_manager_assignments", x => x.id);
                    table.ForeignKey(
                        name: "FK_project_manager_assignments_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_project_manager_assignments_users_assigned_by",
                        column: x => x.assigned_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_project_manager_assignments_users_manager_id",
                        column: x => x.manager_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "work_type_dependencies",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    predecessor_work_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    successor_work_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    required_predecessor_status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'COMPLETED'"),
                    requires_release_approval = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    priority = table.Column<int>(type: "int", nullable: false, defaultValueSql: "1"),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_type_dependencies", x => x.id);
                    table.ForeignKey(
                        name: "FK_work_type_dependencies_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_zones",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    zone_code = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    zone_name = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pincode = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    locality = table.Column<string>(type: "nvarchar(150)", nullable: false),
                    district = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    state = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    center_latitude = table.Column<decimal>(type: "numeric(10,6)", nullable: true),
                    center_longitude = table.Column<decimal>(type: "numeric(10,6)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'AVAILABLE'"),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    geofence_radius_meters = table.Column<int>(type: "int", nullable: false, defaultValueSql: "500"),
                    boundary_polygon_json = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    is_exclusive_lock_enabled = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_zones", x => x.id);
                    table.ForeignKey(
                        name: "FK_work_zones_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_work_zones_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "project_contracts",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    contract_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    title = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    contractor_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    contract_type = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'CIVIL_INFRASTRUCTURE'"),
                    total_value = table.Column<decimal>(type: "numeric(15,2)", nullable: false, defaultValueSql: "0.00"),
                    status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'DRAFT'"),
                    version_number = table.Column<int>(type: "int", nullable: false, defaultValueSql: "1"),
                    uploaded_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_contracts", x => x.id);
                    table.ForeignKey(
                        name: "FK_project_contracts_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_project_contracts_users_uploaded_by",
                        column: x => x.uploaded_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_project_contracts_vendors_contractor_id",
                        column: x => x.contractor_id,
                        principalTable: "vendors",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "project_vendors",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    association_status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'ACTIVE'"),
                    associated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    deactivated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    associated_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_vendors", x => x.id);
                    table.ForeignKey(
                        name: "FK_project_vendors_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_project_vendors_users_associated_by",
                        column: x => x.associated_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_project_vendors_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "vendor_agreements",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    agreement_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    contract_reference = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    contract_value = table.Column<decimal>(type: "numeric(15,2)", nullable: false),
                    currency = table.Column<string>(type: "nvarchar(10)", nullable: false, defaultValueSql: "'USD'"),
                    payment_terms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    retention_percentage = table.Column<decimal>(type: "numeric(5,2)", nullable: false, defaultValueSql: "0.00"),
                    tax_percentage = table.Column<decimal>(type: "numeric(5,2)", nullable: false, defaultValueSql: "0.00"),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'ACTIVE'"),
                    current_version = table.Column<int>(type: "int", nullable: false, defaultValueSql: "1"),
                    supporting_document_url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vendor_agreements", x => x.id);
                    table.ForeignKey(
                        name: "FK_vendor_agreements_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_vendor_agreements_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_vendor_agreements_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "vendor_performance_snapshots",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    scoring_configuration_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    period_start = table.Column<DateOnly>(type: "date", nullable: true),
                    period_end = table.Column<DateOnly>(type: "date", nullable: true),
                    completion_rate = table.Column<decimal>(type: "decimal(6,2)", nullable: true),
                    on_time_rate = table.Column<decimal>(type: "decimal(6,2)", nullable: true),
                    quality_pass_rate = table.Column<decimal>(type: "decimal(6,2)", nullable: true),
                    evidence_compliance_rate = table.Column<decimal>(type: "decimal(6,2)", nullable: true),
                    rework_rate = table.Column<decimal>(type: "decimal(6,2)", nullable: true),
                    inspection_turnaround_hours = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    corrective_action_resolution_hours = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    workload_count = table.Column<int>(type: "int", nullable: true, defaultValueSql: "0"),
                    overall_score = table.Column<decimal>(type: "decimal(6,2)", nullable: true),
                    data_sufficiency_status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'SUFFICIENT_DATA'"),
                    sample_counts = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    calculated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vendor_performance_snapshots", x => x.id);
                    table.ForeignKey(
                        name: "FK_vendor_performance_snapshots_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_vendor_performance_snapshots_vendor_scoring_configurations_scoring_configuration_id",
                        column: x => x.scoring_configuration_id,
                        principalTable: "vendor_scoring_configurations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_vendor_performance_snapshots_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "vendor_service_categories",
                columns: table => new
                {
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    service_category = table.Column<string>(type: "nvarchar(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vendor_service_categories", x => new { x.vendor_id, x.service_category });
                    table.ForeignKey(
                        name: "FK_vendor_service_categories_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "worker_access_suspensions",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    worker_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    imposed_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    start_time = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    review_date = table.Column<DateOnly>(type: "date", nullable: true),
                    end_time = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    suspension_status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'ACTIVE'"),
                    resolution_notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_access_suspensions", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_access_suspensions_users_imposed_by",
                        column: x => x.imposed_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_access_suspensions_workers_worker_id",
                        column: x => x.worker_id,
                        principalTable: "workers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "worker_approvals",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    worker_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    reviewer_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    decision = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    decided_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_approvals", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_approvals_users_reviewer_id",
                        column: x => x.reviewer_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_approvals_workers_worker_id",
                        column: x => x.worker_id,
                        principalTable: "workers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "worker_certifications",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    worker_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    certification_type = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    issuing_authority = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    certificate_number = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    issue_date = table.Column<DateOnly>(type: "date", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    verification_status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'PENDING'"),
                    document_reference = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    verified_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    verified_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_certifications", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_certifications_users_verified_by",
                        column: x => x.verified_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_certifications_workers_worker_id",
                        column: x => x.worker_id,
                        principalTable: "workers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "worker_consents",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    worker_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    consent_type = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    purpose = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    consent_version = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'1.0'"),
                    granted_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    withdrawn_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    recorded_by = table.Column<string>(type: "nvarchar(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_consents", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_consents_users_recorded_by",
                        column: x => x.recorded_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_consents_workers_worker_id",
                        column: x => x.worker_id,
                        principalTable: "workers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "worker_documents",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    worker_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    document_type = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    secure_storage_reference = table.Column<string>(type: "nvarchar(500)", nullable: false),
                    original_filename = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    content_type = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    document_status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'PENDING'"),
                    review_notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    uploaded_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    uploaded_by = table.Column<string>(type: "nvarchar(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_documents", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_documents_users_uploaded_by",
                        column: x => x.uploaded_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_documents_workers_worker_id",
                        column: x => x.worker_id,
                        principalTable: "workers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "worker_identity_verifications",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    worker_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    verification_method = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    verification_reference = table.Column<string>(type: "nvarchar(255)", nullable: true),
                    verification_status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'PENDING'"),
                    verified_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    verified_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    review_notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_identity_verifications", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_identity_verifications_users_verified_by",
                        column: x => x.verified_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_identity_verifications_workers_worker_id",
                        column: x => x.worker_id,
                        principalTable: "workers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "worker_qr_credentials",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    worker_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    token_hash = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    credential_payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    issued_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    expires_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false),
                    revoked_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    credential_status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'ACTIVE'"),
                    issued_by = table.Column<string>(type: "nvarchar(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_qr_credentials", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_qr_credentials_users_issued_by",
                        column: x => x.issued_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_qr_credentials_workers_worker_id",
                        column: x => x.worker_id,
                        principalTable: "workers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "worker_vendor_associations",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    worker_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    association_status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'ACTIVE'"),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_vendor_associations", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_vendor_associations_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_worker_vendor_associations_workers_worker_id",
                        column: x => x.worker_id,
                        principalTable: "workers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "project_risk_assessments",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assessment_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    work_zone_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    overall_risk_level = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'LOW'"),
                    schedule_risk_level = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'LOW'"),
                    vendor_risk_level = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'LOW'"),
                    quality_risk_level = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'LOW'"),
                    resource_risk_level = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'LOW'"),
                    dependency_risk_level = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'LOW'"),
                    overall_score = table.Column<decimal>(type: "numeric(5,2)", nullable: false, defaultValueSql: "0.00"),
                    calculation_method = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'DETERMINISTIC_RULES_V1'"),
                    evaluated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_risk_assessments", x => x.id);
                    table.ForeignKey(
                        name: "FK_project_risk_assessments_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_project_risk_assessments_work_zones_work_zone_id",
                        column: x => x.work_zone_id,
                        principalTable: "work_zones",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "work_assignments",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assignment_code = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    work_zone_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    work_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    title = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    planned_start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    target_end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    actual_start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    actual_end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    priority = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'MEDIUM'"),
                    status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'ASSIGNED'"),
                    instructions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cancellation_reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    rejection_reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    release_status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'PENDING_RELEASE'"),
                    released_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    released_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    release_notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_assignments", x => x.id);
                    table.CheckConstraint("chk_assignment_dates", "target_end_date >= planned_start_date");
                    table.ForeignKey(
                        name: "FK_work_assignments_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_work_assignments_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_work_assignments_users_released_by",
                        column: x => x.released_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_work_assignments_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_work_assignments_work_zones_work_zone_id",
                        column: x => x.work_zone_id,
                        principalTable: "work_zones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "worker_incidents",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    incident_reference = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    work_zone_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    worker_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    incident_type = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    severity = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    immediate_action_taken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    incident_status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'REPORTED'"),
                    reported_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assigned_investigator_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    resolution = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    reported_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    resolved_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_incidents", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_incidents_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_incidents_users_assigned_investigator_id",
                        column: x => x.assigned_investigator_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_incidents_users_reported_by",
                        column: x => x.reported_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_incidents_work_zones_work_zone_id",
                        column: x => x.work_zone_id,
                        principalTable: "work_zones",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_incidents_workers_worker_id",
                        column: x => x.worker_id,
                        principalTable: "workers",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "worker_project_assignments",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    worker_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    work_zone_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    assignment_status = table.Column<string>(type: "nvarchar(50)", nullable: false, defaultValueSql: "'ACTIVE'"),
                    required_role = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    assigned_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_project_assignments", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_project_assignments_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_project_assignments_users_assigned_by",
                        column: x => x.assigned_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_project_assignments_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_worker_project_assignments_work_zones_work_zone_id",
                        column: x => x.work_zone_id,
                        principalTable: "work_zones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_worker_project_assignments_workers_worker_id",
                        column: x => x.worker_id,
                        principalTable: "workers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "worker_site_access",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    worker_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    work_zone_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    entry_time = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false),
                    exit_time = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    access_status = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    recording_officer_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    blocking_reason = table.Column<string>(type: "nvarchar(255)", nullable: true),
                    device_reference = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_worker_site_access", x => x.id);
                    table.ForeignKey(
                        name: "FK_worker_site_access_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_site_access_users_recording_officer_id",
                        column: x => x.recording_officer_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_site_access_work_zones_work_zone_id",
                        column: x => x.work_zone_id,
                        principalTable: "work_zones",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_worker_site_access_workers_worker_id",
                        column: x => x.worker_id,
                        principalTable: "workers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "contract_documents",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    contract_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    file_name = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    file_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    file_size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    storage_path = table.Column<string>(type: "nvarchar(512)", nullable: false),
                    sha256_hash = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    extraction_status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'UPLOADED'"),
                    extracted_text_preview = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    extracted_requirements_count = table.Column<int>(type: "int", nullable: true, defaultValueSql: "0"),
                    version = table.Column<int>(type: "int", nullable: true, defaultValueSql: "1"),
                    uploaded_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    uploaded_by = table.Column<string>(type: "nvarchar(36)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contract_documents", x => x.id);
                    table.ForeignKey(
                        name: "FK_contract_documents_project_contracts_contract_id",
                        column: x => x.contract_id,
                        principalTable: "project_contracts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_contract_documents_users_uploaded_by",
                        column: x => x.uploaded_by,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "contract_requirements",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    requirement_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    contract_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    work_package = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    work_zone_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    title = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    category = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'SPECIFICATION'"),
                    acceptance_criteria = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    measurement_unit = table.Column<string>(type: "nvarchar(32)", nullable: true),
                    required_value = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    permitted_tolerance = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    mandatory = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    requires_human_inspection = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    requires_physical_measurement = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0"),
                    verification_method = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'PHOTO_EVIDENCE'"),
                    approval_status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'DRAFT'"),
                    approved_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    approved_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    approval_notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contract_requirements", x => x.id);
                    table.ForeignKey(
                        name: "FK_contract_requirements_project_contracts_contract_id",
                        column: x => x.contract_id,
                        principalTable: "project_contracts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_contract_requirements_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_contract_requirements_users_approved_by",
                        column: x => x.approved_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_contract_requirements_work_zones_work_zone_id",
                        column: x => x.work_zone_id,
                        principalTable: "work_zones",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "project_milestones",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    milestone_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    agreement_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    name = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sequence_number = table.Column<int>(type: "int", nullable: false, defaultValueSql: "1"),
                    milestone_type = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    milestone_value = table.Column<decimal>(type: "numeric(15,2)", nullable: false),
                    currency = table.Column<string>(type: "nvarchar(10)", nullable: false, defaultValueSql: "'USD'"),
                    percentage_of_contract = table.Column<decimal>(type: "numeric(5,2)", nullable: true),
                    planned_start_date = table.Column<DateOnly>(type: "date", nullable: true),
                    planned_end_date = table.Column<DateOnly>(type: "date", nullable: true),
                    actual_completion_date = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'DRAFT'"),
                    payment_policy = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'SINGLE_PAYMENT'"),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    approved_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_milestones", x => x.id);
                    table.ForeignKey(
                        name: "FK_project_milestones_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_project_milestones_users_approved_by",
                        column: x => x.approved_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_project_milestones_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_project_milestones_vendor_agreements_agreement_id",
                        column: x => x.agreement_id,
                        principalTable: "vendor_agreements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_project_milestones_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "vendor_agreement_versions",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    agreement_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    version_number = table.Column<int>(type: "int", nullable: false),
                    contract_value = table.Column<decimal>(type: "numeric(15,2)", nullable: false),
                    currency = table.Column<string>(type: "nvarchar(10)", nullable: false),
                    payment_terms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    retention_percentage = table.Column<decimal>(type: "numeric(5,2)", nullable: false, defaultValueSql: "0.00"),
                    tax_percentage = table.Column<decimal>(type: "numeric(5,2)", nullable: false, defaultValueSql: "0.00"),
                    commercial_terms_snapshot = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    change_reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    changed_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    approved_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vendor_agreement_versions", x => x.id);
                    table.ForeignKey(
                        name: "FK_vendor_agreement_versions_users_approved_by",
                        column: x => x.approved_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_vendor_agreement_versions_users_changed_by",
                        column: x => x.changed_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_vendor_agreement_versions_vendor_agreements_agreement_id",
                        column: x => x.agreement_id,
                        principalTable: "vendor_agreements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "project_risk_alerts",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assessment_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    work_zone_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    work_assignment_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    risk_category = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    risk_level = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'MEDIUM'"),
                    title = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    problem_statement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    supporting_evidence_data = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    root_cause_reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    operational_impact = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    recommended_action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    missing_data_notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    alert_status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'ACTIVE'"),
                    resolved_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    resolution_notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_project_risk_alerts", x => x.id);
                    table.ForeignKey(
                        name: "FK_project_risk_alerts_project_risk_assessments_assessment_id",
                        column: x => x.assessment_id,
                        principalTable: "project_risk_assessments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_project_risk_alerts_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_project_risk_alerts_users_resolved_by",
                        column: x => x.resolved_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_project_risk_alerts_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_project_risk_alerts_work_assignments_work_assignment_id",
                        column: x => x.work_assignment_id,
                        principalTable: "work_assignments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_project_risk_alerts_work_zones_work_zone_id",
                        column: x => x.work_zone_id,
                        principalTable: "work_zones",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "quality_assessments",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assessment_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    assignment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    template_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    template_version = table.Column<string>(type: "nvarchar(32)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    evidence_completeness_score = table.Column<double>(type: "float", nullable: false, defaultValueSql: "0.0"),
                    total_criteria_evaluated = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    passed_criteria_count = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    flagged_criteria_count = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    failed_criteria_count = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    findings_count = table.Column<int>(type: "int", nullable: false, defaultValueSql: "0"),
                    predecessor_assessment_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    revision_number = table.Column<int>(type: "int", nullable: false, defaultValueSql: "1"),
                    evaluation_summary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quality_assessments", x => x.id);
                    table.ForeignKey(
                        name: "FK_quality_assessments_quality_assessments_predecessor_assessment_id",
                        column: x => x.predecessor_assessment_id,
                        principalTable: "quality_assessments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_quality_assessments_quality_inspection_templates_template_id",
                        column: x => x.template_id,
                        principalTable: "quality_inspection_templates",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_quality_assessments_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_quality_assessments_work_assignments_assignment_id",
                        column: x => x.assignment_id,
                        principalTable: "work_assignments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_evidence",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    evidence_code = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    work_zone_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assignment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    uploaded_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    evidence_category = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    original_file_name = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    storage_key = table.Column<string>(type: "nvarchar(500)", nullable: false),
                    preview_storage_key = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    storage_provider = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'LOCAL'"),
                    mime_type = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    checksum_sha256 = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    image_width = table.Column<int>(type: "int", nullable: true),
                    image_height = table.Column<int>(type: "int", nullable: true),
                    capture_timestamp = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    uploaded_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    latitude = table.Column<decimal>(type: "numeric(10,6)", nullable: true),
                    longitude = table.Column<decimal>(type: "numeric(10,6)", nullable: true),
                    metadata_json = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    processing_status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'UPLOADED'"),
                    review_status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'NOT_REVIEWED'"),
                    review_notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    reviewed_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    reviewed_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0"),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    gps_accuracy_meters = table.Column<decimal>(type: "numeric(8,2)", nullable: true),
                    server_receipt_timestamp = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    geofence_status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'UNVERIFIED_NO_GPS'"),
                    distance_from_zone_center_meters = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    perceptual_hash = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    duplicate_status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'UNIQUE'"),
                    duplicate_of_evidence_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    device_orientation_json = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    device_integrity_status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'WEB_UNATTESTED'")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_evidence", x => x.id);
                    table.ForeignKey(
                        name: "FK_work_evidence_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_work_evidence_users_reviewed_by",
                        column: x => x.reviewed_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_work_evidence_users_uploaded_by",
                        column: x => x.uploaded_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_work_evidence_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_work_evidence_work_assignments_assignment_id",
                        column: x => x.assignment_id,
                        principalTable: "work_assignments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_work_evidence_work_evidence_duplicate_of_evidence_id",
                        column: x => x.duplicate_of_evidence_id,
                        principalTable: "work_evidence",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_work_evidence_work_zones_work_zone_id",
                        column: x => x.work_zone_id,
                        principalTable: "work_zones",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "milestone_verifications",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    milestone_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    verification_status = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    eligibility_result = table.Column<bool>(type: "bit", nullable: false),
                    reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    blocking_conditions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    verified_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    verified_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_milestone_verifications", x => x.id);
                    table.ForeignKey(
                        name: "FK_milestone_verifications_project_milestones_milestone_id",
                        column: x => x.milestone_id,
                        principalTable: "project_milestones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_milestone_verifications_users_verified_by",
                        column: x => x.verified_by,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "milestone_work_assignments",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    milestone_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assignment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_milestone_work_assignments", x => x.id);
                    table.ForeignKey(
                        name: "FK_milestone_work_assignments_project_milestones_milestone_id",
                        column: x => x.milestone_id,
                        principalTable: "project_milestones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_milestone_work_assignments_work_assignments_assignment_id",
                        column: x => x.assignment_id,
                        principalTable: "work_assignments",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "vendor_payment_requests",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    payment_request_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    agreement_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    milestone_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    invoice_number = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    invoice_date = table.Column<DateOnly>(type: "date", nullable: false),
                    requested_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: false),
                    currency = table.Column<string>(type: "nvarchar(10)", nullable: false, defaultValueSql: "'USD'"),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    supporting_document_url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'SUBMITTED'"),
                    submitted_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    finance_reviewer_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    decision_reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vendor_payment_requests", x => x.id);
                    table.ForeignKey(
                        name: "FK_vendor_payment_requests_project_milestones_milestone_id",
                        column: x => x.milestone_id,
                        principalTable: "project_milestones",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_vendor_payment_requests_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_vendor_payment_requests_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_vendor_payment_requests_users_finance_reviewer_id",
                        column: x => x.finance_reviewer_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_vendor_payment_requests_vendor_agreements_agreement_id",
                        column: x => x.agreement_id,
                        principalTable: "vendor_agreements",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_vendor_payment_requests_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "human_inspection_reviews",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    review_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    assessment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assignment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    reviewer_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    review_status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'PENDING'"),
                    priority = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'MEDIUM'"),
                    assigned_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    started_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_human_inspection_reviews", x => x.id);
                    table.ForeignKey(
                        name: "FK_human_inspection_reviews_quality_assessments_assessment_id",
                        column: x => x.assessment_id,
                        principalTable: "quality_assessments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_human_inspection_reviews_users_reviewer_id",
                        column: x => x.reviewer_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_human_inspection_reviews_work_assignments_assignment_id",
                        column: x => x.assignment_id,
                        principalTable: "work_assignments",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ai_inferences",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    inference_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    evidence_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assignment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    model_id = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    model_version = table.Column<string>(type: "nvarchar(32)", nullable: false),
                    inference_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    processing_status = table.Column<string>(type: "nvarchar(32)", nullable: false),
                    started_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    completed_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    processing_duration_ms = table.Column<long>(type: "bigint", nullable: true),
                    error_code = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    error_message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_inferences", x => x.id);
                    table.ForeignKey(
                        name: "FK_ai_inferences_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ai_inferences_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ai_inferences_work_assignments_assignment_id",
                        column: x => x.assignment_id,
                        principalTable: "work_assignments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_ai_inferences_work_evidence_evidence_id",
                        column: x => x.evidence_id,
                        principalTable: "work_evidence",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "contract_requirement_evidence",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    requirement_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    evidence_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    assignment_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'EVIDENCE_PENDING'"),
                    measured_value = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    measurement_unit = table.Column<string>(type: "nvarchar(32)", nullable: true),
                    physical_measurement_tool = table.Column<string>(type: "nvarchar(128)", nullable: true),
                    measurement_notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    measured_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    measured_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    waiver_reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    waived_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    verified_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contract_requirement_evidence", x => x.id);
                    table.ForeignKey(
                        name: "FK_contract_requirement_evidence_contract_requirements_requirement_id",
                        column: x => x.requirement_id,
                        principalTable: "contract_requirements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_contract_requirement_evidence_users_measured_by",
                        column: x => x.measured_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_contract_requirement_evidence_users_waived_by",
                        column: x => x.waived_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_contract_requirement_evidence_work_assignments_assignment_id",
                        column: x => x.assignment_id,
                        principalTable: "work_assignments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_contract_requirement_evidence_work_evidence_evidence_id",
                        column: x => x.evidence_id,
                        principalTable: "work_evidence",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "infrastructure_defects",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    defect_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    evidence_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    assignment_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    work_zone_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    category = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    severity = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'MEDIUM'"),
                    status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'DETECTED'"),
                    confidence = table.Column<decimal>(type: "numeric(5,4)", nullable: true),
                    bounding_box_json = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    model_id = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    model_version = table.Column<string>(type: "nvarchar(32)", nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    is_recurring = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "0"),
                    recurring_cluster_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    recurrence_count = table.Column<int>(type: "int", nullable: true, defaultValueSql: "0"),
                    initial_detected_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    resolved_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    reviewed_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    review_notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_infrastructure_defects", x => x.id);
                    table.ForeignKey(
                        name: "FK_infrastructure_defects_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_infrastructure_defects_users_reviewed_by",
                        column: x => x.reviewed_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_infrastructure_defects_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_infrastructure_defects_work_assignments_assignment_id",
                        column: x => x.assignment_id,
                        principalTable: "work_assignments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_infrastructure_defects_work_evidence_evidence_id",
                        column: x => x.evidence_id,
                        principalTable: "work_evidence",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_infrastructure_defects_work_zones_work_zone_id",
                        column: x => x.work_zone_id,
                        principalTable: "work_zones",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "quality_assessment_findings",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assessment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    criterion_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    criterion_code = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    criterion_name = table.Column<string>(type: "nvarchar(200)", nullable: false),
                    severity = table.Column<string>(type: "nvarchar(32)", nullable: false),
                    outcome = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    title = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    evidence_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    detection_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    technical_notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    suggested_action = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_quality_assessment_findings", x => x.id);
                    table.ForeignKey(
                        name: "FK_quality_assessment_findings_quality_assessments_assessment_id",
                        column: x => x.assessment_id,
                        principalTable: "quality_assessments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_quality_assessment_findings_quality_inspection_criteria_criterion_id",
                        column: x => x.criterion_id,
                        principalTable: "quality_inspection_criteria",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_quality_assessment_findings_work_evidence_evidence_id",
                        column: x => x.evidence_id,
                        principalTable: "work_evidence",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "financial_approval_decisions",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    payment_request_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    reviewer_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    reviewer_role = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    decision_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    approved_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: true),
                    previous_decision_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    decided_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_financial_approval_decisions", x => x.id);
                    table.ForeignKey(
                        name: "FK_financial_approval_decisions_financial_approval_decisions_previous_decision_id",
                        column: x => x.previous_decision_id,
                        principalTable: "financial_approval_decisions",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_financial_approval_decisions_users_reviewer_id",
                        column: x => x.reviewer_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_financial_approval_decisions_vendor_payment_requests_payment_request_id",
                        column: x => x.payment_request_id,
                        principalTable: "vendor_payment_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "invoice_verifications",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    payment_request_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    verified_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    verification_status = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    verification_reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    verified_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invoice_verifications", x => x.id);
                    table.ForeignKey(
                        name: "FK_invoice_verifications_users_verified_by",
                        column: x => x.verified_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_invoice_verifications_vendor_payment_requests_payment_request_id",
                        column: x => x.payment_request_id,
                        principalTable: "vendor_payment_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "payment_authorizations",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    payment_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    payment_request_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    project_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    milestone_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    authorized_amount = table.Column<decimal>(type: "numeric(15,2)", nullable: false),
                    currency = table.Column<string>(type: "nvarchar(10)", nullable: false, defaultValueSql: "'USD'"),
                    authorization_reference = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'AUTHORIZED'"),
                    simulation_disclaimer = table.Column<string>(type: "nvarchar(255)", nullable: false, defaultValueSql: "'SIMULATED PAYMENT — NO REAL FUNDS TRANSFERRED'"),
                    authorized_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    authorized_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    settled_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    failure_reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    idempotency_key = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payment_authorizations", x => x.id);
                    table.ForeignKey(
                        name: "FK_payment_authorizations_project_milestones_milestone_id",
                        column: x => x.milestone_id,
                        principalTable: "project_milestones",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_payment_authorizations_projects_project_id",
                        column: x => x.project_id,
                        principalTable: "projects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_payment_authorizations_users_authorized_by",
                        column: x => x.authorized_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_payment_authorizations_vendor_payment_requests_payment_request_id",
                        column: x => x.payment_request_id,
                        principalTable: "vendor_payment_requests",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_payment_authorizations_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "payment_request_documents",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    payment_request_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    document_name = table.Column<string>(type: "nvarchar(255)", nullable: false),
                    evidence_or_document_reference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    document_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    uploaded_by = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    uploaded_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payment_request_documents", x => x.id);
                    table.ForeignKey(
                        name: "FK_payment_request_documents_users_uploaded_by",
                        column: x => x.uploaded_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_payment_request_documents_vendor_payment_requests_payment_request_id",
                        column: x => x.payment_request_id,
                        principalTable: "vendor_payment_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "human_inspection_decisions",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    review_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assessment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assignment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    decision_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    reviewer_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    reviewer_role = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    previous_decision_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    decided_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_human_inspection_decisions", x => x.id);
                    table.ForeignKey(
                        name: "FK_human_inspection_decisions_human_inspection_decisions_previous_decision_id",
                        column: x => x.previous_decision_id,
                        principalTable: "human_inspection_decisions",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_human_inspection_decisions_human_inspection_reviews_review_id",
                        column: x => x.review_id,
                        principalTable: "human_inspection_reviews",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_human_inspection_decisions_quality_assessments_assessment_id",
                        column: x => x.assessment_id,
                        principalTable: "quality_assessments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_human_inspection_decisions_users_reviewer_id",
                        column: x => x.reviewer_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_human_inspection_decisions_work_assignments_assignment_id",
                        column: x => x.assignment_id,
                        principalTable: "work_assignments",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "inspection_escalations",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assessment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    review_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    escalation_reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    severity = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'HIGH'"),
                    escalated_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assigned_role = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    assigned_reviewer_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    status = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'OPEN'"),
                    resolution_notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    resolved_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inspection_escalations", x => x.id);
                    table.ForeignKey(
                        name: "FK_inspection_escalations_human_inspection_reviews_review_id",
                        column: x => x.review_id,
                        principalTable: "human_inspection_reviews",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_inspection_escalations_quality_assessments_assessment_id",
                        column: x => x.assessment_id,
                        principalTable: "quality_assessments",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_inspection_escalations_users_assigned_reviewer_id",
                        column: x => x.assigned_reviewer_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_inspection_escalations_users_escalated_by",
                        column: x => x.escalated_by,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ai_detections",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    inference_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    class_id = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    class_label = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    confidence = table.Column<double>(type: "float", nullable: false),
                    bounding_box_json = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    segmentation_reference = table.Column<string>(type: "nvarchar(256)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_detections", x => x.id);
                    table.ForeignKey(
                        name: "FK_ai_detections_ai_inferences_inference_id",
                        column: x => x.inference_id,
                        principalTable: "ai_inferences",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ai_image_quality",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    inference_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    resolution_width = table.Column<int>(type: "int", nullable: false),
                    resolution_height = table.Column<int>(type: "int", nullable: false),
                    blur_score = table.Column<double>(type: "float", nullable: false),
                    brightness_score = table.Column<double>(type: "float", nullable: false),
                    contrast_score = table.Column<double>(type: "float", nullable: false),
                    quality_status = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    warnings_json = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_image_quality", x => x.id);
                    table.ForeignKey(
                        name: "FK_ai_image_quality_ai_inferences_inference_id",
                        column: x => x.inference_id,
                        principalTable: "ai_inferences",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "defect_history_events",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    defect_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    previous_status = table.Column<string>(type: "nvarchar(32)", nullable: true),
                    new_status = table.Column<string>(type: "nvarchar(32)", nullable: false),
                    action_taken = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    actor_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    actor_role = table.Column<string>(type: "nvarchar(32)", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_defect_history_events", x => x.id);
                    table.ForeignKey(
                        name: "FK_defect_history_events_infrastructure_defects_defect_id",
                        column: x => x.defect_id,
                        principalTable: "infrastructure_defects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_defect_history_events_users_actor_id",
                        column: x => x.actor_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "defect_similarity_candidates",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    defect_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    candidate_defect_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    similarity_score = table.Column<decimal>(type: "numeric(5,4)", nullable: false),
                    spatial_distance_meters = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    temporal_distance_days = table.Column<int>(type: "int", nullable: true),
                    comparison_basis = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    human_confirmed = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "NULL"),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_defect_similarity_candidates", x => x.id);
                    table.ForeignKey(
                        name: "FK_defect_similarity_candidates_infrastructure_defects_candidate_defect_id",
                        column: x => x.candidate_defect_id,
                        principalTable: "infrastructure_defects",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_defect_similarity_candidates_infrastructure_defects_defect_id",
                        column: x => x.defect_id,
                        principalTable: "infrastructure_defects",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "corrective_actions",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    action_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    assessment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assignment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    finding_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    vendor_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    assigned_inspector_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    action_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    priority = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'MEDIUM'"),
                    severity = table.Column<string>(type: "nvarchar(32)", nullable: false, defaultValueSql: "'HIGH'"),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'OPEN'"),
                    due_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    submitted_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    verified_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    closed_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: true),
                    vendor_notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    reviewer_remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    updated_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_corrective_actions", x => x.id);
                    table.ForeignKey(
                        name: "FK_corrective_actions_quality_assessment_findings_finding_id",
                        column: x => x.finding_id,
                        principalTable: "quality_assessment_findings",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_corrective_actions_quality_assessments_assessment_id",
                        column: x => x.assessment_id,
                        principalTable: "quality_assessments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_corrective_actions_users_assigned_inspector_id",
                        column: x => x.assigned_inspector_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_corrective_actions_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_corrective_actions_vendors_vendor_id",
                        column: x => x.vendor_id,
                        principalTable: "vendors",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_corrective_actions_work_assignments_assignment_id",
                        column: x => x.assignment_id,
                        principalTable: "work_assignments",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "physical_measurements",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    measurement_code = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    assessment_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    finding_id = table.Column<string>(type: "nvarchar(36)", nullable: true),
                    measurement_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    measured_value = table.Column<double>(type: "float", nullable: false),
                    unit = table.Column<string>(type: "nvarchar(32)", nullable: false),
                    measurement_method = table.Column<string>(type: "nvarchar(128)", nullable: true),
                    instrument_reference = table.Column<string>(type: "nvarchar(128)", nullable: true),
                    calibration_reference = table.Column<string>(type: "nvarchar(128)", nullable: true),
                    inspector_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    specification_reference = table.Column<string>(type: "nvarchar(255)", nullable: true),
                    specification_version = table.Column<string>(type: "nvarchar(64)", nullable: true),
                    min_acceptable_value = table.Column<double>(type: "float", nullable: true),
                    max_acceptable_value = table.Column<double>(type: "float", nullable: true),
                    verification_status = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'PENDING'"),
                    remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    measured_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_physical_measurements", x => x.id);
                    table.ForeignKey(
                        name: "FK_physical_measurements_quality_assessment_findings_finding_id",
                        column: x => x.finding_id,
                        principalTable: "quality_assessment_findings",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_physical_measurements_quality_assessments_assessment_id",
                        column: x => x.assessment_id,
                        principalTable: "quality_assessments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_physical_measurements_users_inspector_id",
                        column: x => x.inspector_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "financial_transactions",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    payment_authorization_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    transaction_type = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(15,2)", nullable: false),
                    currency = table.Column<string>(type: "nvarchar(10)", nullable: false, defaultValueSql: "'USD'"),
                    transaction_reference = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(64)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    simulation_mode = table.Column<bool>(type: "bit", nullable: false, defaultValueSql: "1"),
                    created_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_financial_transactions", x => x.id);
                    table.ForeignKey(
                        name: "FK_financial_transactions_payment_authorizations_payment_authorization_id",
                        column: x => x.payment_authorization_id,
                        principalTable: "payment_authorizations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "corrective_action_evidence",
                columns: table => new
                {
                    id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    corrective_action_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    evidence_id = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    submitted_by = table.Column<string>(type: "nvarchar(36)", nullable: false),
                    submission_type = table.Column<string>(type: "nvarchar(64)", nullable: false, defaultValueSql: "'REWORK_COMPLETION'"),
                    submitted_at = table.Column<DateTimeOffset>(type: "datetimeoffset(6)", nullable: false, defaultValueSql: "SYSDATETIMEOFFSET()"),
                    remarks = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_corrective_action_evidence", x => x.id);
                    table.ForeignKey(
                        name: "FK_corrective_action_evidence_corrective_actions_corrective_action_id",
                        column: x => x.corrective_action_id,
                        principalTable: "corrective_actions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_corrective_action_evidence_users_submitted_by",
                        column: x => x.submitted_by,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_corrective_action_evidence_work_evidence_evidence_id",
                        column: x => x.evidence_id,
                        principalTable: "work_evidence",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "idx_ai_detections_class_id",
                table: "ai_detections",
                column: "class_id");

            migrationBuilder.CreateIndex(
                name: "idx_ai_detections_inference_id",
                table: "ai_detections",
                column: "inference_id");

            migrationBuilder.CreateIndex(
                name: "idx_ai_quality_inference_id",
                table: "ai_image_quality",
                column: "inference_id");

            migrationBuilder.CreateIndex(
                name: "idx_ai_inferences_assignment_id",
                table: "ai_inferences",
                column: "assignment_id");

            migrationBuilder.CreateIndex(
                name: "idx_ai_inferences_evidence_id",
                table: "ai_inferences",
                column: "evidence_id");

            migrationBuilder.CreateIndex(
                name: "idx_ai_inferences_project_id",
                table: "ai_inferences",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_ai_inferences_status",
                table: "ai_inferences",
                column: "processing_status");

            migrationBuilder.CreateIndex(
                name: "IX_ai_inferences_created_by",
                table: "ai_inferences",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "uk_ai_inferences_inference_code",
                table: "ai_inferences",
                column: "inference_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_report_jobs_created",
                table: "analytics_report_jobs",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "idx_report_jobs_type",
                table: "analytics_report_jobs",
                column: "report_type");

            migrationBuilder.CreateIndex(
                name: "idx_report_jobs_user",
                table: "analytics_report_jobs",
                column: "requested_by");

            migrationBuilder.CreateIndex(
                name: "uk_analytics_report_jobs_report_code",
                table: "analytics_report_jobs",
                column: "report_code",
                unique: true,
                filter: "[report_code] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "uk_audit_chain_heads_chain_scope",
                table: "audit_chain_heads",
                column: "chain_scope",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_audit_events_actor",
                table: "audit_events",
                column: "actor_id");

            migrationBuilder.CreateIndex(
                name: "idx_audit_events_category",
                table: "audit_events",
                column: "event_category");

            migrationBuilder.CreateIndex(
                name: "idx_audit_events_chain",
                table: "audit_events",
                columns: new[] { "chain_scope", "sequence_number" });

            migrationBuilder.CreateIndex(
                name: "idx_audit_events_code",
                table: "audit_events",
                column: "event_code");

            migrationBuilder.CreateIndex(
                name: "idx_audit_events_created_at",
                table: "audit_events",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "idx_audit_events_created_desc",
                table: "audit_events",
                column: "created_at",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "idx_audit_events_entity",
                table: "audit_events",
                columns: new[] { "entity_type", "entity_id" });

            migrationBuilder.CreateIndex(
                name: "idx_audit_events_entity_lookup",
                table: "audit_events",
                columns: new[] { "entity_type", "entity_id", "created_at" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "idx_audit_events_outcome",
                table: "audit_events",
                column: "outcome");

            migrationBuilder.CreateIndex(
                name: "idx_audit_events_project",
                table: "audit_events",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_audit_events_vendor",
                table: "audit_events",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "idx_auth_audit_event_type",
                table: "authentication_audit",
                column: "event_type");

            migrationBuilder.CreateIndex(
                name: "idx_auth_audit_timestamp",
                table: "authentication_audit",
                column: "event_timestamp");

            migrationBuilder.CreateIndex(
                name: "idx_auth_audit_user_id",
                table: "authentication_audit",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "idx_contract_docs_contract",
                table: "contract_documents",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "idx_contract_docs_hash",
                table: "contract_documents",
                column: "sha256_hash");

            migrationBuilder.CreateIndex(
                name: "IX_contract_documents_uploaded_by",
                table: "contract_documents",
                column: "uploaded_by");

            migrationBuilder.CreateIndex(
                name: "idx_req_evid_assign",
                table: "contract_requirement_evidence",
                column: "assignment_id");

            migrationBuilder.CreateIndex(
                name: "idx_req_evid_evid",
                table: "contract_requirement_evidence",
                column: "evidence_id");

            migrationBuilder.CreateIndex(
                name: "idx_req_evid_req",
                table: "contract_requirement_evidence",
                column: "requirement_id");

            migrationBuilder.CreateIndex(
                name: "idx_req_evid_status",
                table: "contract_requirement_evidence",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_contract_requirement_evidence_measured_by",
                table: "contract_requirement_evidence",
                column: "measured_by");

            migrationBuilder.CreateIndex(
                name: "IX_contract_requirement_evidence_waived_by",
                table: "contract_requirement_evidence",
                column: "waived_by");

            migrationBuilder.CreateIndex(
                name: "idx_req_approval_status",
                table: "contract_requirements",
                column: "approval_status");

            migrationBuilder.CreateIndex(
                name: "idx_req_category",
                table: "contract_requirements",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "idx_req_contract",
                table: "contract_requirements",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "idx_req_project",
                table: "contract_requirements",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_req_zone",
                table: "contract_requirements",
                column: "work_zone_id");

            migrationBuilder.CreateIndex(
                name: "IX_contract_requirements_approved_by",
                table: "contract_requirements",
                column: "approved_by");

            migrationBuilder.CreateIndex(
                name: "uk_contract_requirements_requirement_code",
                table: "contract_requirements",
                column: "requirement_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_cae_action",
                table: "corrective_action_evidence",
                column: "corrective_action_id");

            migrationBuilder.CreateIndex(
                name: "idx_cae_evidence",
                table: "corrective_action_evidence",
                column: "evidence_id");

            migrationBuilder.CreateIndex(
                name: "IX_corrective_action_evidence_submitted_by",
                table: "corrective_action_evidence",
                column: "submitted_by");

            migrationBuilder.CreateIndex(
                name: "idx_ca_assessment",
                table: "corrective_actions",
                column: "assessment_id");

            migrationBuilder.CreateIndex(
                name: "idx_ca_assignment",
                table: "corrective_actions",
                column: "assignment_id");

            migrationBuilder.CreateIndex(
                name: "idx_ca_inspector",
                table: "corrective_actions",
                column: "assigned_inspector_id");

            migrationBuilder.CreateIndex(
                name: "idx_ca_status",
                table: "corrective_actions",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_ca_vendor",
                table: "corrective_actions",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "IX_corrective_actions_created_by",
                table: "corrective_actions",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_corrective_actions_finding_id",
                table: "corrective_actions",
                column: "finding_id");

            migrationBuilder.CreateIndex(
                name: "uk_corrective_actions_action_code",
                table: "corrective_actions",
                column: "action_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_defect_hist_defect",
                table: "defect_history_events",
                column: "defect_id");

            migrationBuilder.CreateIndex(
                name: "IX_defect_history_events_actor_id",
                table: "defect_history_events",
                column: "actor_id");

            migrationBuilder.CreateIndex(
                name: "idx_defect_sim_candidate",
                table: "defect_similarity_candidates",
                column: "candidate_defect_id");

            migrationBuilder.CreateIndex(
                name: "idx_defect_sim_defect",
                table: "defect_similarity_candidates",
                column: "defect_id");

            migrationBuilder.CreateIndex(
                name: "idx_fad_request",
                table: "financial_approval_decisions",
                column: "payment_request_id");

            migrationBuilder.CreateIndex(
                name: "idx_fad_reviewer",
                table: "financial_approval_decisions",
                column: "reviewer_id");

            migrationBuilder.CreateIndex(
                name: "idx_fad_type",
                table: "financial_approval_decisions",
                column: "decision_type");

            migrationBuilder.CreateIndex(
                name: "IX_financial_approval_decisions_previous_decision_id",
                table: "financial_approval_decisions",
                column: "previous_decision_id");

            migrationBuilder.CreateIndex(
                name: "idx_ft_auth",
                table: "financial_transactions",
                column: "payment_authorization_id");

            migrationBuilder.CreateIndex(
                name: "idx_ft_type",
                table: "financial_transactions",
                column: "transaction_type");

            migrationBuilder.CreateIndex(
                name: "uk_financial_transactions_transaction_reference",
                table: "financial_transactions",
                column: "transaction_reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_hid_assessment",
                table: "human_inspection_decisions",
                column: "assessment_id");

            migrationBuilder.CreateIndex(
                name: "idx_hid_assignment",
                table: "human_inspection_decisions",
                column: "assignment_id");

            migrationBuilder.CreateIndex(
                name: "idx_hid_review",
                table: "human_inspection_decisions",
                column: "review_id");

            migrationBuilder.CreateIndex(
                name: "idx_hid_type",
                table: "human_inspection_decisions",
                column: "decision_type");

            migrationBuilder.CreateIndex(
                name: "IX_human_inspection_decisions_previous_decision_id",
                table: "human_inspection_decisions",
                column: "previous_decision_id");

            migrationBuilder.CreateIndex(
                name: "IX_human_inspection_decisions_reviewer_id",
                table: "human_inspection_decisions",
                column: "reviewer_id");

            migrationBuilder.CreateIndex(
                name: "idx_hir_assessment",
                table: "human_inspection_reviews",
                column: "assessment_id");

            migrationBuilder.CreateIndex(
                name: "idx_hir_assignment",
                table: "human_inspection_reviews",
                column: "assignment_id");

            migrationBuilder.CreateIndex(
                name: "idx_hir_priority",
                table: "human_inspection_reviews",
                column: "priority");

            migrationBuilder.CreateIndex(
                name: "idx_hir_reviewer",
                table: "human_inspection_reviews",
                column: "reviewer_id");

            migrationBuilder.CreateIndex(
                name: "idx_hir_status",
                table: "human_inspection_reviews",
                column: "review_status");

            migrationBuilder.CreateIndex(
                name: "uk_human_inspection_reviews_review_code",
                table: "human_inspection_reviews",
                column: "review_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_defects_category",
                table: "infrastructure_defects",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "idx_defects_project",
                table: "infrastructure_defects",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_defects_recurring",
                table: "infrastructure_defects",
                column: "is_recurring");

            migrationBuilder.CreateIndex(
                name: "idx_defects_status",
                table: "infrastructure_defects",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_defects_vendor",
                table: "infrastructure_defects",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "idx_defects_zone",
                table: "infrastructure_defects",
                column: "work_zone_id");

            migrationBuilder.CreateIndex(
                name: "IX_infrastructure_defects_assignment_id",
                table: "infrastructure_defects",
                column: "assignment_id");

            migrationBuilder.CreateIndex(
                name: "IX_infrastructure_defects_evidence_id",
                table: "infrastructure_defects",
                column: "evidence_id");

            migrationBuilder.CreateIndex(
                name: "IX_infrastructure_defects_reviewed_by",
                table: "infrastructure_defects",
                column: "reviewed_by");

            migrationBuilder.CreateIndex(
                name: "uk_infrastructure_defects_defect_code",
                table: "infrastructure_defects",
                column: "defect_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_ie_assessment",
                table: "inspection_escalations",
                column: "assessment_id");

            migrationBuilder.CreateIndex(
                name: "idx_ie_review",
                table: "inspection_escalations",
                column: "review_id");

            migrationBuilder.CreateIndex(
                name: "idx_ie_status",
                table: "inspection_escalations",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_inspection_escalations_assigned_reviewer_id",
                table: "inspection_escalations",
                column: "assigned_reviewer_id");

            migrationBuilder.CreateIndex(
                name: "IX_inspection_escalations_escalated_by",
                table: "inspection_escalations",
                column: "escalated_by");

            migrationBuilder.CreateIndex(
                name: "idx_iv_request",
                table: "invoice_verifications",
                column: "payment_request_id");

            migrationBuilder.CreateIndex(
                name: "IX_invoice_verifications_verified_by",
                table: "invoice_verifications",
                column: "verified_by");

            migrationBuilder.CreateIndex(
                name: "idx_mv_milestone",
                table: "milestone_verifications",
                column: "milestone_id");

            migrationBuilder.CreateIndex(
                name: "idx_mv_status",
                table: "milestone_verifications",
                column: "verification_status");

            migrationBuilder.CreateIndex(
                name: "IX_milestone_verifications_verified_by",
                table: "milestone_verifications",
                column: "verified_by");

            migrationBuilder.CreateIndex(
                name: "idx_mwa_assignment",
                table: "milestone_work_assignments",
                column: "assignment_id");

            migrationBuilder.CreateIndex(
                name: "idx_mwa_milestone",
                table: "milestone_work_assignments",
                column: "milestone_id");

            migrationBuilder.CreateIndex(
                name: "uk_milestone_assignment",
                table: "milestone_work_assignments",
                columns: new[] { "milestone_id", "assignment_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_pa_code",
                table: "payment_authorizations",
                column: "payment_code");

            migrationBuilder.CreateIndex(
                name: "idx_pa_milestone",
                table: "payment_authorizations",
                column: "milestone_id");

            migrationBuilder.CreateIndex(
                name: "idx_pa_request",
                table: "payment_authorizations",
                column: "payment_request_id");

            migrationBuilder.CreateIndex(
                name: "idx_pa_status",
                table: "payment_authorizations",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_pa_vendor",
                table: "payment_authorizations",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "IX_payment_authorizations_authorized_by",
                table: "payment_authorizations",
                column: "authorized_by");

            migrationBuilder.CreateIndex(
                name: "IX_payment_authorizations_project_id",
                table: "payment_authorizations",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "uk_payment_authorizations_authorization_reference",
                table: "payment_authorizations",
                column: "authorization_reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uk_payment_authorizations_idempotency_key",
                table: "payment_authorizations",
                column: "idempotency_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uk_payment_authorizations_payment_code",
                table: "payment_authorizations",
                column: "payment_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_prd_request",
                table: "payment_request_documents",
                column: "payment_request_id");

            migrationBuilder.CreateIndex(
                name: "IX_payment_request_documents_uploaded_by",
                table: "payment_request_documents",
                column: "uploaded_by");

            migrationBuilder.CreateIndex(
                name: "idx_pm_assessment",
                table: "physical_measurements",
                column: "assessment_id");

            migrationBuilder.CreateIndex(
                name: "idx_pm_finding",
                table: "physical_measurements",
                column: "finding_id");

            migrationBuilder.CreateIndex(
                name: "idx_pm_status",
                table: "physical_measurements",
                column: "verification_status");

            migrationBuilder.CreateIndex(
                name: "IX_physical_measurements_inspector_id",
                table: "physical_measurements",
                column: "inspector_id");

            migrationBuilder.CreateIndex(
                name: "uk_physical_measurements_measurement_code",
                table: "physical_measurements",
                column: "measurement_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_contracts_contractor",
                table: "project_contracts",
                column: "contractor_id");

            migrationBuilder.CreateIndex(
                name: "idx_contracts_project",
                table: "project_contracts",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_contracts_status",
                table: "project_contracts",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_project_contracts_uploaded_by",
                table: "project_contracts",
                column: "uploaded_by");

            migrationBuilder.CreateIndex(
                name: "uk_project_contracts_contract_code",
                table: "project_contracts",
                column: "contract_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_pm_assignments_manager",
                table: "project_manager_assignments",
                column: "manager_id");

            migrationBuilder.CreateIndex(
                name: "idx_pm_assignments_project",
                table: "project_manager_assignments",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "IX_project_manager_assignments_assigned_by",
                table: "project_manager_assignments",
                column: "assigned_by");

            migrationBuilder.CreateIndex(
                name: "idx_pm_agreement",
                table: "project_milestones",
                column: "agreement_id");

            migrationBuilder.CreateIndex(
                name: "idx_pm_code",
                table: "project_milestones",
                column: "milestone_code");

            migrationBuilder.CreateIndex(
                name: "idx_pm_project",
                table: "project_milestones",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_pm_status",
                table: "project_milestones",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_pm_vendor",
                table: "project_milestones",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "IX_project_milestones_approved_by",
                table: "project_milestones",
                column: "approved_by");

            migrationBuilder.CreateIndex(
                name: "IX_project_milestones_created_by",
                table: "project_milestones",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "uk_project_milestones_milestone_code",
                table: "project_milestones",
                column: "milestone_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_risk_alerts_category",
                table: "project_risk_alerts",
                column: "risk_category");

            migrationBuilder.CreateIndex(
                name: "idx_risk_alerts_level",
                table: "project_risk_alerts",
                column: "risk_level");

            migrationBuilder.CreateIndex(
                name: "idx_risk_alerts_project",
                table: "project_risk_alerts",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_risk_alerts_status",
                table: "project_risk_alerts",
                column: "alert_status");

            migrationBuilder.CreateIndex(
                name: "IX_project_risk_alerts_assessment_id",
                table: "project_risk_alerts",
                column: "assessment_id");

            migrationBuilder.CreateIndex(
                name: "IX_project_risk_alerts_resolved_by",
                table: "project_risk_alerts",
                column: "resolved_by");

            migrationBuilder.CreateIndex(
                name: "IX_project_risk_alerts_vendor_id",
                table: "project_risk_alerts",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "IX_project_risk_alerts_work_assignment_id",
                table: "project_risk_alerts",
                column: "work_assignment_id");

            migrationBuilder.CreateIndex(
                name: "IX_project_risk_alerts_work_zone_id",
                table: "project_risk_alerts",
                column: "work_zone_id");

            migrationBuilder.CreateIndex(
                name: "idx_risk_assess_level",
                table: "project_risk_assessments",
                column: "overall_risk_level");

            migrationBuilder.CreateIndex(
                name: "idx_risk_assess_project",
                table: "project_risk_assessments",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "IX_project_risk_assessments_work_zone_id",
                table: "project_risk_assessments",
                column: "work_zone_id");

            migrationBuilder.CreateIndex(
                name: "uk_project_risk_assessments_assessment_code",
                table: "project_risk_assessments",
                column: "assessment_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_project_vendors_proj",
                table: "project_vendors",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_project_vendors_status",
                table: "project_vendors",
                column: "association_status");

            migrationBuilder.CreateIndex(
                name: "idx_project_vendors_vnd",
                table: "project_vendors",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "IX_project_vendors_associated_by",
                table: "project_vendors",
                column: "associated_by");

            migrationBuilder.CreateIndex(
                name: "idx_projects_code",
                table: "projects",
                column: "project_code");

            migrationBuilder.CreateIndex(
                name: "idx_projects_created_by",
                table: "projects",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "idx_projects_pincode",
                table: "projects",
                column: "primary_pincode");

            migrationBuilder.CreateIndex(
                name: "idx_projects_pm",
                table: "projects",
                column: "project_manager_id");

            migrationBuilder.CreateIndex(
                name: "idx_projects_region",
                table: "projects",
                column: "region");

            migrationBuilder.CreateIndex(
                name: "idx_projects_status",
                table: "projects",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "uk_projects_project_code",
                table: "projects",
                column: "project_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_qaf_assessment",
                table: "quality_assessment_findings",
                column: "assessment_id");

            migrationBuilder.CreateIndex(
                name: "idx_qaf_evidence",
                table: "quality_assessment_findings",
                column: "evidence_id");

            migrationBuilder.CreateIndex(
                name: "idx_qaf_outcome",
                table: "quality_assessment_findings",
                column: "outcome");

            migrationBuilder.CreateIndex(
                name: "IX_quality_assessment_findings_criterion_id",
                table: "quality_assessment_findings",
                column: "criterion_id");

            migrationBuilder.CreateIndex(
                name: "idx_qa_assignment",
                table: "quality_assessments",
                column: "assignment_id");

            migrationBuilder.CreateIndex(
                name: "idx_qa_predecessor",
                table: "quality_assessments",
                column: "predecessor_assessment_id");

            migrationBuilder.CreateIndex(
                name: "idx_qa_status",
                table: "quality_assessments",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_quality_assessments_created_by",
                table: "quality_assessments",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_quality_assessments_template_id",
                table: "quality_assessments",
                column: "template_id");

            migrationBuilder.CreateIndex(
                name: "uk_quality_assessments_assessment_code",
                table: "quality_assessments",
                column: "assessment_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_qic_category",
                table: "quality_inspection_criteria",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "idx_qic_template",
                table: "quality_inspection_criteria",
                column: "template_id");

            migrationBuilder.CreateIndex(
                name: "uk_criteria_template_code",
                table: "quality_inspection_criteria",
                columns: new[] { "template_id", "criterion_code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_qit_work_type",
                table: "quality_inspection_templates",
                column: "work_type");

            migrationBuilder.CreateIndex(
                name: "uk_quality_inspection_templates_template_code",
                table: "quality_inspection_templates",
                column: "template_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_refresh_tokens_token_hash",
                table: "refresh_tokens",
                column: "token_hash");

            migrationBuilder.CreateIndex(
                name: "idx_refresh_tokens_user_id",
                table: "refresh_tokens",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "uk_refresh_tokens_token_hash",
                table: "refresh_tokens",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uk_system_metadata_key",
                table: "system_metadata",
                column: "key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_users_email",
                table: "users",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "idx_users_role",
                table: "users",
                column: "role");

            migrationBuilder.CreateIndex(
                name: "idx_users_status",
                table: "users",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "uk_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_vav_agreement",
                table: "vendor_agreement_versions",
                column: "agreement_id");

            migrationBuilder.CreateIndex(
                name: "idx_vav_version",
                table: "vendor_agreement_versions",
                columns: new[] { "agreement_id", "version_number" });

            migrationBuilder.CreateIndex(
                name: "IX_vendor_agreement_versions_approved_by",
                table: "vendor_agreement_versions",
                column: "approved_by");

            migrationBuilder.CreateIndex(
                name: "IX_vendor_agreement_versions_changed_by",
                table: "vendor_agreement_versions",
                column: "changed_by");

            migrationBuilder.CreateIndex(
                name: "idx_va_code",
                table: "vendor_agreements",
                column: "agreement_code");

            migrationBuilder.CreateIndex(
                name: "idx_va_project",
                table: "vendor_agreements",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_va_status",
                table: "vendor_agreements",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_va_vendor",
                table: "vendor_agreements",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "IX_vendor_agreements_created_by",
                table: "vendor_agreements",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "uk_vendor_agreements_agreement_code",
                table: "vendor_agreements",
                column: "agreement_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_vpr_code",
                table: "vendor_payment_requests",
                column: "payment_request_code");

            migrationBuilder.CreateIndex(
                name: "idx_vpr_milestone",
                table: "vendor_payment_requests",
                column: "milestone_id");

            migrationBuilder.CreateIndex(
                name: "idx_vpr_project",
                table: "vendor_payment_requests",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_vpr_status",
                table: "vendor_payment_requests",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_vpr_vendor",
                table: "vendor_payment_requests",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "IX_vendor_payment_requests_agreement_id",
                table: "vendor_payment_requests",
                column: "agreement_id");

            migrationBuilder.CreateIndex(
                name: "IX_vendor_payment_requests_created_by",
                table: "vendor_payment_requests",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_vendor_payment_requests_finance_reviewer_id",
                table: "vendor_payment_requests",
                column: "finance_reviewer_id");

            migrationBuilder.CreateIndex(
                name: "uk_vendor_payment_requests_payment_request_code",
                table: "vendor_payment_requests",
                column: "payment_request_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uk_vpr_invoice",
                table: "vendor_payment_requests",
                columns: new[] { "project_id", "vendor_id", "invoice_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_perf_snapshot_calc",
                table: "vendor_performance_snapshots",
                column: "calculated_at");

            migrationBuilder.CreateIndex(
                name: "idx_perf_snapshot_project",
                table: "vendor_performance_snapshots",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_perf_snapshot_vendor",
                table: "vendor_performance_snapshots",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "IX_vendor_performance_snapshots_scoring_configuration_id",
                table: "vendor_performance_snapshots",
                column: "scoring_configuration_id");

            migrationBuilder.CreateIndex(
                name: "idx_vendor_scoring_active",
                table: "vendor_scoring_configurations",
                column: "active");

            migrationBuilder.CreateIndex(
                name: "IX_vendor_scoring_configurations_created_by",
                table: "vendor_scoring_configurations",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "idx_vendor_services_cat",
                table: "vendor_service_categories",
                column: "service_category");

            migrationBuilder.CreateIndex(
                name: "idx_vendors_code",
                table: "vendors",
                column: "vendor_code");

            migrationBuilder.CreateIndex(
                name: "idx_vendors_email",
                table: "vendors",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "idx_vendors_pincode",
                table: "vendors",
                column: "pincode");

            migrationBuilder.CreateIndex(
                name: "idx_vendors_status",
                table: "vendors",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_vendors_user_id",
                table: "vendors",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_vendors_created_by",
                table: "vendors",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "uk_vendors_vendor_code",
                table: "vendors",
                column: "vendor_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_assignments_code",
                table: "work_assignments",
                column: "assignment_code");

            migrationBuilder.CreateIndex(
                name: "idx_assignments_dates",
                table: "work_assignments",
                columns: new[] { "planned_start_date", "target_end_date" });

            migrationBuilder.CreateIndex(
                name: "idx_assignments_priority",
                table: "work_assignments",
                column: "priority");

            migrationBuilder.CreateIndex(
                name: "idx_assignments_proj_status",
                table: "work_assignments",
                columns: new[] { "project_id", "status" });

            migrationBuilder.CreateIndex(
                name: "idx_assignments_proj_zone",
                table: "work_assignments",
                columns: new[] { "project_id", "work_zone_id" });

            migrationBuilder.CreateIndex(
                name: "idx_assignments_project",
                table: "work_assignments",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_assignments_release_status",
                table: "work_assignments",
                column: "release_status");

            migrationBuilder.CreateIndex(
                name: "idx_assignments_status",
                table: "work_assignments",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_assignments_vend_status",
                table: "work_assignments",
                columns: new[] { "vendor_id", "status" });

            migrationBuilder.CreateIndex(
                name: "idx_assignments_vendor",
                table: "work_assignments",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "idx_assignments_work_type",
                table: "work_assignments",
                column: "work_type");

            migrationBuilder.CreateIndex(
                name: "idx_assignments_zone",
                table: "work_assignments",
                column: "work_zone_id");

            migrationBuilder.CreateIndex(
                name: "IX_work_assignments_created_by",
                table: "work_assignments",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_work_assignments_released_by",
                table: "work_assignments",
                column: "released_by");

            migrationBuilder.CreateIndex(
                name: "uk_work_assignments_assignment_code",
                table: "work_assignments",
                column: "assignment_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_evidence_assignment",
                table: "work_evidence",
                column: "assignment_id");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_category",
                table: "work_evidence",
                column: "evidence_category");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_code",
                table: "work_evidence",
                column: "evidence_code");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_device_integrity",
                table: "work_evidence",
                column: "device_integrity_status");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_duplicate_status",
                table: "work_evidence",
                column: "duplicate_status");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_geofence_status",
                table: "work_evidence",
                column: "geofence_status");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_is_deleted",
                table: "work_evidence",
                column: "is_deleted");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_perceptual_hash",
                table: "work_evidence",
                column: "perceptual_hash");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_processing_status",
                table: "work_evidence",
                column: "processing_status");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_project",
                table: "work_evidence",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_review_status",
                table: "work_evidence",
                column: "review_status");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_server_receipt",
                table: "work_evidence",
                column: "server_receipt_timestamp");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_uploaded_at",
                table: "work_evidence",
                column: "uploaded_at");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_uploader",
                table: "work_evidence",
                column: "uploaded_by");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_vendor",
                table: "work_evidence",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "idx_evidence_work_zone",
                table: "work_evidence",
                column: "work_zone_id");

            migrationBuilder.CreateIndex(
                name: "IX_work_evidence_duplicate_of_evidence_id",
                table: "work_evidence",
                column: "duplicate_of_evidence_id");

            migrationBuilder.CreateIndex(
                name: "IX_work_evidence_reviewed_by",
                table: "work_evidence",
                column: "reviewed_by");

            migrationBuilder.CreateIndex(
                name: "uk_work_evidence_duplicate_status",
                table: "work_evidence",
                column: "duplicate_status",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uk_work_evidence_evidence_code",
                table: "work_evidence",
                column: "evidence_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_wtd_active",
                table: "work_type_dependencies",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "idx_wtd_predecessor",
                table: "work_type_dependencies",
                column: "predecessor_work_type");

            migrationBuilder.CreateIndex(
                name: "idx_wtd_project",
                table: "work_type_dependencies",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_wtd_successor",
                table: "work_type_dependencies",
                column: "successor_work_type");

            migrationBuilder.CreateIndex(
                name: "idx_work_zones_code",
                table: "work_zones",
                column: "zone_code");

            migrationBuilder.CreateIndex(
                name: "idx_work_zones_exclusive_lock",
                table: "work_zones",
                column: "is_exclusive_lock_enabled");

            migrationBuilder.CreateIndex(
                name: "idx_work_zones_locality",
                table: "work_zones",
                column: "locality");

            migrationBuilder.CreateIndex(
                name: "idx_work_zones_pincode",
                table: "work_zones",
                column: "pincode");

            migrationBuilder.CreateIndex(
                name: "idx_work_zones_project",
                table: "work_zones",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_work_zones_status",
                table: "work_zones",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_work_zones_created_by",
                table: "work_zones",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "uk_work_zones_zone_code",
                table: "work_zones",
                column: "zone_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_worker_susp_status",
                table: "worker_access_suspensions",
                column: "suspension_status");

            migrationBuilder.CreateIndex(
                name: "idx_worker_susp_worker",
                table: "worker_access_suspensions",
                column: "worker_id");

            migrationBuilder.CreateIndex(
                name: "IX_worker_access_suspensions_imposed_by",
                table: "worker_access_suspensions",
                column: "imposed_by");

            migrationBuilder.CreateIndex(
                name: "idx_worker_approvals_reviewer",
                table: "worker_approvals",
                column: "reviewer_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_approvals_worker",
                table: "worker_approvals",
                column: "worker_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_certs_expiry",
                table: "worker_certifications",
                column: "expiry_date");

            migrationBuilder.CreateIndex(
                name: "idx_worker_certs_status",
                table: "worker_certifications",
                column: "verification_status");

            migrationBuilder.CreateIndex(
                name: "idx_worker_certs_type",
                table: "worker_certifications",
                column: "certification_type");

            migrationBuilder.CreateIndex(
                name: "idx_worker_certs_worker",
                table: "worker_certifications",
                column: "worker_id");

            migrationBuilder.CreateIndex(
                name: "IX_worker_certifications_verified_by",
                table: "worker_certifications",
                column: "verified_by");

            migrationBuilder.CreateIndex(
                name: "idx_worker_consents_worker",
                table: "worker_consents",
                column: "worker_id");

            migrationBuilder.CreateIndex(
                name: "IX_worker_consents_recorded_by",
                table: "worker_consents",
                column: "recorded_by");

            migrationBuilder.CreateIndex(
                name: "idx_worker_documents_status",
                table: "worker_documents",
                column: "document_status");

            migrationBuilder.CreateIndex(
                name: "idx_worker_documents_worker",
                table: "worker_documents",
                column: "worker_id");

            migrationBuilder.CreateIndex(
                name: "IX_worker_documents_uploaded_by",
                table: "worker_documents",
                column: "uploaded_by");

            migrationBuilder.CreateIndex(
                name: "idx_worker_verif_status",
                table: "worker_identity_verifications",
                column: "verification_status");

            migrationBuilder.CreateIndex(
                name: "idx_worker_verif_worker",
                table: "worker_identity_verifications",
                column: "worker_id");

            migrationBuilder.CreateIndex(
                name: "IX_worker_identity_verifications_verified_by",
                table: "worker_identity_verifications",
                column: "verified_by");

            migrationBuilder.CreateIndex(
                name: "idx_worker_incidents_project",
                table: "worker_incidents",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_incidents_ref",
                table: "worker_incidents",
                column: "incident_reference");

            migrationBuilder.CreateIndex(
                name: "idx_worker_incidents_status",
                table: "worker_incidents",
                column: "incident_status");

            migrationBuilder.CreateIndex(
                name: "idx_worker_incidents_worker",
                table: "worker_incidents",
                column: "worker_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_incidents_zone",
                table: "worker_incidents",
                column: "work_zone_id");

            migrationBuilder.CreateIndex(
                name: "IX_worker_incidents_assigned_investigator_id",
                table: "worker_incidents",
                column: "assigned_investigator_id");

            migrationBuilder.CreateIndex(
                name: "IX_worker_incidents_reported_by",
                table: "worker_incidents",
                column: "reported_by");

            migrationBuilder.CreateIndex(
                name: "uk_worker_incidents_incident_reference",
                table: "worker_incidents",
                column: "incident_reference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_worker_notif_read",
                table: "worker_notifications",
                column: "read_at");

            migrationBuilder.CreateIndex(
                name: "idx_worker_notif_recipient",
                table: "worker_notifications",
                column: "recipient_user_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_assign_project",
                table: "worker_project_assignments",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_assign_status",
                table: "worker_project_assignments",
                column: "assignment_status");

            migrationBuilder.CreateIndex(
                name: "idx_worker_assign_vendor",
                table: "worker_project_assignments",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_assign_worker",
                table: "worker_project_assignments",
                column: "worker_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_assign_zone",
                table: "worker_project_assignments",
                column: "work_zone_id");

            migrationBuilder.CreateIndex(
                name: "IX_worker_project_assignments_assigned_by",
                table: "worker_project_assignments",
                column: "assigned_by");

            migrationBuilder.CreateIndex(
                name: "idx_worker_qr_status",
                table: "worker_qr_credentials",
                column: "credential_status");

            migrationBuilder.CreateIndex(
                name: "idx_worker_qr_token_hash",
                table: "worker_qr_credentials",
                column: "token_hash");

            migrationBuilder.CreateIndex(
                name: "idx_worker_qr_worker",
                table: "worker_qr_credentials",
                column: "worker_id");

            migrationBuilder.CreateIndex(
                name: "IX_worker_qr_credentials_issued_by",
                table: "worker_qr_credentials",
                column: "issued_by");

            migrationBuilder.CreateIndex(
                name: "uk_worker_qr_credentials_token_hash",
                table: "worker_qr_credentials",
                column: "token_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_worker_site_entry",
                table: "worker_site_access",
                column: "entry_time");

            migrationBuilder.CreateIndex(
                name: "idx_worker_site_exit",
                table: "worker_site_access",
                column: "exit_time");

            migrationBuilder.CreateIndex(
                name: "idx_worker_site_project",
                table: "worker_site_access",
                column: "project_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_site_status",
                table: "worker_site_access",
                column: "access_status");

            migrationBuilder.CreateIndex(
                name: "idx_worker_site_worker",
                table: "worker_site_access",
                column: "worker_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_site_zone",
                table: "worker_site_access",
                column: "work_zone_id");

            migrationBuilder.CreateIndex(
                name: "IX_worker_site_access_recording_officer_id",
                table: "worker_site_access",
                column: "recording_officer_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_vendor_status",
                table: "worker_vendor_associations",
                column: "association_status");

            migrationBuilder.CreateIndex(
                name: "idx_worker_vendor_vendor",
                table: "worker_vendor_associations",
                column: "vendor_id");

            migrationBuilder.CreateIndex(
                name: "idx_worker_vendor_worker",
                table: "worker_vendor_associations",
                column: "worker_id");

            migrationBuilder.CreateIndex(
                name: "idx_workers_code",
                table: "workers",
                column: "worker_code");

            migrationBuilder.CreateIndex(
                name: "idx_workers_created_by",
                table: "workers",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "idx_workers_mobile",
                table: "workers",
                column: "mobile_number");

            migrationBuilder.CreateIndex(
                name: "idx_workers_status",
                table: "workers",
                column: "current_status");

            migrationBuilder.CreateIndex(
                name: "uk_workers_worker_code",
                table: "workers",
                column: "worker_code",
                unique: true);
            migrationBuilder.Sql(@"
INSERT INTO system_metadata ([key], value)
VALUES ('schema_version', '1.0.0'), ('platform', 'InfraPulse AI');
INSERT INTO work_type_dependencies (
    id, project_id, predecessor_work_type, successor_work_type, 
    required_predecessor_status, requires_release_approval, is_active, priority, description
) VALUES
    ('dep-rule-001', NULL, 'TRENCHING', 'UNDERGROUND_CABLE_INSTALLATION', 'COMPLETED', 1, 1, 1, 'Excavation and trench preparation must be completed and released before laying underground cables.'),
    ('dep-rule-002', NULL, 'UNDERGROUND_CABLE_INSTALLATION', 'BACKFILLING', 'COMPLETED', 1, 1, 2, 'Underground cable installation must be completed and released before trench backfilling and compaction.'),
    ('dep-rule-003', NULL, 'BACKFILLING', 'ROAD_RESURFACING', 'COMPLETED', 1, 1, 3, 'Trench backfilling and sub-base restoration must be completed and released before road asphalt resurfacing.'),
    ('dep-rule-004', NULL, 'ROAD_RESURFACING', 'FINAL_INSPECTION', 'COMPLETED', 1, 1, 4, 'Road surface asphalt restoration must be completed and released before final quality inspection signoff.');
INSERT INTO quality_inspection_templates (id, template_code, work_type, name, version, description, is_active, created_at, updated_at)
VALUES
('tmpl-trench-001', 'QIT-TRENCHING-V1', 'TRENCHING', 'Trenching & Excavation Quality Checklist', '1.0.0', 'Mandatory quality inspection checklist for trench excavation, barricading, and physical depth verification.', 1, SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET()),
('tmpl-cable-001', 'QIT-CABLE-V1', 'UNDERGROUND_CABLE_INSTALLATION', 'Underground Cable Laying Quality Checklist', '1.0.0', 'Mandatory quality inspection for conduit integrity, cable bedding, and depth compliance.', 1, SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET()),
('tmpl-backfill-001', 'QIT-BACKFILL-V1', 'BACKFILLING', 'Backfilling & Compaction Quality Checklist', '1.0.0', 'Mandatory quality inspection for layer-by-layer backfill compaction and soil density.', 1, SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET()),
('tmpl-road-001', 'QIT-ROAD-V1', 'ROAD_RESURFACING', 'Road Resurfacing & Pavement Quality Checklist', '1.0.0', 'Mandatory quality inspection for asphalt thickness, surface cracks, potholes, and compaction.', 1, SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET()),
('tmpl-final-001', 'QIT-FINAL-V1', 'FINAL_INSPECTION', 'Comprehensive Infrastructure Final Inspection', '1.0.0', 'Final comprehensive engineering inspection across all deliverables and site restoration.', 1, SYSDATETIMEOFFSET(), SYSDATETIMEOFFSET());
INSERT INTO quality_inspection_criteria (id, template_id, criterion_code, name, description, category, is_mandatory, severity, target_detection_class, evaluation_rule_json, order_index, created_at)
VALUES
('crit-tr-01', 'tmpl-trench-001', 'TR-EVD-COMPL', 'Photographic Evidence Completeness', 'Requires photographic evidence across WORK_IN_PROGRESS, BEFORE_WORK, and AFTER_WORK phases.', 'EVIDENCE_COMPLETENESS', 1, 'CRITICAL', NULL, '{""min_photos"": 2, ""required_categories"": [""WORK_IN_PROGRESS"", ""AFTER_WORK""]}', 1, SYSDATETIMEOFFSET()),
('crit-tr-02', 'tmpl-trench-001', 'TR-IMG-QUAL', 'Optical Clarity and Lighting', 'Images must not be severely blurred or underexposed so physical site features can be examined.', 'IMAGE_QUALITY', 1, 'HIGH', NULL, '{""min_blur_score"": 50.0, ""min_contrast_score"": 15.0}', 2, SYSDATETIMEOFFSET()),
('crit-tr-03', 'tmpl-trench-001', 'TR-BAR-PRES', 'Trench Edge & Excavation Recognition', 'Automated computer vision detection of active excavation boundary and safety edge.', 'VISUAL_DETECTION', 0, 'MEDIUM', 'excavation_trench', '{""confidence_threshold"": 0.50}', 3, SYSDATETIMEOFFSET()),
('crit-tr-04', 'tmpl-trench-001', 'TR-SURF-CRACK', 'Structural Sidewall Crack Check', 'Sidewall fracture or surface cracking check along trench margins.', 'VISUAL_DETECTION', 1, 'HIGH', 'crack', '{""max_allowed_detections"": 0, ""confidence_threshold"": 0.60}', 4, SYSDATETIMEOFFSET()),
('crit-tr-05', 'tmpl-trench-001', 'TR-PHYS-DEPTH', 'Physical Trench Depth Verification', 'Physical measurement required: 2D photographs cannot reliably verify hidden depth. Must be confirmed with authorized calibrated measurement against project specification.', 'PHYSICAL_MEASUREMENT', 1, 'CRITICAL', NULL, '{""measurement_type"": ""TRENCH_DEPTH"", ""requires_authorized_spec"": true}', 5, SYSDATETIMEOFFSET());
INSERT INTO quality_inspection_criteria (id, template_id, criterion_code, name, description, category, is_mandatory, severity, target_detection_class, evaluation_rule_json, order_index, created_at)
VALUES
('crit-rd-01', 'tmpl-road-001', 'RD-EVD-COMPL', 'Resurfacing Evidence Completeness', 'Evidence documenting complete resurfaced segment.', 'EVIDENCE_COMPLETENESS', 1, 'CRITICAL', NULL, '{""min_photos"": 2, ""required_categories"": [""WORK_IN_PROGRESS"", ""AFTER_WORK""]}', 1, SYSDATETIMEOFFSET()),
('crit-rd-02', 'tmpl-road-001', 'RD-POTHOLE-CHK', 'Pothole & Cavity Detection', 'Verification that no unpaved potholes remain on the finished surface.', 'VISUAL_DETECTION', 1, 'CRITICAL', 'pothole', '{""max_allowed_detections"": 0, ""confidence_threshold"": 0.60}', 2, SYSDATETIMEOFFSET()),
('crit-rd-03', 'tmpl-road-001', 'RD-CRACK-CHK', 'Surface Crack Inspection', 'Surface crack detection on freshly laid pavement.', 'VISUAL_DETECTION', 1, 'HIGH', 'crack', '{""max_allowed_detections"": 0, ""confidence_threshold"": 0.60}', 3, SYSDATETIMEOFFSET()),
('crit-rd-04', 'tmpl-road-001', 'RD-THICK-VERIF', 'Asphalt Layer Thickness Verification', 'Physical core test measurement of asphalt layer thickness against project specification.', 'PHYSICAL_MEASUREMENT', 1, 'CRITICAL', NULL, '{""measurement_type"": ""ASPHALT_THICKNESS"", ""requires_authorized_spec"": true}', 4, SYSDATETIMEOFFSET());
INSERT INTO audit_chain_heads (id, chain_scope, last_sequence, last_event_hash, updated_at)
VALUES ('chain-head-global', 'GLOBAL', 0, '0000000000000000000000000000000000000000000000000000000000000000', SYSDATETIMEOFFSET());
INSERT INTO vendor_scoring_configurations (
    id, configuration_name, version, quality_weight, on_time_weight, evidence_weight, rework_weight, completion_weight, active, created_at
) VALUES (
    'cfg-default-v1', 'Standard Enterprise Infrastructure Weighting', 1, 30.00, 25.00, 15.00, 20.00, 10.00, 1, SYSDATETIMEOFFSET()
);
UPDATE quality_inspection_templates
SET contract_reference = 'INFRA-STD-SPEC-2026-V1',
    effective_start_date = '2026-01-01',
    effective_end_date = '2028-12-31',
    passing_score_threshold = 85.00
WHERE contract_reference IS NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ai_detections");

            migrationBuilder.DropTable(
                name: "ai_image_quality");

            migrationBuilder.DropTable(
                name: "analytics_report_jobs");

            migrationBuilder.DropTable(
                name: "audit_chain_heads");

            migrationBuilder.DropTable(
                name: "audit_events");

            migrationBuilder.DropTable(
                name: "authentication_audit");

            migrationBuilder.DropTable(
                name: "contract_documents");

            migrationBuilder.DropTable(
                name: "contract_requirement_evidence");

            migrationBuilder.DropTable(
                name: "corrective_action_evidence");

            migrationBuilder.DropTable(
                name: "defect_history_events");

            migrationBuilder.DropTable(
                name: "defect_similarity_candidates");

            migrationBuilder.DropTable(
                name: "financial_approval_decisions");

            migrationBuilder.DropTable(
                name: "financial_transactions");

            migrationBuilder.DropTable(
                name: "human_inspection_decisions");

            migrationBuilder.DropTable(
                name: "inspection_escalations");

            migrationBuilder.DropTable(
                name: "invoice_verifications");

            migrationBuilder.DropTable(
                name: "milestone_verifications");

            migrationBuilder.DropTable(
                name: "milestone_work_assignments");

            migrationBuilder.DropTable(
                name: "payment_request_documents");

            migrationBuilder.DropTable(
                name: "physical_measurements");

            migrationBuilder.DropTable(
                name: "project_manager_assignments");

            migrationBuilder.DropTable(
                name: "project_risk_alerts");

            migrationBuilder.DropTable(
                name: "project_vendors");

            migrationBuilder.DropTable(
                name: "refresh_tokens");

            migrationBuilder.DropTable(
                name: "system_metadata");

            migrationBuilder.DropTable(
                name: "vendor_agreement_versions");

            migrationBuilder.DropTable(
                name: "vendor_performance_snapshots");

            migrationBuilder.DropTable(
                name: "vendor_service_categories");

            migrationBuilder.DropTable(
                name: "work_type_dependencies");

            migrationBuilder.DropTable(
                name: "worker_access_suspensions");

            migrationBuilder.DropTable(
                name: "worker_approvals");

            migrationBuilder.DropTable(
                name: "worker_certifications");

            migrationBuilder.DropTable(
                name: "worker_consents");

            migrationBuilder.DropTable(
                name: "worker_documents");

            migrationBuilder.DropTable(
                name: "worker_identity_verifications");

            migrationBuilder.DropTable(
                name: "worker_incidents");

            migrationBuilder.DropTable(
                name: "worker_notifications");

            migrationBuilder.DropTable(
                name: "worker_project_assignments");

            migrationBuilder.DropTable(
                name: "worker_qr_credentials");

            migrationBuilder.DropTable(
                name: "worker_site_access");

            migrationBuilder.DropTable(
                name: "worker_vendor_associations");

            migrationBuilder.DropTable(
                name: "ai_inferences");

            migrationBuilder.DropTable(
                name: "contract_requirements");

            migrationBuilder.DropTable(
                name: "corrective_actions");

            migrationBuilder.DropTable(
                name: "infrastructure_defects");

            migrationBuilder.DropTable(
                name: "payment_authorizations");

            migrationBuilder.DropTable(
                name: "human_inspection_reviews");

            migrationBuilder.DropTable(
                name: "project_risk_assessments");

            migrationBuilder.DropTable(
                name: "vendor_scoring_configurations");

            migrationBuilder.DropTable(
                name: "workers");

            migrationBuilder.DropTable(
                name: "project_contracts");

            migrationBuilder.DropTable(
                name: "quality_assessment_findings");

            migrationBuilder.DropTable(
                name: "vendor_payment_requests");

            migrationBuilder.DropTable(
                name: "quality_assessments");

            migrationBuilder.DropTable(
                name: "quality_inspection_criteria");

            migrationBuilder.DropTable(
                name: "work_evidence");

            migrationBuilder.DropTable(
                name: "project_milestones");

            migrationBuilder.DropTable(
                name: "quality_inspection_templates");

            migrationBuilder.DropTable(
                name: "work_assignments");

            migrationBuilder.DropTable(
                name: "vendor_agreements");

            migrationBuilder.DropTable(
                name: "work_zones");

            migrationBuilder.DropTable(
                name: "vendors");

            migrationBuilder.DropTable(
                name: "projects");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropSequence(
                name: "agreement_seq");

            migrationBuilder.DropSequence(
                name: "ai_inference_seq");

            migrationBuilder.DropSequence(
                name: "audit_seq");

            migrationBuilder.DropSequence(
                name: "contract_code_seq");

            migrationBuilder.DropSequence(
                name: "corrective_action_seq");

            migrationBuilder.DropSequence(
                name: "defect_code_seq");

            migrationBuilder.DropSequence(
                name: "financial_txn_seq");

            migrationBuilder.DropSequence(
                name: "human_review_seq");

            migrationBuilder.DropSequence(
                name: "measurement_seq");

            migrationBuilder.DropSequence(
                name: "milestone_seq");

            migrationBuilder.DropSequence(
                name: "payment_auth_seq");

            migrationBuilder.DropSequence(
                name: "payment_request_seq");

            migrationBuilder.DropSequence(
                name: "quality_assessment_seq");

            migrationBuilder.DropSequence(
                name: "report_seq");

            migrationBuilder.DropSequence(
                name: "requirement_code_seq");

            migrationBuilder.DropSequence(
                name: "risk_alert_seq");

            migrationBuilder.DropSequence(
                name: "risk_assessment_seq");

            migrationBuilder.DropSequence(
                name: "work_assignment_seq");

            migrationBuilder.DropSequence(
                name: "work_evidence_seq");

            migrationBuilder.DropSequence(
                name: "worker_code_seq");

            migrationBuilder.DropSequence(
                name: "worker_incident_seq");
        }
    }
}
