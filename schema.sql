IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE SEQUENCE [agreement_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [ai_inference_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [audit_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [contract_code_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [corrective_action_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [defect_code_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [financial_txn_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [human_review_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [measurement_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [milestone_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [payment_auth_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [payment_request_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [quality_assessment_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [report_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [requirement_code_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [risk_alert_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [risk_assessment_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [work_assignment_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [work_evidence_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [worker_code_seq] START WITH 100001 INCREMENT BY 1 NO CYCLE;

CREATE SEQUENCE [worker_incident_seq] START WITH 1001 INCREMENT BY 1 NO CYCLE;

CREATE TABLE [audit_chain_heads] (
    [id] nvarchar(36) NOT NULL,
    [chain_scope] nvarchar(100) NOT NULL,
    [last_sequence] bigint NOT NULL DEFAULT (0),
    [last_event_hash] nvarchar(64) NOT NULL,
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_audit_chain_heads] PRIMARY KEY ([id])
);

CREATE TABLE [authentication_audit] (
    [id] bigint NOT NULL IDENTITY,
    [user_id] nvarchar(36) NULL,
    [email] nvarchar(255) NULL,
    [event_type] nvarchar(50) NOT NULL,
    [event_timestamp] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [ip_address] nvarchar(50) NULL,
    [user_agent] nvarchar(255) NULL,
    [outcome] nvarchar(20) NOT NULL,
    [additional_metadata] nvarchar(500) NULL,
    CONSTRAINT [PK_authentication_audit] PRIMARY KEY ([id])
);

CREATE TABLE [quality_inspection_templates] (
    [id] nvarchar(36) NOT NULL,
    [template_code] nvarchar(50) NOT NULL,
    [work_type] nvarchar(64) NOT NULL,
    [name] nvarchar(200) NOT NULL,
    [version] nvarchar(32) NOT NULL DEFAULT ('1.0.0'),
    [description] nvarchar(max) NULL,
    [is_active] bit NOT NULL DEFAULT (1),
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [contract_reference] nvarchar(128) NULL,
    [effective_start_date] date NULL,
    [effective_end_date] date NULL,
    [passing_score_threshold] numeric(5,2) NOT NULL DEFAULT (85.00),
    CONSTRAINT [PK_quality_inspection_templates] PRIMARY KEY ([id])
);

CREATE TABLE [system_metadata] (
    [id] int NOT NULL IDENTITY,
    [key] nvarchar(100) NOT NULL,
    [value] nvarchar(255) NOT NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_system_metadata] PRIMARY KEY ([id])
);

CREATE TABLE [users] (
    [id] nvarchar(36) NOT NULL,
    [full_name] nvarchar(255) NOT NULL,
    [email] nvarchar(255) NOT NULL,
    [password_hash] nvarchar(255) NOT NULL,
    [phone_number] nvarchar(50) NULL,
    [role] nvarchar(50) NOT NULL,
    [status] nvarchar(20) NOT NULL DEFAULT ('ACTIVE'),
    [email_verified] bit NULL DEFAULT (0),
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [last_login_at] datetimeoffset(6) NULL,
    CONSTRAINT [PK_users] PRIMARY KEY ([id])
);

CREATE TABLE [quality_inspection_criteria] (
    [id] nvarchar(36) NOT NULL,
    [template_id] nvarchar(36) NOT NULL,
    [criterion_code] nvarchar(50) NOT NULL,
    [name] nvarchar(200) NOT NULL,
    [description] nvarchar(max) NULL,
    [category] nvarchar(64) NOT NULL,
    [is_mandatory] bit NOT NULL DEFAULT (1),
    [severity] nvarchar(32) NOT NULL DEFAULT ('HIGH'),
    [target_detection_class] nvarchar(64) NULL,
    [evaluation_rule_json] nvarchar(max) NULL,
    [order_index] int NOT NULL DEFAULT (0),
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_quality_inspection_criteria] PRIMARY KEY ([id]),
    CONSTRAINT [FK_quality_inspection_criteria_quality_inspection_templates_template_id] FOREIGN KEY ([template_id]) REFERENCES [quality_inspection_templates] ([id]) ON DELETE CASCADE
);

CREATE TABLE [analytics_report_jobs] (
    [id] nvarchar(36) NOT NULL,
    [report_code] nvarchar(64) NULL,
    [report_type] nvarchar(50) NOT NULL,
    [title] nvarchar(200) NOT NULL,
    [requested_by] nvarchar(36) NOT NULL,
    [format] nvarchar(16) NOT NULL DEFAULT ('CSV'),
    [status] nvarchar(32) NOT NULL DEFAULT ('COMPLETED'),
    [filter_parameters] nvarchar(max) NULL,
    [record_count] int NULL DEFAULT (0),
    [output_reference] nvarchar(max) NULL,
    [error_message] nvarchar(max) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [completed_at] datetimeoffset(6) NULL,
    CONSTRAINT [PK_analytics_report_jobs] PRIMARY KEY ([id]),
    CONSTRAINT [FK_analytics_report_jobs_users_requested_by] FOREIGN KEY ([requested_by]) REFERENCES [users] ([id])
);

CREATE TABLE [audit_events] (
    [id] nvarchar(36) NOT NULL,
    [actor_id] nvarchar(36) NULL,
    [event_type] nvarchar(100) NOT NULL,
    [entity_type] nvarchar(50) NOT NULL,
    [entity_id] nvarchar(36) NOT NULL,
    [summary] nvarchar(500) NOT NULL,
    [reason] nvarchar(max) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [event_code] nvarchar(64) NULL,
    [actor_role] nvarchar(32) NULL,
    [actor_name] nvarchar(100) NULL,
    [event_category] nvarchar(50) NULL,
    [action] nvarchar(100) NULL,
    [entity_reference] nvarchar(100) NULL,
    [project_id] nvarchar(36) NULL,
    [vendor_id] nvarchar(36) NULL,
    [outcome] nvarchar(32) NULL DEFAULT ('SUCCESS'),
    [correlation_id] nvarchar(64) NULL,
    [source_module] nvarchar(50) NULL,
    [before_state] nvarchar(max) NULL,
    [after_state] nvarchar(max) NULL,
    [event_payload] nvarchar(max) NULL,
    [previous_hash] nvarchar(64) NULL,
    [event_hash] nvarchar(64) NULL,
    [chain_scope] nvarchar(100) NULL DEFAULT ('GLOBAL'),
    [sequence_number] bigint NULL,
    CONSTRAINT [PK_audit_events] PRIMARY KEY ([id]),
    CONSTRAINT [FK_audit_events_users_actor_id] FOREIGN KEY ([actor_id]) REFERENCES [users] ([id])
);

CREATE TABLE [projects] (
    [id] nvarchar(36) NOT NULL,
    [project_code] nvarchar(50) NOT NULL,
    [project_name] nvarchar(255) NOT NULL,
    [description] nvarchar(max) NULL,
    [project_type] nvarchar(50) NOT NULL,
    [client_name] nvarchar(255) NOT NULL,
    [region] nvarchar(100) NOT NULL,
    [state] nvarchar(100) NOT NULL,
    [district] nvarchar(100) NOT NULL,
    [primary_pincode] nvarchar(20) NOT NULL,
    [start_date] date NOT NULL,
    [target_end_date] date NOT NULL,
    [actual_end_date] date NULL,
    [budget] numeric(15,2) NOT NULL,
    [status] nvarchar(50) NOT NULL DEFAULT ('PLANNED'),
    [project_manager_id] nvarchar(36) NULL,
    [created_by] nvarchar(36) NOT NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_projects] PRIMARY KEY ([id]),
    CONSTRAINT [chk_project_budget] CHECK (budget > 0),
    CONSTRAINT [chk_project_dates] CHECK (target_end_date >= start_date),
    CONSTRAINT [FK_projects_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_projects_users_project_manager_id] FOREIGN KEY ([project_manager_id]) REFERENCES [users] ([id])
);

CREATE TABLE [refresh_tokens] (
    [id] nvarchar(36) NOT NULL,
    [user_id] nvarchar(36) NOT NULL,
    [token_hash] nvarchar(64) NOT NULL,
    [expires_at] datetimeoffset(6) NOT NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [revoked_at] datetimeoffset(6) NULL,
    [device_information] nvarchar(255) NULL,
    CONSTRAINT [PK_refresh_tokens] PRIMARY KEY ([id]),
    CONSTRAINT [FK_refresh_tokens_users_user_id] FOREIGN KEY ([user_id]) REFERENCES [users] ([id]) ON DELETE CASCADE
);

CREATE TABLE [vendor_scoring_configurations] (
    [id] nvarchar(36) NOT NULL,
    [configuration_name] nvarchar(100) NOT NULL,
    [version] int NOT NULL,
    [quality_weight] decimal(5,2) NOT NULL DEFAULT (30.00),
    [on_time_weight] decimal(5,2) NOT NULL DEFAULT (25.00),
    [evidence_weight] decimal(5,2) NOT NULL DEFAULT (15.00),
    [rework_weight] decimal(5,2) NOT NULL DEFAULT (20.00),
    [completion_weight] decimal(5,2) NOT NULL DEFAULT (10.00),
    [active] bit NOT NULL DEFAULT (1),
    [created_by] nvarchar(36) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_vendor_scoring_configurations] PRIMARY KEY ([id]),
    CONSTRAINT [FK_vendor_scoring_configurations_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id])
);

CREATE TABLE [vendors] (
    [id] nvarchar(36) NOT NULL,
    [vendor_code] nvarchar(50) NOT NULL,
    [company_name] nvarchar(255) NOT NULL,
    [contact_person] nvarchar(255) NOT NULL,
    [email] nvarchar(255) NOT NULL,
    [phone_number] nvarchar(50) NOT NULL,
    [alternate_phone] nvarchar(50) NULL,
    [address_line] nvarchar(255) NULL,
    [city] nvarchar(100) NULL,
    [district] nvarchar(100) NULL,
    [state] nvarchar(100) NULL,
    [pincode] nvarchar(20) NOT NULL,
    [gst_number] nvarchar(50) NULL,
    [registration_number] nvarchar(100) NULL,
    [status] nvarchar(50) NOT NULL DEFAULT ('PENDING_VERIFICATION'),
    [user_id] nvarchar(36) NULL,
    [created_by] nvarchar(36) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_vendors] PRIMARY KEY ([id]),
    CONSTRAINT [FK_vendors_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_vendors_users_user_id] FOREIGN KEY ([user_id]) REFERENCES [users] ([id])
);

CREATE TABLE [worker_notifications] (
    [id] nvarchar(36) NOT NULL,
    [recipient_user_id] nvarchar(36) NOT NULL,
    [notification_type] nvarchar(100) NOT NULL,
    [message] nvarchar(max) NOT NULL,
    [reference_type] nvarchar(50) NULL,
    [reference_id] nvarchar(36) NULL,
    [read_at] datetimeoffset(6) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_worker_notifications] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_notifications_users_recipient_user_id] FOREIGN KEY ([recipient_user_id]) REFERENCES [users] ([id]) ON DELETE CASCADE
);

CREATE TABLE [workers] (
    [id] nvarchar(36) NOT NULL,
    [worker_code] nvarchar(50) NOT NULL,
    [full_name] nvarchar(255) NOT NULL,
    [photo_reference] nvarchar(500) NULL,
    [mobile_number] nvarchar(50) NOT NULL,
    [email] nvarchar(255) NULL,
    [date_of_birth] date NULL,
    [current_status] nvarchar(50) NOT NULL DEFAULT ('REGISTERED'),
    [job_role] nvarchar(100) NOT NULL DEFAULT ('GENERAL_WORKER'),
    [skills_experience] nvarchar(max) NULL,
    [emergency_contact_name] nvarchar(255) NULL,
    [emergency_contact_phone] nvarchar(50) NULL,
    [created_by] nvarchar(36) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_workers] PRIMARY KEY ([id]),
    CONSTRAINT [FK_workers_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id])
);

CREATE TABLE [project_manager_assignments] (
    [id] nvarchar(36) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [manager_id] nvarchar(36) NOT NULL,
    [assigned_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [assigned_by] nvarchar(36) NOT NULL,
    [active] bit NOT NULL DEFAULT (1),
    CONSTRAINT [PK_project_manager_assignments] PRIMARY KEY ([id]),
    CONSTRAINT [FK_project_manager_assignments_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_project_manager_assignments_users_assigned_by] FOREIGN KEY ([assigned_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_project_manager_assignments_users_manager_id] FOREIGN KEY ([manager_id]) REFERENCES [users] ([id])
);

CREATE TABLE [work_type_dependencies] (
    [id] nvarchar(36) NOT NULL,
    [project_id] nvarchar(36) NULL,
    [predecessor_work_type] nvarchar(64) NOT NULL,
    [successor_work_type] nvarchar(64) NOT NULL,
    [required_predecessor_status] nvarchar(32) NOT NULL DEFAULT ('COMPLETED'),
    [requires_release_approval] bit NOT NULL DEFAULT (1),
    [is_active] bit NOT NULL DEFAULT (1),
    [priority] int NOT NULL DEFAULT (1),
    [description] nvarchar(max) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_work_type_dependencies] PRIMARY KEY ([id]),
    CONSTRAINT [FK_work_type_dependencies_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]) ON DELETE CASCADE
);

CREATE TABLE [work_zones] (
    [id] nvarchar(36) NOT NULL,
    [zone_code] nvarchar(50) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [zone_name] nvarchar(255) NOT NULL,
    [description] nvarchar(max) NULL,
    [pincode] nvarchar(20) NOT NULL,
    [locality] nvarchar(150) NOT NULL,
    [district] nvarchar(100) NOT NULL,
    [state] nvarchar(100) NOT NULL,
    [center_latitude] numeric(10,6) NULL,
    [center_longitude] numeric(10,6) NULL,
    [status] nvarchar(50) NOT NULL DEFAULT ('AVAILABLE'),
    [created_by] nvarchar(36) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [geofence_radius_meters] int NOT NULL DEFAULT (500),
    [boundary_polygon_json] nvarchar(max) NULL,
    [is_exclusive_lock_enabled] bit NOT NULL DEFAULT (0),
    CONSTRAINT [PK_work_zones] PRIMARY KEY ([id]),
    CONSTRAINT [FK_work_zones_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_work_zones_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id])
);

CREATE TABLE [project_contracts] (
    [id] nvarchar(36) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [contract_code] nvarchar(64) NOT NULL,
    [title] nvarchar(255) NOT NULL,
    [contractor_id] nvarchar(36) NULL,
    [contract_type] nvarchar(64) NOT NULL DEFAULT ('CIVIL_INFRASTRUCTURE'),
    [total_value] numeric(15,2) NOT NULL DEFAULT (0.00),
    [status] nvarchar(32) NOT NULL DEFAULT ('DRAFT'),
    [version_number] int NOT NULL DEFAULT (1),
    [uploaded_by] nvarchar(36) NULL,
    [start_date] date NULL,
    [end_date] date NULL,
    [description] nvarchar(max) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_project_contracts] PRIMARY KEY ([id]),
    CONSTRAINT [FK_project_contracts_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_project_contracts_users_uploaded_by] FOREIGN KEY ([uploaded_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_project_contracts_vendors_contractor_id] FOREIGN KEY ([contractor_id]) REFERENCES [vendors] ([id])
);

CREATE TABLE [project_vendors] (
    [id] nvarchar(36) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [vendor_id] nvarchar(36) NOT NULL,
    [association_status] nvarchar(50) NOT NULL DEFAULT ('ACTIVE'),
    [associated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [deactivated_at] datetimeoffset(6) NULL,
    [associated_by] nvarchar(36) NOT NULL,
    [notes] nvarchar(max) NULL,
    CONSTRAINT [PK_project_vendors] PRIMARY KEY ([id]),
    CONSTRAINT [FK_project_vendors_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_project_vendors_users_associated_by] FOREIGN KEY ([associated_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_project_vendors_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id]) ON DELETE CASCADE
);

CREATE TABLE [vendor_agreements] (
    [id] nvarchar(36) NOT NULL,
    [agreement_code] nvarchar(64) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [vendor_id] nvarchar(36) NOT NULL,
    [contract_reference] nvarchar(128) NOT NULL,
    [contract_value] numeric(15,2) NOT NULL,
    [currency] nvarchar(10) NOT NULL DEFAULT ('USD'),
    [payment_terms] nvarchar(max) NULL,
    [retention_percentage] numeric(5,2) NOT NULL DEFAULT (0.00),
    [tax_percentage] numeric(5,2) NOT NULL DEFAULT (0.00),
    [start_date] date NOT NULL,
    [end_date] date NOT NULL,
    [status] nvarchar(32) NOT NULL DEFAULT ('ACTIVE'),
    [current_version] int NOT NULL DEFAULT (1),
    [supporting_document_url] nvarchar(max) NULL,
    [created_by] nvarchar(36) NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_vendor_agreements] PRIMARY KEY ([id]),
    CONSTRAINT [FK_vendor_agreements_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_vendor_agreements_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_vendor_agreements_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id]) ON DELETE CASCADE
);

CREATE TABLE [vendor_performance_snapshots] (
    [id] nvarchar(36) NOT NULL,
    [vendor_id] nvarchar(36) NOT NULL,
    [project_id] nvarchar(36) NULL,
    [scoring_configuration_id] nvarchar(36) NULL,
    [period_start] date NULL,
    [period_end] date NULL,
    [completion_rate] decimal(6,2) NULL,
    [on_time_rate] decimal(6,2) NULL,
    [quality_pass_rate] decimal(6,2) NULL,
    [evidence_compliance_rate] decimal(6,2) NULL,
    [rework_rate] decimal(6,2) NULL,
    [inspection_turnaround_hours] decimal(8,2) NULL,
    [corrective_action_resolution_hours] decimal(8,2) NULL,
    [workload_count] int NULL DEFAULT (0),
    [overall_score] decimal(6,2) NULL,
    [data_sufficiency_status] nvarchar(32) NOT NULL DEFAULT ('SUFFICIENT_DATA'),
    [sample_counts] nvarchar(max) NULL,
    [calculated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_vendor_performance_snapshots] PRIMARY KEY ([id]),
    CONSTRAINT [FK_vendor_performance_snapshots_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_vendor_performance_snapshots_vendor_scoring_configurations_scoring_configuration_id] FOREIGN KEY ([scoring_configuration_id]) REFERENCES [vendor_scoring_configurations] ([id]),
    CONSTRAINT [FK_vendor_performance_snapshots_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id])
);

CREATE TABLE [vendor_service_categories] (
    [vendor_id] nvarchar(36) NOT NULL,
    [service_category] nvarchar(50) NOT NULL,
    CONSTRAINT [PK_vendor_service_categories] PRIMARY KEY ([vendor_id], [service_category]),
    CONSTRAINT [FK_vendor_service_categories_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id]) ON DELETE CASCADE
);

CREATE TABLE [worker_access_suspensions] (
    [id] nvarchar(36) NOT NULL,
    [worker_id] nvarchar(36) NOT NULL,
    [reason] nvarchar(max) NOT NULL,
    [imposed_by] nvarchar(36) NOT NULL,
    [start_time] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [review_date] date NULL,
    [end_time] datetimeoffset(6) NULL,
    [suspension_status] nvarchar(50) NOT NULL DEFAULT ('ACTIVE'),
    [resolution_notes] nvarchar(max) NULL,
    CONSTRAINT [PK_worker_access_suspensions] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_access_suspensions_users_imposed_by] FOREIGN KEY ([imposed_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_worker_access_suspensions_workers_worker_id] FOREIGN KEY ([worker_id]) REFERENCES [workers] ([id]) ON DELETE CASCADE
);

CREATE TABLE [worker_approvals] (
    [id] nvarchar(36) NOT NULL,
    [worker_id] nvarchar(36) NOT NULL,
    [reviewer_id] nvarchar(36) NOT NULL,
    [decision] nvarchar(50) NOT NULL,
    [reason] nvarchar(max) NOT NULL,
    [decided_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_worker_approvals] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_approvals_users_reviewer_id] FOREIGN KEY ([reviewer_id]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_worker_approvals_workers_worker_id] FOREIGN KEY ([worker_id]) REFERENCES [workers] ([id]) ON DELETE CASCADE
);

CREATE TABLE [worker_certifications] (
    [id] nvarchar(36) NOT NULL,
    [worker_id] nvarchar(36) NOT NULL,
    [certification_type] nvarchar(100) NOT NULL,
    [issuing_authority] nvarchar(255) NOT NULL,
    [certificate_number] nvarchar(100) NULL,
    [issue_date] date NOT NULL,
    [expiry_date] date NULL,
    [verification_status] nvarchar(50) NOT NULL DEFAULT ('PENDING'),
    [document_reference] nvarchar(500) NULL,
    [verified_by] nvarchar(36) NULL,
    [verified_at] datetimeoffset(6) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_worker_certifications] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_certifications_users_verified_by] FOREIGN KEY ([verified_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_worker_certifications_workers_worker_id] FOREIGN KEY ([worker_id]) REFERENCES [workers] ([id]) ON DELETE CASCADE
);

CREATE TABLE [worker_consents] (
    [id] nvarchar(36) NOT NULL,
    [worker_id] nvarchar(36) NOT NULL,
    [consent_type] nvarchar(100) NOT NULL,
    [purpose] nvarchar(max) NOT NULL,
    [consent_version] nvarchar(50) NOT NULL DEFAULT ('1.0'),
    [granted_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [withdrawn_at] datetimeoffset(6) NULL,
    [recorded_by] nvarchar(36) NULL,
    CONSTRAINT [PK_worker_consents] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_consents_users_recorded_by] FOREIGN KEY ([recorded_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_worker_consents_workers_worker_id] FOREIGN KEY ([worker_id]) REFERENCES [workers] ([id]) ON DELETE CASCADE
);

CREATE TABLE [worker_documents] (
    [id] nvarchar(36) NOT NULL,
    [worker_id] nvarchar(36) NOT NULL,
    [document_type] nvarchar(100) NOT NULL,
    [secure_storage_reference] nvarchar(500) NOT NULL,
    [original_filename] nvarchar(255) NOT NULL,
    [content_type] nvarchar(100) NOT NULL,
    [file_size] bigint NOT NULL,
    [document_status] nvarchar(50) NOT NULL DEFAULT ('PENDING'),
    [review_notes] nvarchar(max) NULL,
    [uploaded_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [uploaded_by] nvarchar(36) NULL,
    CONSTRAINT [PK_worker_documents] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_documents_users_uploaded_by] FOREIGN KEY ([uploaded_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_worker_documents_workers_worker_id] FOREIGN KEY ([worker_id]) REFERENCES [workers] ([id]) ON DELETE CASCADE
);

CREATE TABLE [worker_identity_verifications] (
    [id] nvarchar(36) NOT NULL,
    [worker_id] nvarchar(36) NOT NULL,
    [verification_method] nvarchar(100) NOT NULL,
    [verification_reference] nvarchar(255) NULL,
    [verification_status] nvarchar(50) NOT NULL DEFAULT ('PENDING'),
    [verified_by] nvarchar(36) NULL,
    [verified_at] datetimeoffset(6) NULL,
    [review_notes] nvarchar(max) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_worker_identity_verifications] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_identity_verifications_users_verified_by] FOREIGN KEY ([verified_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_worker_identity_verifications_workers_worker_id] FOREIGN KEY ([worker_id]) REFERENCES [workers] ([id]) ON DELETE CASCADE
);

CREATE TABLE [worker_qr_credentials] (
    [id] nvarchar(36) NOT NULL,
    [worker_id] nvarchar(36) NOT NULL,
    [token_hash] nvarchar(64) NOT NULL,
    [credential_payload] nvarchar(max) NOT NULL,
    [issued_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [expires_at] datetimeoffset(6) NOT NULL,
    [revoked_at] datetimeoffset(6) NULL,
    [credential_status] nvarchar(50) NOT NULL DEFAULT ('ACTIVE'),
    [issued_by] nvarchar(36) NULL,
    CONSTRAINT [PK_worker_qr_credentials] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_qr_credentials_users_issued_by] FOREIGN KEY ([issued_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_worker_qr_credentials_workers_worker_id] FOREIGN KEY ([worker_id]) REFERENCES [workers] ([id]) ON DELETE CASCADE
);

CREATE TABLE [worker_vendor_associations] (
    [id] nvarchar(36) NOT NULL,
    [worker_id] nvarchar(36) NOT NULL,
    [vendor_id] nvarchar(36) NOT NULL,
    [association_status] nvarchar(50) NOT NULL DEFAULT ('ACTIVE'),
    [start_date] date NOT NULL,
    [end_date] date NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_worker_vendor_associations] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_vendor_associations_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_worker_vendor_associations_workers_worker_id] FOREIGN KEY ([worker_id]) REFERENCES [workers] ([id]) ON DELETE CASCADE
);

CREATE TABLE [project_risk_assessments] (
    [id] nvarchar(36) NOT NULL,
    [assessment_code] nvarchar(64) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [work_zone_id] nvarchar(36) NULL,
    [overall_risk_level] nvarchar(32) NOT NULL DEFAULT ('LOW'),
    [schedule_risk_level] nvarchar(32) NOT NULL DEFAULT ('LOW'),
    [vendor_risk_level] nvarchar(32) NOT NULL DEFAULT ('LOW'),
    [quality_risk_level] nvarchar(32) NOT NULL DEFAULT ('LOW'),
    [resource_risk_level] nvarchar(32) NOT NULL DEFAULT ('LOW'),
    [dependency_risk_level] nvarchar(32) NOT NULL DEFAULT ('LOW'),
    [overall_score] numeric(5,2) NOT NULL DEFAULT (0.00),
    [calculation_method] nvarchar(64) NOT NULL DEFAULT ('DETERMINISTIC_RULES_V1'),
    [evaluated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_project_risk_assessments] PRIMARY KEY ([id]),
    CONSTRAINT [FK_project_risk_assessments_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_project_risk_assessments_work_zones_work_zone_id] FOREIGN KEY ([work_zone_id]) REFERENCES [work_zones] ([id])
);

CREATE TABLE [work_assignments] (
    [id] nvarchar(36) NOT NULL,
    [assignment_code] nvarchar(50) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [work_zone_id] nvarchar(36) NOT NULL,
    [vendor_id] nvarchar(36) NOT NULL,
    [work_type] nvarchar(64) NOT NULL,
    [title] nvarchar(255) NOT NULL,
    [description] nvarchar(max) NULL,
    [planned_start_date] date NOT NULL,
    [target_end_date] date NOT NULL,
    [actual_start_date] date NULL,
    [actual_end_date] date NULL,
    [priority] nvarchar(32) NOT NULL DEFAULT ('MEDIUM'),
    [status] nvarchar(32) NOT NULL DEFAULT ('ASSIGNED'),
    [instructions] nvarchar(max) NULL,
    [cancellation_reason] nvarchar(max) NULL,
    [rejection_reason] nvarchar(max) NULL,
    [created_by] nvarchar(36) NOT NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [release_status] nvarchar(32) NOT NULL DEFAULT ('PENDING_RELEASE'),
    [released_by] nvarchar(36) NULL,
    [released_at] datetimeoffset(6) NULL,
    [release_notes] nvarchar(max) NULL,
    CONSTRAINT [PK_work_assignments] PRIMARY KEY ([id]),
    CONSTRAINT [chk_assignment_dates] CHECK (target_end_date >= planned_start_date),
    CONSTRAINT [FK_work_assignments_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_work_assignments_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_work_assignments_users_released_by] FOREIGN KEY ([released_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_work_assignments_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_work_assignments_work_zones_work_zone_id] FOREIGN KEY ([work_zone_id]) REFERENCES [work_zones] ([id]) ON DELETE CASCADE
);

CREATE TABLE [worker_incidents] (
    [id] nvarchar(36) NOT NULL,
    [incident_reference] nvarchar(50) NOT NULL,
    [project_id] nvarchar(36) NULL,
    [work_zone_id] nvarchar(36) NULL,
    [worker_id] nvarchar(36) NULL,
    [incident_type] nvarchar(100) NOT NULL,
    [severity] nvarchar(50) NOT NULL,
    [description] nvarchar(max) NOT NULL,
    [immediate_action_taken] nvarchar(max) NULL,
    [incident_status] nvarchar(50) NOT NULL DEFAULT ('REPORTED'),
    [reported_by] nvarchar(36) NOT NULL,
    [assigned_investigator_id] nvarchar(36) NULL,
    [resolution] nvarchar(max) NULL,
    [reported_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [resolved_at] datetimeoffset(6) NULL,
    CONSTRAINT [PK_worker_incidents] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_incidents_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_worker_incidents_users_assigned_investigator_id] FOREIGN KEY ([assigned_investigator_id]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_worker_incidents_users_reported_by] FOREIGN KEY ([reported_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_worker_incidents_work_zones_work_zone_id] FOREIGN KEY ([work_zone_id]) REFERENCES [work_zones] ([id]),
    CONSTRAINT [FK_worker_incidents_workers_worker_id] FOREIGN KEY ([worker_id]) REFERENCES [workers] ([id])
);

CREATE TABLE [worker_project_assignments] (
    [id] nvarchar(36) NOT NULL,
    [worker_id] nvarchar(36) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [work_zone_id] nvarchar(36) NOT NULL,
    [vendor_id] nvarchar(36) NOT NULL,
    [start_date] date NOT NULL,
    [end_date] date NOT NULL,
    [assignment_status] nvarchar(50) NOT NULL DEFAULT ('ACTIVE'),
    [required_role] nvarchar(100) NULL,
    [assigned_by] nvarchar(36) NOT NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_worker_project_assignments] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_project_assignments_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_worker_project_assignments_users_assigned_by] FOREIGN KEY ([assigned_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_worker_project_assignments_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_worker_project_assignments_work_zones_work_zone_id] FOREIGN KEY ([work_zone_id]) REFERENCES [work_zones] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_worker_project_assignments_workers_worker_id] FOREIGN KEY ([worker_id]) REFERENCES [workers] ([id]) ON DELETE CASCADE
);

CREATE TABLE [worker_site_access] (
    [id] nvarchar(36) NOT NULL,
    [worker_id] nvarchar(36) NOT NULL,
    [project_id] nvarchar(36) NULL,
    [work_zone_id] nvarchar(36) NULL,
    [entry_time] datetimeoffset(6) NOT NULL,
    [exit_time] datetimeoffset(6) NULL,
    [access_status] nvarchar(50) NOT NULL,
    [recording_officer_id] nvarchar(36) NULL,
    [blocking_reason] nvarchar(255) NULL,
    [device_reference] nvarchar(100) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_worker_site_access] PRIMARY KEY ([id]),
    CONSTRAINT [FK_worker_site_access_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_worker_site_access_users_recording_officer_id] FOREIGN KEY ([recording_officer_id]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_worker_site_access_work_zones_work_zone_id] FOREIGN KEY ([work_zone_id]) REFERENCES [work_zones] ([id]),
    CONSTRAINT [FK_worker_site_access_workers_worker_id] FOREIGN KEY ([worker_id]) REFERENCES [workers] ([id]) ON DELETE CASCADE
);

CREATE TABLE [contract_documents] (
    [id] nvarchar(36) NOT NULL,
    [contract_id] nvarchar(36) NOT NULL,
    [file_name] nvarchar(255) NOT NULL,
    [file_type] nvarchar(64) NOT NULL,
    [file_size_bytes] bigint NOT NULL,
    [storage_path] nvarchar(512) NOT NULL,
    [sha256_hash] nvarchar(64) NOT NULL,
    [extraction_status] nvarchar(32) NOT NULL DEFAULT ('UPLOADED'),
    [extracted_text_preview] nvarchar(max) NULL,
    [extracted_requirements_count] int NULL DEFAULT (0),
    [version] int NULL DEFAULT (1),
    [uploaded_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [uploaded_by] nvarchar(36) NULL,
    CONSTRAINT [PK_contract_documents] PRIMARY KEY ([id]),
    CONSTRAINT [FK_contract_documents_project_contracts_contract_id] FOREIGN KEY ([contract_id]) REFERENCES [project_contracts] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_contract_documents_users_uploaded_by] FOREIGN KEY ([uploaded_by]) REFERENCES [users] ([id])
);

CREATE TABLE [contract_requirements] (
    [id] nvarchar(36) NOT NULL,
    [requirement_code] nvarchar(64) NOT NULL,
    [contract_id] nvarchar(36) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [work_package] nvarchar(128) NOT NULL,
    [work_zone_id] nvarchar(36) NULL,
    [title] nvarchar(255) NOT NULL,
    [description] nvarchar(max) NOT NULL,
    [category] nvarchar(64) NOT NULL DEFAULT ('SPECIFICATION'),
    [acceptance_criteria] nvarchar(max) NOT NULL,
    [measurement_unit] nvarchar(32) NULL,
    [required_value] nvarchar(64) NULL,
    [permitted_tolerance] nvarchar(64) NULL,
    [mandatory] bit NOT NULL DEFAULT (1),
    [requires_human_inspection] bit NOT NULL DEFAULT (1),
    [requires_physical_measurement] bit NOT NULL DEFAULT (0),
    [verification_method] nvarchar(64) NOT NULL DEFAULT ('PHOTO_EVIDENCE'),
    [approval_status] nvarchar(32) NOT NULL DEFAULT ('DRAFT'),
    [approved_by] nvarchar(36) NULL,
    [approved_at] datetimeoffset(6) NULL,
    [approval_notes] nvarchar(max) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_contract_requirements] PRIMARY KEY ([id]),
    CONSTRAINT [FK_contract_requirements_project_contracts_contract_id] FOREIGN KEY ([contract_id]) REFERENCES [project_contracts] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_contract_requirements_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_contract_requirements_users_approved_by] FOREIGN KEY ([approved_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_contract_requirements_work_zones_work_zone_id] FOREIGN KEY ([work_zone_id]) REFERENCES [work_zones] ([id])
);

CREATE TABLE [project_milestones] (
    [id] nvarchar(36) NOT NULL,
    [milestone_code] nvarchar(64) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [agreement_id] nvarchar(36) NOT NULL,
    [vendor_id] nvarchar(36) NOT NULL,
    [name] nvarchar(128) NOT NULL,
    [description] nvarchar(max) NULL,
    [sequence_number] int NOT NULL DEFAULT (1),
    [milestone_type] nvarchar(64) NULL,
    [milestone_value] numeric(15,2) NOT NULL,
    [currency] nvarchar(10) NOT NULL DEFAULT ('USD'),
    [percentage_of_contract] numeric(5,2) NULL,
    [planned_start_date] date NULL,
    [planned_end_date] date NULL,
    [actual_completion_date] date NULL,
    [status] nvarchar(64) NOT NULL DEFAULT ('DRAFT'),
    [payment_policy] nvarchar(64) NOT NULL DEFAULT ('SINGLE_PAYMENT'),
    [created_by] nvarchar(36) NULL,
    [approved_by] nvarchar(36) NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_project_milestones] PRIMARY KEY ([id]),
    CONSTRAINT [FK_project_milestones_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_project_milestones_users_approved_by] FOREIGN KEY ([approved_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_project_milestones_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_project_milestones_vendor_agreements_agreement_id] FOREIGN KEY ([agreement_id]) REFERENCES [vendor_agreements] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_project_milestones_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id])
);

CREATE TABLE [vendor_agreement_versions] (
    [id] nvarchar(36) NOT NULL,
    [agreement_id] nvarchar(36) NOT NULL,
    [version_number] int NOT NULL,
    [contract_value] numeric(15,2) NOT NULL,
    [currency] nvarchar(10) NOT NULL,
    [payment_terms] nvarchar(max) NULL,
    [retention_percentage] numeric(5,2) NOT NULL DEFAULT (0.00),
    [tax_percentage] numeric(5,2) NOT NULL DEFAULT (0.00),
    [commercial_terms_snapshot] nvarchar(max) NULL,
    [change_reason] nvarchar(max) NULL,
    [changed_by] nvarchar(36) NULL,
    [approved_by] nvarchar(36) NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_vendor_agreement_versions] PRIMARY KEY ([id]),
    CONSTRAINT [FK_vendor_agreement_versions_users_approved_by] FOREIGN KEY ([approved_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_vendor_agreement_versions_users_changed_by] FOREIGN KEY ([changed_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_vendor_agreement_versions_vendor_agreements_agreement_id] FOREIGN KEY ([agreement_id]) REFERENCES [vendor_agreements] ([id]) ON DELETE CASCADE
);

CREATE TABLE [project_risk_alerts] (
    [id] nvarchar(36) NOT NULL,
    [assessment_id] nvarchar(36) NULL,
    [project_id] nvarchar(36) NOT NULL,
    [work_zone_id] nvarchar(36) NULL,
    [vendor_id] nvarchar(36) NULL,
    [work_assignment_id] nvarchar(36) NULL,
    [risk_category] nvarchar(64) NOT NULL,
    [risk_level] nvarchar(32) NOT NULL DEFAULT ('MEDIUM'),
    [title] nvarchar(255) NOT NULL,
    [problem_statement] nvarchar(max) NOT NULL,
    [supporting_evidence_data] nvarchar(max) NOT NULL,
    [root_cause_reason] nvarchar(max) NOT NULL,
    [operational_impact] nvarchar(max) NOT NULL,
    [recommended_action] nvarchar(max) NOT NULL,
    [missing_data_notes] nvarchar(max) NULL,
    [alert_status] nvarchar(32) NOT NULL DEFAULT ('ACTIVE'),
    [resolved_by] nvarchar(36) NULL,
    [resolution_notes] nvarchar(max) NULL,
    [resolved_at] datetimeoffset(6) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_project_risk_alerts] PRIMARY KEY ([id]),
    CONSTRAINT [FK_project_risk_alerts_project_risk_assessments_assessment_id] FOREIGN KEY ([assessment_id]) REFERENCES [project_risk_assessments] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_project_risk_alerts_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_project_risk_alerts_users_resolved_by] FOREIGN KEY ([resolved_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_project_risk_alerts_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id]),
    CONSTRAINT [FK_project_risk_alerts_work_assignments_work_assignment_id] FOREIGN KEY ([work_assignment_id]) REFERENCES [work_assignments] ([id]),
    CONSTRAINT [FK_project_risk_alerts_work_zones_work_zone_id] FOREIGN KEY ([work_zone_id]) REFERENCES [work_zones] ([id])
);

CREATE TABLE [quality_assessments] (
    [id] nvarchar(36) NOT NULL,
    [assessment_code] nvarchar(64) NOT NULL,
    [assignment_id] nvarchar(36) NOT NULL,
    [template_id] nvarchar(36) NOT NULL,
    [template_version] nvarchar(32) NOT NULL,
    [status] nvarchar(64) NOT NULL,
    [evidence_completeness_score] float NOT NULL DEFAULT (0.0),
    [total_criteria_evaluated] int NOT NULL DEFAULT (0),
    [passed_criteria_count] int NOT NULL DEFAULT (0),
    [flagged_criteria_count] int NOT NULL DEFAULT (0),
    [failed_criteria_count] int NOT NULL DEFAULT (0),
    [findings_count] int NOT NULL DEFAULT (0),
    [predecessor_assessment_id] nvarchar(36) NULL,
    [revision_number] int NOT NULL DEFAULT (1),
    [evaluation_summary] nvarchar(max) NULL,
    [created_by] nvarchar(36) NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_quality_assessments] PRIMARY KEY ([id]),
    CONSTRAINT [FK_quality_assessments_quality_assessments_predecessor_assessment_id] FOREIGN KEY ([predecessor_assessment_id]) REFERENCES [quality_assessments] ([id]),
    CONSTRAINT [FK_quality_assessments_quality_inspection_templates_template_id] FOREIGN KEY ([template_id]) REFERENCES [quality_inspection_templates] ([id]),
    CONSTRAINT [FK_quality_assessments_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_quality_assessments_work_assignments_assignment_id] FOREIGN KEY ([assignment_id]) REFERENCES [work_assignments] ([id]) ON DELETE CASCADE
);

CREATE TABLE [work_evidence] (
    [id] nvarchar(36) NOT NULL,
    [evidence_code] nvarchar(50) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [work_zone_id] nvarchar(36) NOT NULL,
    [assignment_id] nvarchar(36) NOT NULL,
    [vendor_id] nvarchar(36) NOT NULL,
    [uploaded_by] nvarchar(36) NOT NULL,
    [evidence_category] nvarchar(64) NOT NULL,
    [original_file_name] nvarchar(255) NOT NULL,
    [storage_key] nvarchar(500) NOT NULL,
    [preview_storage_key] nvarchar(500) NULL,
    [storage_provider] nvarchar(32) NOT NULL DEFAULT ('LOCAL'),
    [mime_type] nvarchar(100) NOT NULL,
    [file_size] bigint NOT NULL,
    [checksum_sha256] nvarchar(64) NOT NULL,
    [image_width] int NULL,
    [image_height] int NULL,
    [capture_timestamp] datetimeoffset(6) NULL,
    [uploaded_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [description] nvarchar(max) NULL,
    [latitude] numeric(10,6) NULL,
    [longitude] numeric(10,6) NULL,
    [metadata_json] nvarchar(max) NULL,
    [processing_status] nvarchar(32) NOT NULL DEFAULT ('UPLOADED'),
    [review_status] nvarchar(32) NOT NULL DEFAULT ('NOT_REVIEWED'),
    [review_notes] nvarchar(max) NULL,
    [reviewed_by] nvarchar(36) NULL,
    [reviewed_at] datetimeoffset(6) NULL,
    [is_deleted] bit NOT NULL DEFAULT (0),
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [gps_accuracy_meters] numeric(8,2) NULL,
    [server_receipt_timestamp] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [geofence_status] nvarchar(32) NOT NULL DEFAULT ('UNVERIFIED_NO_GPS'),
    [distance_from_zone_center_meters] numeric(10,2) NULL,
    [perceptual_hash] nvarchar(64) NULL,
    [duplicate_status] nvarchar(32) NOT NULL DEFAULT ('UNIQUE'),
    [duplicate_of_evidence_id] nvarchar(36) NULL,
    [device_orientation_json] nvarchar(max) NULL,
    [device_integrity_status] nvarchar(32) NOT NULL DEFAULT ('WEB_UNATTESTED'),
    CONSTRAINT [PK_work_evidence] PRIMARY KEY ([id]),
    CONSTRAINT [FK_work_evidence_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_work_evidence_users_reviewed_by] FOREIGN KEY ([reviewed_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_work_evidence_users_uploaded_by] FOREIGN KEY ([uploaded_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_work_evidence_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id]),
    CONSTRAINT [FK_work_evidence_work_assignments_assignment_id] FOREIGN KEY ([assignment_id]) REFERENCES [work_assignments] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_work_evidence_work_evidence_duplicate_of_evidence_id] FOREIGN KEY ([duplicate_of_evidence_id]) REFERENCES [work_evidence] ([id]),
    CONSTRAINT [FK_work_evidence_work_zones_work_zone_id] FOREIGN KEY ([work_zone_id]) REFERENCES [work_zones] ([id])
);

CREATE TABLE [milestone_verifications] (
    [id] nvarchar(36) NOT NULL,
    [milestone_id] nvarchar(36) NOT NULL,
    [verification_status] nvarchar(64) NOT NULL,
    [eligibility_result] bit NOT NULL,
    [reason] nvarchar(max) NULL,
    [blocking_conditions] nvarchar(max) NULL,
    [verified_by] nvarchar(36) NULL,
    [verified_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_milestone_verifications] PRIMARY KEY ([id]),
    CONSTRAINT [FK_milestone_verifications_project_milestones_milestone_id] FOREIGN KEY ([milestone_id]) REFERENCES [project_milestones] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_milestone_verifications_users_verified_by] FOREIGN KEY ([verified_by]) REFERENCES [users] ([id])
);

CREATE TABLE [milestone_work_assignments] (
    [id] nvarchar(36) NOT NULL,
    [milestone_id] nvarchar(36) NOT NULL,
    [assignment_id] nvarchar(36) NOT NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_milestone_work_assignments] PRIMARY KEY ([id]),
    CONSTRAINT [FK_milestone_work_assignments_project_milestones_milestone_id] FOREIGN KEY ([milestone_id]) REFERENCES [project_milestones] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_milestone_work_assignments_work_assignments_assignment_id] FOREIGN KEY ([assignment_id]) REFERENCES [work_assignments] ([id])
);

CREATE TABLE [vendor_payment_requests] (
    [id] nvarchar(36) NOT NULL,
    [payment_request_code] nvarchar(64) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [agreement_id] nvarchar(36) NOT NULL,
    [milestone_id] nvarchar(36) NOT NULL,
    [vendor_id] nvarchar(36) NOT NULL,
    [invoice_number] nvarchar(128) NOT NULL,
    [invoice_date] date NOT NULL,
    [requested_amount] numeric(15,2) NOT NULL,
    [currency] nvarchar(10) NOT NULL DEFAULT ('USD'),
    [description] nvarchar(max) NULL,
    [supporting_document_url] nvarchar(max) NULL,
    [status] nvarchar(64) NOT NULL DEFAULT ('SUBMITTED'),
    [submitted_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [finance_reviewer_id] nvarchar(36) NULL,
    [decision_reason] nvarchar(max) NULL,
    [created_by] nvarchar(36) NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_vendor_payment_requests] PRIMARY KEY ([id]),
    CONSTRAINT [FK_vendor_payment_requests_project_milestones_milestone_id] FOREIGN KEY ([milestone_id]) REFERENCES [project_milestones] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_vendor_payment_requests_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_vendor_payment_requests_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_vendor_payment_requests_users_finance_reviewer_id] FOREIGN KEY ([finance_reviewer_id]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_vendor_payment_requests_vendor_agreements_agreement_id] FOREIGN KEY ([agreement_id]) REFERENCES [vendor_agreements] ([id]),
    CONSTRAINT [FK_vendor_payment_requests_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id])
);

CREATE TABLE [human_inspection_reviews] (
    [id] nvarchar(36) NOT NULL,
    [review_code] nvarchar(64) NOT NULL,
    [assessment_id] nvarchar(36) NOT NULL,
    [assignment_id] nvarchar(36) NOT NULL,
    [reviewer_id] nvarchar(36) NULL,
    [review_status] nvarchar(64) NOT NULL DEFAULT ('PENDING'),
    [priority] nvarchar(32) NOT NULL DEFAULT ('MEDIUM'),
    [assigned_at] datetimeoffset(6) NULL,
    [started_at] datetimeoffset(6) NULL,
    [completed_at] datetimeoffset(6) NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_human_inspection_reviews] PRIMARY KEY ([id]),
    CONSTRAINT [FK_human_inspection_reviews_quality_assessments_assessment_id] FOREIGN KEY ([assessment_id]) REFERENCES [quality_assessments] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_human_inspection_reviews_users_reviewer_id] FOREIGN KEY ([reviewer_id]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_human_inspection_reviews_work_assignments_assignment_id] FOREIGN KEY ([assignment_id]) REFERENCES [work_assignments] ([id])
);

CREATE TABLE [ai_inferences] (
    [id] nvarchar(36) NOT NULL,
    [inference_code] nvarchar(64) NOT NULL,
    [evidence_id] nvarchar(36) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [assignment_id] nvarchar(36) NOT NULL,
    [model_id] nvarchar(64) NOT NULL,
    [model_version] nvarchar(32) NOT NULL,
    [inference_type] nvarchar(64) NOT NULL,
    [processing_status] nvarchar(32) NOT NULL,
    [started_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [completed_at] datetimeoffset(6) NULL,
    [processing_duration_ms] bigint NULL,
    [error_code] nvarchar(64) NULL,
    [error_message] nvarchar(max) NULL,
    [created_by] nvarchar(36) NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_ai_inferences] PRIMARY KEY ([id]),
    CONSTRAINT [FK_ai_inferences_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_ai_inferences_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_ai_inferences_work_assignments_assignment_id] FOREIGN KEY ([assignment_id]) REFERENCES [work_assignments] ([id]),
    CONSTRAINT [FK_ai_inferences_work_evidence_evidence_id] FOREIGN KEY ([evidence_id]) REFERENCES [work_evidence] ([id])
);

CREATE TABLE [contract_requirement_evidence] (
    [id] nvarchar(36) NOT NULL,
    [requirement_id] nvarchar(36) NOT NULL,
    [evidence_id] nvarchar(36) NULL,
    [assignment_id] nvarchar(36) NULL,
    [status] nvarchar(32) NOT NULL DEFAULT ('EVIDENCE_PENDING'),
    [measured_value] nvarchar(64) NULL,
    [measurement_unit] nvarchar(32) NULL,
    [physical_measurement_tool] nvarchar(128) NULL,
    [measurement_notes] nvarchar(max) NULL,
    [measured_by] nvarchar(36) NULL,
    [measured_at] datetimeoffset(6) NULL,
    [waiver_reason] nvarchar(max) NULL,
    [waived_by] nvarchar(36) NULL,
    [verified_at] datetimeoffset(6) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_contract_requirement_evidence] PRIMARY KEY ([id]),
    CONSTRAINT [FK_contract_requirement_evidence_contract_requirements_requirement_id] FOREIGN KEY ([requirement_id]) REFERENCES [contract_requirements] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_contract_requirement_evidence_users_measured_by] FOREIGN KEY ([measured_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_contract_requirement_evidence_users_waived_by] FOREIGN KEY ([waived_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_contract_requirement_evidence_work_assignments_assignment_id] FOREIGN KEY ([assignment_id]) REFERENCES [work_assignments] ([id]),
    CONSTRAINT [FK_contract_requirement_evidence_work_evidence_evidence_id] FOREIGN KEY ([evidence_id]) REFERENCES [work_evidence] ([id])
);

CREATE TABLE [infrastructure_defects] (
    [id] nvarchar(36) NOT NULL,
    [defect_code] nvarchar(64) NOT NULL,
    [evidence_id] nvarchar(36) NULL,
    [assignment_id] nvarchar(36) NULL,
    [project_id] nvarchar(36) NOT NULL,
    [work_zone_id] nvarchar(36) NULL,
    [vendor_id] nvarchar(36) NULL,
    [category] nvarchar(64) NOT NULL,
    [severity] nvarchar(32) NOT NULL DEFAULT ('MEDIUM'),
    [status] nvarchar(32) NOT NULL DEFAULT ('DETECTED'),
    [confidence] numeric(5,4) NULL,
    [bounding_box_json] nvarchar(max) NULL,
    [model_id] nvarchar(64) NULL,
    [model_version] nvarchar(32) NULL,
    [description] nvarchar(max) NOT NULL,
    [is_recurring] bit NOT NULL DEFAULT (0),
    [recurring_cluster_id] nvarchar(36) NULL,
    [recurrence_count] int NULL DEFAULT (0),
    [initial_detected_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [resolved_at] datetimeoffset(6) NULL,
    [reviewed_by] nvarchar(36) NULL,
    [review_notes] nvarchar(max) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_infrastructure_defects] PRIMARY KEY ([id]),
    CONSTRAINT [FK_infrastructure_defects_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_infrastructure_defects_users_reviewed_by] FOREIGN KEY ([reviewed_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_infrastructure_defects_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id]),
    CONSTRAINT [FK_infrastructure_defects_work_assignments_assignment_id] FOREIGN KEY ([assignment_id]) REFERENCES [work_assignments] ([id]),
    CONSTRAINT [FK_infrastructure_defects_work_evidence_evidence_id] FOREIGN KEY ([evidence_id]) REFERENCES [work_evidence] ([id]),
    CONSTRAINT [FK_infrastructure_defects_work_zones_work_zone_id] FOREIGN KEY ([work_zone_id]) REFERENCES [work_zones] ([id])
);

CREATE TABLE [quality_assessment_findings] (
    [id] nvarchar(36) NOT NULL,
    [assessment_id] nvarchar(36) NOT NULL,
    [criterion_id] nvarchar(36) NULL,
    [criterion_code] nvarchar(50) NOT NULL,
    [criterion_name] nvarchar(200) NOT NULL,
    [severity] nvarchar(32) NOT NULL,
    [outcome] nvarchar(64) NOT NULL,
    [title] nvarchar(255) NOT NULL,
    [description] nvarchar(max) NULL,
    [evidence_id] nvarchar(36) NULL,
    [detection_id] nvarchar(36) NULL,
    [technical_notes] nvarchar(max) NULL,
    [suggested_action] nvarchar(max) NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_quality_assessment_findings] PRIMARY KEY ([id]),
    CONSTRAINT [FK_quality_assessment_findings_quality_assessments_assessment_id] FOREIGN KEY ([assessment_id]) REFERENCES [quality_assessments] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_quality_assessment_findings_quality_inspection_criteria_criterion_id] FOREIGN KEY ([criterion_id]) REFERENCES [quality_inspection_criteria] ([id]),
    CONSTRAINT [FK_quality_assessment_findings_work_evidence_evidence_id] FOREIGN KEY ([evidence_id]) REFERENCES [work_evidence] ([id])
);

CREATE TABLE [financial_approval_decisions] (
    [id] nvarchar(36) NOT NULL,
    [payment_request_id] nvarchar(36) NOT NULL,
    [reviewer_id] nvarchar(36) NOT NULL,
    [reviewer_role] nvarchar(64) NOT NULL,
    [decision_type] nvarchar(64) NOT NULL,
    [reason] nvarchar(max) NOT NULL,
    [comments] nvarchar(max) NULL,
    [approved_amount] numeric(15,2) NULL,
    [previous_decision_id] nvarchar(36) NULL,
    [decided_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_financial_approval_decisions] PRIMARY KEY ([id]),
    CONSTRAINT [FK_financial_approval_decisions_financial_approval_decisions_previous_decision_id] FOREIGN KEY ([previous_decision_id]) REFERENCES [financial_approval_decisions] ([id]),
    CONSTRAINT [FK_financial_approval_decisions_users_reviewer_id] FOREIGN KEY ([reviewer_id]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_financial_approval_decisions_vendor_payment_requests_payment_request_id] FOREIGN KEY ([payment_request_id]) REFERENCES [vendor_payment_requests] ([id]) ON DELETE CASCADE
);

CREATE TABLE [invoice_verifications] (
    [id] nvarchar(36) NOT NULL,
    [payment_request_id] nvarchar(36) NOT NULL,
    [verified_by] nvarchar(36) NOT NULL,
    [verification_status] nvarchar(64) NOT NULL,
    [verification_reason] nvarchar(max) NULL,
    [verified_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_invoice_verifications] PRIMARY KEY ([id]),
    CONSTRAINT [FK_invoice_verifications_users_verified_by] FOREIGN KEY ([verified_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_invoice_verifications_vendor_payment_requests_payment_request_id] FOREIGN KEY ([payment_request_id]) REFERENCES [vendor_payment_requests] ([id]) ON DELETE CASCADE
);

CREATE TABLE [payment_authorizations] (
    [id] nvarchar(36) NOT NULL,
    [payment_code] nvarchar(64) NOT NULL,
    [payment_request_id] nvarchar(36) NOT NULL,
    [project_id] nvarchar(36) NOT NULL,
    [milestone_id] nvarchar(36) NOT NULL,
    [vendor_id] nvarchar(36) NOT NULL,
    [authorized_amount] numeric(15,2) NOT NULL,
    [currency] nvarchar(10) NOT NULL DEFAULT ('USD'),
    [authorization_reference] nvarchar(128) NOT NULL,
    [status] nvarchar(64) NOT NULL DEFAULT ('AUTHORIZED'),
    [simulation_disclaimer] nvarchar(255) NOT NULL DEFAULT ('SIMULATED PAYMENT — NO REAL FUNDS TRANSFERRED'),
    [authorized_by] nvarchar(36) NOT NULL,
    [authorized_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [settled_at] datetimeoffset(6) NULL,
    [failure_reason] nvarchar(max) NULL,
    [idempotency_key] nvarchar(128) NOT NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_payment_authorizations] PRIMARY KEY ([id]),
    CONSTRAINT [FK_payment_authorizations_project_milestones_milestone_id] FOREIGN KEY ([milestone_id]) REFERENCES [project_milestones] ([id]),
    CONSTRAINT [FK_payment_authorizations_projects_project_id] FOREIGN KEY ([project_id]) REFERENCES [projects] ([id]),
    CONSTRAINT [FK_payment_authorizations_users_authorized_by] FOREIGN KEY ([authorized_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_payment_authorizations_vendor_payment_requests_payment_request_id] FOREIGN KEY ([payment_request_id]) REFERENCES [vendor_payment_requests] ([id]),
    CONSTRAINT [FK_payment_authorizations_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id])
);

CREATE TABLE [payment_request_documents] (
    [id] nvarchar(36) NOT NULL,
    [payment_request_id] nvarchar(36) NOT NULL,
    [document_name] nvarchar(255) NOT NULL,
    [evidence_or_document_reference] nvarchar(max) NOT NULL,
    [document_type] nvarchar(64) NOT NULL,
    [uploaded_by] nvarchar(36) NULL,
    [uploaded_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_payment_request_documents] PRIMARY KEY ([id]),
    CONSTRAINT [FK_payment_request_documents_users_uploaded_by] FOREIGN KEY ([uploaded_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_payment_request_documents_vendor_payment_requests_payment_request_id] FOREIGN KEY ([payment_request_id]) REFERENCES [vendor_payment_requests] ([id]) ON DELETE CASCADE
);

CREATE TABLE [human_inspection_decisions] (
    [id] nvarchar(36) NOT NULL,
    [review_id] nvarchar(36) NOT NULL,
    [assessment_id] nvarchar(36) NOT NULL,
    [assignment_id] nvarchar(36) NOT NULL,
    [decision_type] nvarchar(64) NOT NULL,
    [reviewer_id] nvarchar(36) NOT NULL,
    [reviewer_role] nvarchar(64) NOT NULL,
    [reason] nvarchar(max) NOT NULL,
    [comments] nvarchar(max) NULL,
    [previous_decision_id] nvarchar(36) NULL,
    [decided_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_human_inspection_decisions] PRIMARY KEY ([id]),
    CONSTRAINT [FK_human_inspection_decisions_human_inspection_decisions_previous_decision_id] FOREIGN KEY ([previous_decision_id]) REFERENCES [human_inspection_decisions] ([id]),
    CONSTRAINT [FK_human_inspection_decisions_human_inspection_reviews_review_id] FOREIGN KEY ([review_id]) REFERENCES [human_inspection_reviews] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_human_inspection_decisions_quality_assessments_assessment_id] FOREIGN KEY ([assessment_id]) REFERENCES [quality_assessments] ([id]),
    CONSTRAINT [FK_human_inspection_decisions_users_reviewer_id] FOREIGN KEY ([reviewer_id]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_human_inspection_decisions_work_assignments_assignment_id] FOREIGN KEY ([assignment_id]) REFERENCES [work_assignments] ([id])
);

CREATE TABLE [inspection_escalations] (
    [id] nvarchar(36) NOT NULL,
    [assessment_id] nvarchar(36) NOT NULL,
    [review_id] nvarchar(36) NOT NULL,
    [escalation_reason] nvarchar(max) NOT NULL,
    [severity] nvarchar(32) NOT NULL DEFAULT ('HIGH'),
    [escalated_by] nvarchar(36) NOT NULL,
    [assigned_role] nvarchar(64) NULL,
    [assigned_reviewer_id] nvarchar(36) NULL,
    [status] nvarchar(32) NOT NULL DEFAULT ('OPEN'),
    [resolution_notes] nvarchar(max) NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [resolved_at] datetimeoffset(6) NULL,
    CONSTRAINT [PK_inspection_escalations] PRIMARY KEY ([id]),
    CONSTRAINT [FK_inspection_escalations_human_inspection_reviews_review_id] FOREIGN KEY ([review_id]) REFERENCES [human_inspection_reviews] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_inspection_escalations_quality_assessments_assessment_id] FOREIGN KEY ([assessment_id]) REFERENCES [quality_assessments] ([id]),
    CONSTRAINT [FK_inspection_escalations_users_assigned_reviewer_id] FOREIGN KEY ([assigned_reviewer_id]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_inspection_escalations_users_escalated_by] FOREIGN KEY ([escalated_by]) REFERENCES [users] ([id])
);

CREATE TABLE [ai_detections] (
    [id] nvarchar(36) NOT NULL,
    [inference_id] nvarchar(36) NOT NULL,
    [class_id] nvarchar(64) NOT NULL,
    [class_label] nvarchar(128) NOT NULL,
    [confidence] float NOT NULL,
    [bounding_box_json] nvarchar(max) NOT NULL,
    [segmentation_reference] nvarchar(256) NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_ai_detections] PRIMARY KEY ([id]),
    CONSTRAINT [FK_ai_detections_ai_inferences_inference_id] FOREIGN KEY ([inference_id]) REFERENCES [ai_inferences] ([id]) ON DELETE CASCADE
);

CREATE TABLE [ai_image_quality] (
    [id] nvarchar(36) NOT NULL,
    [inference_id] nvarchar(36) NOT NULL,
    [resolution_width] int NOT NULL,
    [resolution_height] int NOT NULL,
    [blur_score] float NOT NULL,
    [brightness_score] float NOT NULL,
    [contrast_score] float NOT NULL,
    [quality_status] nvarchar(64) NOT NULL,
    [warnings_json] nvarchar(max) NULL,
    CONSTRAINT [PK_ai_image_quality] PRIMARY KEY ([id]),
    CONSTRAINT [FK_ai_image_quality_ai_inferences_inference_id] FOREIGN KEY ([inference_id]) REFERENCES [ai_inferences] ([id]) ON DELETE CASCADE
);

CREATE TABLE [defect_history_events] (
    [id] nvarchar(36) NOT NULL,
    [defect_id] nvarchar(36) NOT NULL,
    [previous_status] nvarchar(32) NULL,
    [new_status] nvarchar(32) NOT NULL,
    [action_taken] nvarchar(128) NOT NULL,
    [notes] nvarchar(max) NULL,
    [actor_id] nvarchar(36) NULL,
    [actor_role] nvarchar(32) NULL,
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_defect_history_events] PRIMARY KEY ([id]),
    CONSTRAINT [FK_defect_history_events_infrastructure_defects_defect_id] FOREIGN KEY ([defect_id]) REFERENCES [infrastructure_defects] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_defect_history_events_users_actor_id] FOREIGN KEY ([actor_id]) REFERENCES [users] ([id])
);

CREATE TABLE [defect_similarity_candidates] (
    [id] nvarchar(36) NOT NULL,
    [defect_id] nvarchar(36) NOT NULL,
    [candidate_defect_id] nvarchar(36) NOT NULL,
    [similarity_score] numeric(5,4) NOT NULL,
    [spatial_distance_meters] numeric(10,2) NULL,
    [temporal_distance_days] int NULL,
    [comparison_basis] nvarchar(128) NOT NULL,
    [human_confirmed] bit NULL DEFAULT (NULL),
    [created_at] datetimeoffset(6) NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_defect_similarity_candidates] PRIMARY KEY ([id]),
    CONSTRAINT [FK_defect_similarity_candidates_infrastructure_defects_candidate_defect_id] FOREIGN KEY ([candidate_defect_id]) REFERENCES [infrastructure_defects] ([id]),
    CONSTRAINT [FK_defect_similarity_candidates_infrastructure_defects_defect_id] FOREIGN KEY ([defect_id]) REFERENCES [infrastructure_defects] ([id]) ON DELETE CASCADE
);

CREATE TABLE [corrective_actions] (
    [id] nvarchar(36) NOT NULL,
    [action_code] nvarchar(64) NOT NULL,
    [assessment_id] nvarchar(36) NOT NULL,
    [assignment_id] nvarchar(36) NOT NULL,
    [finding_id] nvarchar(36) NULL,
    [vendor_id] nvarchar(36) NOT NULL,
    [assigned_inspector_id] nvarchar(36) NULL,
    [action_type] nvarchar(64) NOT NULL,
    [description] nvarchar(max) NOT NULL,
    [priority] nvarchar(32) NOT NULL DEFAULT ('MEDIUM'),
    [severity] nvarchar(32) NOT NULL DEFAULT ('HIGH'),
    [status] nvarchar(64) NOT NULL DEFAULT ('OPEN'),
    [due_at] datetimeoffset(6) NULL,
    [submitted_at] datetimeoffset(6) NULL,
    [verified_at] datetimeoffset(6) NULL,
    [closed_at] datetimeoffset(6) NULL,
    [vendor_notes] nvarchar(max) NULL,
    [reviewer_remarks] nvarchar(max) NULL,
    [created_by] nvarchar(36) NOT NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [updated_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_corrective_actions] PRIMARY KEY ([id]),
    CONSTRAINT [FK_corrective_actions_quality_assessment_findings_finding_id] FOREIGN KEY ([finding_id]) REFERENCES [quality_assessment_findings] ([id]),
    CONSTRAINT [FK_corrective_actions_quality_assessments_assessment_id] FOREIGN KEY ([assessment_id]) REFERENCES [quality_assessments] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_corrective_actions_users_assigned_inspector_id] FOREIGN KEY ([assigned_inspector_id]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_corrective_actions_users_created_by] FOREIGN KEY ([created_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_corrective_actions_vendors_vendor_id] FOREIGN KEY ([vendor_id]) REFERENCES [vendors] ([id]),
    CONSTRAINT [FK_corrective_actions_work_assignments_assignment_id] FOREIGN KEY ([assignment_id]) REFERENCES [work_assignments] ([id])
);

CREATE TABLE [physical_measurements] (
    [id] nvarchar(36) NOT NULL,
    [measurement_code] nvarchar(64) NOT NULL,
    [assessment_id] nvarchar(36) NOT NULL,
    [finding_id] nvarchar(36) NULL,
    [measurement_type] nvarchar(64) NOT NULL,
    [measured_value] float NOT NULL,
    [unit] nvarchar(32) NOT NULL,
    [measurement_method] nvarchar(128) NULL,
    [instrument_reference] nvarchar(128) NULL,
    [calibration_reference] nvarchar(128) NULL,
    [inspector_id] nvarchar(36) NOT NULL,
    [specification_reference] nvarchar(255) NULL,
    [specification_version] nvarchar(64) NULL,
    [min_acceptable_value] float NULL,
    [max_acceptable_value] float NULL,
    [verification_status] nvarchar(64) NOT NULL DEFAULT ('PENDING'),
    [remarks] nvarchar(max) NULL,
    [measured_at] datetimeoffset(6) NOT NULL,
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_physical_measurements] PRIMARY KEY ([id]),
    CONSTRAINT [FK_physical_measurements_quality_assessment_findings_finding_id] FOREIGN KEY ([finding_id]) REFERENCES [quality_assessment_findings] ([id]),
    CONSTRAINT [FK_physical_measurements_quality_assessments_assessment_id] FOREIGN KEY ([assessment_id]) REFERENCES [quality_assessments] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_physical_measurements_users_inspector_id] FOREIGN KEY ([inspector_id]) REFERENCES [users] ([id])
);

CREATE TABLE [financial_transactions] (
    [id] nvarchar(36) NOT NULL,
    [payment_authorization_id] nvarchar(36) NOT NULL,
    [transaction_type] nvarchar(64) NOT NULL,
    [amount] numeric(15,2) NOT NULL,
    [currency] nvarchar(10) NOT NULL DEFAULT ('USD'),
    [transaction_reference] nvarchar(128) NOT NULL,
    [status] nvarchar(64) NOT NULL,
    [description] nvarchar(max) NULL,
    [simulation_mode] bit NOT NULL DEFAULT (1),
    [created_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    CONSTRAINT [PK_financial_transactions] PRIMARY KEY ([id]),
    CONSTRAINT [FK_financial_transactions_payment_authorizations_payment_authorization_id] FOREIGN KEY ([payment_authorization_id]) REFERENCES [payment_authorizations] ([id]) ON DELETE CASCADE
);

CREATE TABLE [corrective_action_evidence] (
    [id] nvarchar(36) NOT NULL,
    [corrective_action_id] nvarchar(36) NOT NULL,
    [evidence_id] nvarchar(36) NOT NULL,
    [submitted_by] nvarchar(36) NOT NULL,
    [submission_type] nvarchar(64) NOT NULL DEFAULT ('REWORK_COMPLETION'),
    [submitted_at] datetimeoffset(6) NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [remarks] nvarchar(max) NULL,
    CONSTRAINT [PK_corrective_action_evidence] PRIMARY KEY ([id]),
    CONSTRAINT [FK_corrective_action_evidence_corrective_actions_corrective_action_id] FOREIGN KEY ([corrective_action_id]) REFERENCES [corrective_actions] ([id]) ON DELETE CASCADE,
    CONSTRAINT [FK_corrective_action_evidence_users_submitted_by] FOREIGN KEY ([submitted_by]) REFERENCES [users] ([id]),
    CONSTRAINT [FK_corrective_action_evidence_work_evidence_evidence_id] FOREIGN KEY ([evidence_id]) REFERENCES [work_evidence] ([id])
);

CREATE INDEX [idx_ai_detections_class_id] ON [ai_detections] ([class_id]);

CREATE INDEX [idx_ai_detections_inference_id] ON [ai_detections] ([inference_id]);

CREATE INDEX [idx_ai_quality_inference_id] ON [ai_image_quality] ([inference_id]);

CREATE INDEX [idx_ai_inferences_assignment_id] ON [ai_inferences] ([assignment_id]);

CREATE INDEX [idx_ai_inferences_evidence_id] ON [ai_inferences] ([evidence_id]);

CREATE INDEX [idx_ai_inferences_project_id] ON [ai_inferences] ([project_id]);

CREATE INDEX [idx_ai_inferences_status] ON [ai_inferences] ([processing_status]);

CREATE INDEX [IX_ai_inferences_created_by] ON [ai_inferences] ([created_by]);

CREATE UNIQUE INDEX [uk_ai_inferences_inference_code] ON [ai_inferences] ([inference_code]);

CREATE INDEX [idx_report_jobs_created] ON [analytics_report_jobs] ([created_at]);

CREATE INDEX [idx_report_jobs_type] ON [analytics_report_jobs] ([report_type]);

CREATE INDEX [idx_report_jobs_user] ON [analytics_report_jobs] ([requested_by]);

CREATE UNIQUE INDEX [uk_analytics_report_jobs_report_code] ON [analytics_report_jobs] ([report_code]) WHERE [report_code] IS NOT NULL;

CREATE UNIQUE INDEX [uk_audit_chain_heads_chain_scope] ON [audit_chain_heads] ([chain_scope]);

CREATE INDEX [idx_audit_events_actor] ON [audit_events] ([actor_id]);

CREATE INDEX [idx_audit_events_category] ON [audit_events] ([event_category]);

CREATE INDEX [idx_audit_events_chain] ON [audit_events] ([chain_scope], [sequence_number]);

CREATE INDEX [idx_audit_events_code] ON [audit_events] ([event_code]);

CREATE INDEX [idx_audit_events_created_at] ON [audit_events] ([created_at]);

CREATE INDEX [idx_audit_events_created_desc] ON [audit_events] ([created_at] DESC);

CREATE INDEX [idx_audit_events_entity] ON [audit_events] ([entity_type], [entity_id]);

CREATE INDEX [idx_audit_events_entity_lookup] ON [audit_events] ([entity_type], [entity_id], [created_at] DESC);

CREATE INDEX [idx_audit_events_outcome] ON [audit_events] ([outcome]);

CREATE INDEX [idx_audit_events_project] ON [audit_events] ([project_id]);

CREATE INDEX [idx_audit_events_vendor] ON [audit_events] ([vendor_id]);

CREATE INDEX [idx_auth_audit_event_type] ON [authentication_audit] ([event_type]);

CREATE INDEX [idx_auth_audit_timestamp] ON [authentication_audit] ([event_timestamp]);

CREATE INDEX [idx_auth_audit_user_id] ON [authentication_audit] ([user_id]);

CREATE INDEX [idx_contract_docs_contract] ON [contract_documents] ([contract_id]);

CREATE INDEX [idx_contract_docs_hash] ON [contract_documents] ([sha256_hash]);

CREATE INDEX [IX_contract_documents_uploaded_by] ON [contract_documents] ([uploaded_by]);

CREATE INDEX [idx_req_evid_assign] ON [contract_requirement_evidence] ([assignment_id]);

CREATE INDEX [idx_req_evid_evid] ON [contract_requirement_evidence] ([evidence_id]);

CREATE INDEX [idx_req_evid_req] ON [contract_requirement_evidence] ([requirement_id]);

CREATE INDEX [idx_req_evid_status] ON [contract_requirement_evidence] ([status]);

CREATE INDEX [IX_contract_requirement_evidence_measured_by] ON [contract_requirement_evidence] ([measured_by]);

CREATE INDEX [IX_contract_requirement_evidence_waived_by] ON [contract_requirement_evidence] ([waived_by]);

CREATE INDEX [idx_req_approval_status] ON [contract_requirements] ([approval_status]);

CREATE INDEX [idx_req_category] ON [contract_requirements] ([category]);

CREATE INDEX [idx_req_contract] ON [contract_requirements] ([contract_id]);

CREATE INDEX [idx_req_project] ON [contract_requirements] ([project_id]);

CREATE INDEX [idx_req_zone] ON [contract_requirements] ([work_zone_id]);

CREATE INDEX [IX_contract_requirements_approved_by] ON [contract_requirements] ([approved_by]);

CREATE UNIQUE INDEX [uk_contract_requirements_requirement_code] ON [contract_requirements] ([requirement_code]);

CREATE INDEX [idx_cae_action] ON [corrective_action_evidence] ([corrective_action_id]);

CREATE INDEX [idx_cae_evidence] ON [corrective_action_evidence] ([evidence_id]);

CREATE INDEX [IX_corrective_action_evidence_submitted_by] ON [corrective_action_evidence] ([submitted_by]);

CREATE INDEX [idx_ca_assessment] ON [corrective_actions] ([assessment_id]);

CREATE INDEX [idx_ca_assignment] ON [corrective_actions] ([assignment_id]);

CREATE INDEX [idx_ca_inspector] ON [corrective_actions] ([assigned_inspector_id]);

CREATE INDEX [idx_ca_status] ON [corrective_actions] ([status]);

CREATE INDEX [idx_ca_vendor] ON [corrective_actions] ([vendor_id]);

CREATE INDEX [IX_corrective_actions_created_by] ON [corrective_actions] ([created_by]);

CREATE INDEX [IX_corrective_actions_finding_id] ON [corrective_actions] ([finding_id]);

CREATE UNIQUE INDEX [uk_corrective_actions_action_code] ON [corrective_actions] ([action_code]);

CREATE INDEX [idx_defect_hist_defect] ON [defect_history_events] ([defect_id]);

CREATE INDEX [IX_defect_history_events_actor_id] ON [defect_history_events] ([actor_id]);

CREATE INDEX [idx_defect_sim_candidate] ON [defect_similarity_candidates] ([candidate_defect_id]);

CREATE INDEX [idx_defect_sim_defect] ON [defect_similarity_candidates] ([defect_id]);

CREATE INDEX [idx_fad_request] ON [financial_approval_decisions] ([payment_request_id]);

CREATE INDEX [idx_fad_reviewer] ON [financial_approval_decisions] ([reviewer_id]);

CREATE INDEX [idx_fad_type] ON [financial_approval_decisions] ([decision_type]);

CREATE INDEX [IX_financial_approval_decisions_previous_decision_id] ON [financial_approval_decisions] ([previous_decision_id]);

CREATE INDEX [idx_ft_auth] ON [financial_transactions] ([payment_authorization_id]);

CREATE INDEX [idx_ft_type] ON [financial_transactions] ([transaction_type]);

CREATE UNIQUE INDEX [uk_financial_transactions_transaction_reference] ON [financial_transactions] ([transaction_reference]);

CREATE INDEX [idx_hid_assessment] ON [human_inspection_decisions] ([assessment_id]);

CREATE INDEX [idx_hid_assignment] ON [human_inspection_decisions] ([assignment_id]);

CREATE INDEX [idx_hid_review] ON [human_inspection_decisions] ([review_id]);

CREATE INDEX [idx_hid_type] ON [human_inspection_decisions] ([decision_type]);

CREATE INDEX [IX_human_inspection_decisions_previous_decision_id] ON [human_inspection_decisions] ([previous_decision_id]);

CREATE INDEX [IX_human_inspection_decisions_reviewer_id] ON [human_inspection_decisions] ([reviewer_id]);

CREATE INDEX [idx_hir_assessment] ON [human_inspection_reviews] ([assessment_id]);

CREATE INDEX [idx_hir_assignment] ON [human_inspection_reviews] ([assignment_id]);

CREATE INDEX [idx_hir_priority] ON [human_inspection_reviews] ([priority]);

CREATE INDEX [idx_hir_reviewer] ON [human_inspection_reviews] ([reviewer_id]);

CREATE INDEX [idx_hir_status] ON [human_inspection_reviews] ([review_status]);

CREATE UNIQUE INDEX [uk_human_inspection_reviews_review_code] ON [human_inspection_reviews] ([review_code]);

CREATE INDEX [idx_defects_category] ON [infrastructure_defects] ([category]);

CREATE INDEX [idx_defects_project] ON [infrastructure_defects] ([project_id]);

CREATE INDEX [idx_defects_recurring] ON [infrastructure_defects] ([is_recurring]);

CREATE INDEX [idx_defects_status] ON [infrastructure_defects] ([status]);

CREATE INDEX [idx_defects_vendor] ON [infrastructure_defects] ([vendor_id]);

CREATE INDEX [idx_defects_zone] ON [infrastructure_defects] ([work_zone_id]);

CREATE INDEX [IX_infrastructure_defects_assignment_id] ON [infrastructure_defects] ([assignment_id]);

CREATE INDEX [IX_infrastructure_defects_evidence_id] ON [infrastructure_defects] ([evidence_id]);

CREATE INDEX [IX_infrastructure_defects_reviewed_by] ON [infrastructure_defects] ([reviewed_by]);

CREATE UNIQUE INDEX [uk_infrastructure_defects_defect_code] ON [infrastructure_defects] ([defect_code]);

CREATE INDEX [idx_ie_assessment] ON [inspection_escalations] ([assessment_id]);

CREATE INDEX [idx_ie_review] ON [inspection_escalations] ([review_id]);

CREATE INDEX [idx_ie_status] ON [inspection_escalations] ([status]);

CREATE INDEX [IX_inspection_escalations_assigned_reviewer_id] ON [inspection_escalations] ([assigned_reviewer_id]);

CREATE INDEX [IX_inspection_escalations_escalated_by] ON [inspection_escalations] ([escalated_by]);

CREATE INDEX [idx_iv_request] ON [invoice_verifications] ([payment_request_id]);

CREATE INDEX [IX_invoice_verifications_verified_by] ON [invoice_verifications] ([verified_by]);

CREATE INDEX [idx_mv_milestone] ON [milestone_verifications] ([milestone_id]);

CREATE INDEX [idx_mv_status] ON [milestone_verifications] ([verification_status]);

CREATE INDEX [IX_milestone_verifications_verified_by] ON [milestone_verifications] ([verified_by]);

CREATE INDEX [idx_mwa_assignment] ON [milestone_work_assignments] ([assignment_id]);

CREATE INDEX [idx_mwa_milestone] ON [milestone_work_assignments] ([milestone_id]);

CREATE UNIQUE INDEX [uk_milestone_assignment] ON [milestone_work_assignments] ([milestone_id], [assignment_id]);

CREATE INDEX [idx_pa_code] ON [payment_authorizations] ([payment_code]);

CREATE INDEX [idx_pa_milestone] ON [payment_authorizations] ([milestone_id]);

CREATE INDEX [idx_pa_request] ON [payment_authorizations] ([payment_request_id]);

CREATE INDEX [idx_pa_status] ON [payment_authorizations] ([status]);

CREATE INDEX [idx_pa_vendor] ON [payment_authorizations] ([vendor_id]);

CREATE INDEX [IX_payment_authorizations_authorized_by] ON [payment_authorizations] ([authorized_by]);

CREATE INDEX [IX_payment_authorizations_project_id] ON [payment_authorizations] ([project_id]);

CREATE UNIQUE INDEX [uk_payment_authorizations_authorization_reference] ON [payment_authorizations] ([authorization_reference]);

CREATE UNIQUE INDEX [uk_payment_authorizations_idempotency_key] ON [payment_authorizations] ([idempotency_key]);

CREATE UNIQUE INDEX [uk_payment_authorizations_payment_code] ON [payment_authorizations] ([payment_code]);

CREATE INDEX [idx_prd_request] ON [payment_request_documents] ([payment_request_id]);

CREATE INDEX [IX_payment_request_documents_uploaded_by] ON [payment_request_documents] ([uploaded_by]);

CREATE INDEX [idx_pm_assessment] ON [physical_measurements] ([assessment_id]);

CREATE INDEX [idx_pm_finding] ON [physical_measurements] ([finding_id]);

CREATE INDEX [idx_pm_status] ON [physical_measurements] ([verification_status]);

CREATE INDEX [IX_physical_measurements_inspector_id] ON [physical_measurements] ([inspector_id]);

CREATE UNIQUE INDEX [uk_physical_measurements_measurement_code] ON [physical_measurements] ([measurement_code]);

CREATE INDEX [idx_contracts_contractor] ON [project_contracts] ([contractor_id]);

CREATE INDEX [idx_contracts_project] ON [project_contracts] ([project_id]);

CREATE INDEX [idx_contracts_status] ON [project_contracts] ([status]);

CREATE INDEX [IX_project_contracts_uploaded_by] ON [project_contracts] ([uploaded_by]);

CREATE UNIQUE INDEX [uk_project_contracts_contract_code] ON [project_contracts] ([contract_code]);

CREATE INDEX [idx_pm_assignments_manager] ON [project_manager_assignments] ([manager_id]);

CREATE INDEX [idx_pm_assignments_project] ON [project_manager_assignments] ([project_id]);

CREATE INDEX [IX_project_manager_assignments_assigned_by] ON [project_manager_assignments] ([assigned_by]);

CREATE INDEX [idx_pm_agreement] ON [project_milestones] ([agreement_id]);

CREATE INDEX [idx_pm_code] ON [project_milestones] ([milestone_code]);

CREATE INDEX [idx_pm_project] ON [project_milestones] ([project_id]);

CREATE INDEX [idx_pm_status] ON [project_milestones] ([status]);

CREATE INDEX [idx_pm_vendor] ON [project_milestones] ([vendor_id]);

CREATE INDEX [IX_project_milestones_approved_by] ON [project_milestones] ([approved_by]);

CREATE INDEX [IX_project_milestones_created_by] ON [project_milestones] ([created_by]);

CREATE UNIQUE INDEX [uk_project_milestones_milestone_code] ON [project_milestones] ([milestone_code]);

CREATE INDEX [idx_risk_alerts_category] ON [project_risk_alerts] ([risk_category]);

CREATE INDEX [idx_risk_alerts_level] ON [project_risk_alerts] ([risk_level]);

CREATE INDEX [idx_risk_alerts_project] ON [project_risk_alerts] ([project_id]);

CREATE INDEX [idx_risk_alerts_status] ON [project_risk_alerts] ([alert_status]);

CREATE INDEX [IX_project_risk_alerts_assessment_id] ON [project_risk_alerts] ([assessment_id]);

CREATE INDEX [IX_project_risk_alerts_resolved_by] ON [project_risk_alerts] ([resolved_by]);

CREATE INDEX [IX_project_risk_alerts_vendor_id] ON [project_risk_alerts] ([vendor_id]);

CREATE INDEX [IX_project_risk_alerts_work_assignment_id] ON [project_risk_alerts] ([work_assignment_id]);

CREATE INDEX [IX_project_risk_alerts_work_zone_id] ON [project_risk_alerts] ([work_zone_id]);

CREATE INDEX [idx_risk_assess_level] ON [project_risk_assessments] ([overall_risk_level]);

CREATE INDEX [idx_risk_assess_project] ON [project_risk_assessments] ([project_id]);

CREATE INDEX [IX_project_risk_assessments_work_zone_id] ON [project_risk_assessments] ([work_zone_id]);

CREATE UNIQUE INDEX [uk_project_risk_assessments_assessment_code] ON [project_risk_assessments] ([assessment_code]);

CREATE INDEX [idx_project_vendors_proj] ON [project_vendors] ([project_id]);

CREATE INDEX [idx_project_vendors_status] ON [project_vendors] ([association_status]);

CREATE INDEX [idx_project_vendors_vnd] ON [project_vendors] ([vendor_id]);

CREATE INDEX [IX_project_vendors_associated_by] ON [project_vendors] ([associated_by]);

CREATE INDEX [idx_projects_code] ON [projects] ([project_code]);

CREATE INDEX [idx_projects_created_by] ON [projects] ([created_by]);

CREATE INDEX [idx_projects_pincode] ON [projects] ([primary_pincode]);

CREATE INDEX [idx_projects_pm] ON [projects] ([project_manager_id]);

CREATE INDEX [idx_projects_region] ON [projects] ([region]);

CREATE INDEX [idx_projects_status] ON [projects] ([status]);

CREATE UNIQUE INDEX [uk_projects_project_code] ON [projects] ([project_code]);

CREATE INDEX [idx_qaf_assessment] ON [quality_assessment_findings] ([assessment_id]);

CREATE INDEX [idx_qaf_evidence] ON [quality_assessment_findings] ([evidence_id]);

CREATE INDEX [idx_qaf_outcome] ON [quality_assessment_findings] ([outcome]);

CREATE INDEX [IX_quality_assessment_findings_criterion_id] ON [quality_assessment_findings] ([criterion_id]);

CREATE INDEX [idx_qa_assignment] ON [quality_assessments] ([assignment_id]);

CREATE INDEX [idx_qa_predecessor] ON [quality_assessments] ([predecessor_assessment_id]);

CREATE INDEX [idx_qa_status] ON [quality_assessments] ([status]);

CREATE INDEX [IX_quality_assessments_created_by] ON [quality_assessments] ([created_by]);

CREATE INDEX [IX_quality_assessments_template_id] ON [quality_assessments] ([template_id]);

CREATE UNIQUE INDEX [uk_quality_assessments_assessment_code] ON [quality_assessments] ([assessment_code]);

CREATE INDEX [idx_qic_category] ON [quality_inspection_criteria] ([category]);

CREATE INDEX [idx_qic_template] ON [quality_inspection_criteria] ([template_id]);

CREATE UNIQUE INDEX [uk_criteria_template_code] ON [quality_inspection_criteria] ([template_id], [criterion_code]);

CREATE INDEX [idx_qit_work_type] ON [quality_inspection_templates] ([work_type]);

CREATE UNIQUE INDEX [uk_quality_inspection_templates_template_code] ON [quality_inspection_templates] ([template_code]);

CREATE INDEX [idx_refresh_tokens_token_hash] ON [refresh_tokens] ([token_hash]);

CREATE INDEX [idx_refresh_tokens_user_id] ON [refresh_tokens] ([user_id]);

CREATE UNIQUE INDEX [uk_refresh_tokens_token_hash] ON [refresh_tokens] ([token_hash]);

CREATE UNIQUE INDEX [uk_system_metadata_key] ON [system_metadata] ([key]);

CREATE INDEX [idx_users_email] ON [users] ([email]);

CREATE INDEX [idx_users_role] ON [users] ([role]);

CREATE INDEX [idx_users_status] ON [users] ([status]);

CREATE UNIQUE INDEX [uk_users_email] ON [users] ([email]);

CREATE INDEX [idx_vav_agreement] ON [vendor_agreement_versions] ([agreement_id]);

CREATE INDEX [idx_vav_version] ON [vendor_agreement_versions] ([agreement_id], [version_number]);

CREATE INDEX [IX_vendor_agreement_versions_approved_by] ON [vendor_agreement_versions] ([approved_by]);

CREATE INDEX [IX_vendor_agreement_versions_changed_by] ON [vendor_agreement_versions] ([changed_by]);

CREATE INDEX [idx_va_code] ON [vendor_agreements] ([agreement_code]);

CREATE INDEX [idx_va_project] ON [vendor_agreements] ([project_id]);

CREATE INDEX [idx_va_status] ON [vendor_agreements] ([status]);

CREATE INDEX [idx_va_vendor] ON [vendor_agreements] ([vendor_id]);

CREATE INDEX [IX_vendor_agreements_created_by] ON [vendor_agreements] ([created_by]);

CREATE UNIQUE INDEX [uk_vendor_agreements_agreement_code] ON [vendor_agreements] ([agreement_code]);

CREATE INDEX [idx_vpr_code] ON [vendor_payment_requests] ([payment_request_code]);

CREATE INDEX [idx_vpr_milestone] ON [vendor_payment_requests] ([milestone_id]);

CREATE INDEX [idx_vpr_project] ON [vendor_payment_requests] ([project_id]);

CREATE INDEX [idx_vpr_status] ON [vendor_payment_requests] ([status]);

CREATE INDEX [idx_vpr_vendor] ON [vendor_payment_requests] ([vendor_id]);

CREATE INDEX [IX_vendor_payment_requests_agreement_id] ON [vendor_payment_requests] ([agreement_id]);

CREATE INDEX [IX_vendor_payment_requests_created_by] ON [vendor_payment_requests] ([created_by]);

CREATE INDEX [IX_vendor_payment_requests_finance_reviewer_id] ON [vendor_payment_requests] ([finance_reviewer_id]);

CREATE UNIQUE INDEX [uk_vendor_payment_requests_payment_request_code] ON [vendor_payment_requests] ([payment_request_code]);

CREATE UNIQUE INDEX [uk_vpr_invoice] ON [vendor_payment_requests] ([project_id], [vendor_id], [invoice_number]);

CREATE INDEX [idx_perf_snapshot_calc] ON [vendor_performance_snapshots] ([calculated_at]);

CREATE INDEX [idx_perf_snapshot_project] ON [vendor_performance_snapshots] ([project_id]);

CREATE INDEX [idx_perf_snapshot_vendor] ON [vendor_performance_snapshots] ([vendor_id]);

CREATE INDEX [IX_vendor_performance_snapshots_scoring_configuration_id] ON [vendor_performance_snapshots] ([scoring_configuration_id]);

CREATE INDEX [idx_vendor_scoring_active] ON [vendor_scoring_configurations] ([active]);

CREATE INDEX [IX_vendor_scoring_configurations_created_by] ON [vendor_scoring_configurations] ([created_by]);

CREATE INDEX [idx_vendor_services_cat] ON [vendor_service_categories] ([service_category]);

CREATE INDEX [idx_vendors_code] ON [vendors] ([vendor_code]);

CREATE INDEX [idx_vendors_email] ON [vendors] ([email]);

CREATE INDEX [idx_vendors_pincode] ON [vendors] ([pincode]);

CREATE INDEX [idx_vendors_status] ON [vendors] ([status]);

CREATE INDEX [idx_vendors_user_id] ON [vendors] ([user_id]);

CREATE INDEX [IX_vendors_created_by] ON [vendors] ([created_by]);

CREATE UNIQUE INDEX [uk_vendors_vendor_code] ON [vendors] ([vendor_code]);

CREATE INDEX [idx_assignments_code] ON [work_assignments] ([assignment_code]);

CREATE INDEX [idx_assignments_dates] ON [work_assignments] ([planned_start_date], [target_end_date]);

CREATE INDEX [idx_assignments_priority] ON [work_assignments] ([priority]);

CREATE INDEX [idx_assignments_proj_status] ON [work_assignments] ([project_id], [status]);

CREATE INDEX [idx_assignments_proj_zone] ON [work_assignments] ([project_id], [work_zone_id]);

CREATE INDEX [idx_assignments_project] ON [work_assignments] ([project_id]);

CREATE INDEX [idx_assignments_release_status] ON [work_assignments] ([release_status]);

CREATE INDEX [idx_assignments_status] ON [work_assignments] ([status]);

CREATE INDEX [idx_assignments_vend_status] ON [work_assignments] ([vendor_id], [status]);

CREATE INDEX [idx_assignments_vendor] ON [work_assignments] ([vendor_id]);

CREATE INDEX [idx_assignments_work_type] ON [work_assignments] ([work_type]);

CREATE INDEX [idx_assignments_zone] ON [work_assignments] ([work_zone_id]);

CREATE INDEX [IX_work_assignments_created_by] ON [work_assignments] ([created_by]);

CREATE INDEX [IX_work_assignments_released_by] ON [work_assignments] ([released_by]);

CREATE UNIQUE INDEX [uk_work_assignments_assignment_code] ON [work_assignments] ([assignment_code]);

CREATE INDEX [idx_evidence_assignment] ON [work_evidence] ([assignment_id]);

CREATE INDEX [idx_evidence_category] ON [work_evidence] ([evidence_category]);

CREATE INDEX [idx_evidence_code] ON [work_evidence] ([evidence_code]);

CREATE INDEX [idx_evidence_device_integrity] ON [work_evidence] ([device_integrity_status]);

CREATE INDEX [idx_evidence_duplicate_status] ON [work_evidence] ([duplicate_status]);

CREATE INDEX [idx_evidence_geofence_status] ON [work_evidence] ([geofence_status]);

CREATE INDEX [idx_evidence_is_deleted] ON [work_evidence] ([is_deleted]);

CREATE INDEX [idx_evidence_perceptual_hash] ON [work_evidence] ([perceptual_hash]);

CREATE INDEX [idx_evidence_processing_status] ON [work_evidence] ([processing_status]);

CREATE INDEX [idx_evidence_project] ON [work_evidence] ([project_id]);

CREATE INDEX [idx_evidence_review_status] ON [work_evidence] ([review_status]);

CREATE INDEX [idx_evidence_server_receipt] ON [work_evidence] ([server_receipt_timestamp]);

CREATE INDEX [idx_evidence_uploaded_at] ON [work_evidence] ([uploaded_at]);

CREATE INDEX [idx_evidence_uploader] ON [work_evidence] ([uploaded_by]);

CREATE INDEX [idx_evidence_vendor] ON [work_evidence] ([vendor_id]);

CREATE INDEX [idx_evidence_work_zone] ON [work_evidence] ([work_zone_id]);

CREATE INDEX [IX_work_evidence_duplicate_of_evidence_id] ON [work_evidence] ([duplicate_of_evidence_id]);

CREATE INDEX [IX_work_evidence_reviewed_by] ON [work_evidence] ([reviewed_by]);

CREATE UNIQUE INDEX [uk_work_evidence_duplicate_status] ON [work_evidence] ([duplicate_status]);

CREATE UNIQUE INDEX [uk_work_evidence_evidence_code] ON [work_evidence] ([evidence_code]);

CREATE INDEX [idx_wtd_active] ON [work_type_dependencies] ([is_active]);

CREATE INDEX [idx_wtd_predecessor] ON [work_type_dependencies] ([predecessor_work_type]);

CREATE INDEX [idx_wtd_project] ON [work_type_dependencies] ([project_id]);

CREATE INDEX [idx_wtd_successor] ON [work_type_dependencies] ([successor_work_type]);

CREATE INDEX [idx_work_zones_code] ON [work_zones] ([zone_code]);

CREATE INDEX [idx_work_zones_exclusive_lock] ON [work_zones] ([is_exclusive_lock_enabled]);

CREATE INDEX [idx_work_zones_locality] ON [work_zones] ([locality]);

CREATE INDEX [idx_work_zones_pincode] ON [work_zones] ([pincode]);

CREATE INDEX [idx_work_zones_project] ON [work_zones] ([project_id]);

CREATE INDEX [idx_work_zones_status] ON [work_zones] ([status]);

CREATE INDEX [IX_work_zones_created_by] ON [work_zones] ([created_by]);

CREATE UNIQUE INDEX [uk_work_zones_zone_code] ON [work_zones] ([zone_code]);

CREATE INDEX [idx_worker_susp_status] ON [worker_access_suspensions] ([suspension_status]);

CREATE INDEX [idx_worker_susp_worker] ON [worker_access_suspensions] ([worker_id]);

CREATE INDEX [IX_worker_access_suspensions_imposed_by] ON [worker_access_suspensions] ([imposed_by]);

CREATE INDEX [idx_worker_approvals_reviewer] ON [worker_approvals] ([reviewer_id]);

CREATE INDEX [idx_worker_approvals_worker] ON [worker_approvals] ([worker_id]);

CREATE INDEX [idx_worker_certs_expiry] ON [worker_certifications] ([expiry_date]);

CREATE INDEX [idx_worker_certs_status] ON [worker_certifications] ([verification_status]);

CREATE INDEX [idx_worker_certs_type] ON [worker_certifications] ([certification_type]);

CREATE INDEX [idx_worker_certs_worker] ON [worker_certifications] ([worker_id]);

CREATE INDEX [IX_worker_certifications_verified_by] ON [worker_certifications] ([verified_by]);

CREATE INDEX [idx_worker_consents_worker] ON [worker_consents] ([worker_id]);

CREATE INDEX [IX_worker_consents_recorded_by] ON [worker_consents] ([recorded_by]);

CREATE INDEX [idx_worker_documents_status] ON [worker_documents] ([document_status]);

CREATE INDEX [idx_worker_documents_worker] ON [worker_documents] ([worker_id]);

CREATE INDEX [IX_worker_documents_uploaded_by] ON [worker_documents] ([uploaded_by]);

CREATE INDEX [idx_worker_verif_status] ON [worker_identity_verifications] ([verification_status]);

CREATE INDEX [idx_worker_verif_worker] ON [worker_identity_verifications] ([worker_id]);

CREATE INDEX [IX_worker_identity_verifications_verified_by] ON [worker_identity_verifications] ([verified_by]);

CREATE INDEX [idx_worker_incidents_project] ON [worker_incidents] ([project_id]);

CREATE INDEX [idx_worker_incidents_ref] ON [worker_incidents] ([incident_reference]);

CREATE INDEX [idx_worker_incidents_status] ON [worker_incidents] ([incident_status]);

CREATE INDEX [idx_worker_incidents_worker] ON [worker_incidents] ([worker_id]);

CREATE INDEX [idx_worker_incidents_zone] ON [worker_incidents] ([work_zone_id]);

CREATE INDEX [IX_worker_incidents_assigned_investigator_id] ON [worker_incidents] ([assigned_investigator_id]);

CREATE INDEX [IX_worker_incidents_reported_by] ON [worker_incidents] ([reported_by]);

CREATE UNIQUE INDEX [uk_worker_incidents_incident_reference] ON [worker_incidents] ([incident_reference]);

CREATE INDEX [idx_worker_notif_read] ON [worker_notifications] ([read_at]);

CREATE INDEX [idx_worker_notif_recipient] ON [worker_notifications] ([recipient_user_id]);

CREATE INDEX [idx_worker_assign_project] ON [worker_project_assignments] ([project_id]);

CREATE INDEX [idx_worker_assign_status] ON [worker_project_assignments] ([assignment_status]);

CREATE INDEX [idx_worker_assign_vendor] ON [worker_project_assignments] ([vendor_id]);

CREATE INDEX [idx_worker_assign_worker] ON [worker_project_assignments] ([worker_id]);

CREATE INDEX [idx_worker_assign_zone] ON [worker_project_assignments] ([work_zone_id]);

CREATE INDEX [IX_worker_project_assignments_assigned_by] ON [worker_project_assignments] ([assigned_by]);

CREATE INDEX [idx_worker_qr_status] ON [worker_qr_credentials] ([credential_status]);

CREATE INDEX [idx_worker_qr_token_hash] ON [worker_qr_credentials] ([token_hash]);

CREATE INDEX [idx_worker_qr_worker] ON [worker_qr_credentials] ([worker_id]);

CREATE INDEX [IX_worker_qr_credentials_issued_by] ON [worker_qr_credentials] ([issued_by]);

CREATE UNIQUE INDEX [uk_worker_qr_credentials_token_hash] ON [worker_qr_credentials] ([token_hash]);

CREATE INDEX [idx_worker_site_entry] ON [worker_site_access] ([entry_time]);

CREATE INDEX [idx_worker_site_exit] ON [worker_site_access] ([exit_time]);

CREATE INDEX [idx_worker_site_project] ON [worker_site_access] ([project_id]);

CREATE INDEX [idx_worker_site_status] ON [worker_site_access] ([access_status]);

CREATE INDEX [idx_worker_site_worker] ON [worker_site_access] ([worker_id]);

CREATE INDEX [idx_worker_site_zone] ON [worker_site_access] ([work_zone_id]);

CREATE INDEX [IX_worker_site_access_recording_officer_id] ON [worker_site_access] ([recording_officer_id]);

CREATE INDEX [idx_worker_vendor_status] ON [worker_vendor_associations] ([association_status]);

CREATE INDEX [idx_worker_vendor_vendor] ON [worker_vendor_associations] ([vendor_id]);

CREATE INDEX [idx_worker_vendor_worker] ON [worker_vendor_associations] ([worker_id]);

CREATE INDEX [idx_workers_code] ON [workers] ([worker_code]);

CREATE INDEX [idx_workers_created_by] ON [workers] ([created_by]);

CREATE INDEX [idx_workers_mobile] ON [workers] ([mobile_number]);

CREATE INDEX [idx_workers_status] ON [workers] ([current_status]);

CREATE UNIQUE INDEX [uk_workers_worker_code] ON [workers] ([worker_code]);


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
('crit-tr-01', 'tmpl-trench-001', 'TR-EVD-COMPL', 'Photographic Evidence Completeness', 'Requires photographic evidence across WORK_IN_PROGRESS, BEFORE_WORK, and AFTER_WORK phases.', 'EVIDENCE_COMPLETENESS', 1, 'CRITICAL', NULL, '{"min_photos": 2, "required_categories": ["WORK_IN_PROGRESS", "AFTER_WORK"]}', 1, SYSDATETIMEOFFSET()),
('crit-tr-02', 'tmpl-trench-001', 'TR-IMG-QUAL', 'Optical Clarity and Lighting', 'Images must not be severely blurred or underexposed so physical site features can be examined.', 'IMAGE_QUALITY', 1, 'HIGH', NULL, '{"min_blur_score": 50.0, "min_contrast_score": 15.0}', 2, SYSDATETIMEOFFSET()),
('crit-tr-03', 'tmpl-trench-001', 'TR-BAR-PRES', 'Trench Edge & Excavation Recognition', 'Automated computer vision detection of active excavation boundary and safety edge.', 'VISUAL_DETECTION', 0, 'MEDIUM', 'excavation_trench', '{"confidence_threshold": 0.50}', 3, SYSDATETIMEOFFSET()),
('crit-tr-04', 'tmpl-trench-001', 'TR-SURF-CRACK', 'Structural Sidewall Crack Check', 'Sidewall fracture or surface cracking check along trench margins.', 'VISUAL_DETECTION', 1, 'HIGH', 'crack', '{"max_allowed_detections": 0, "confidence_threshold": 0.60}', 4, SYSDATETIMEOFFSET()),
('crit-tr-05', 'tmpl-trench-001', 'TR-PHYS-DEPTH', 'Physical Trench Depth Verification', 'Physical measurement required: 2D photographs cannot reliably verify hidden depth. Must be confirmed with authorized calibrated measurement against project specification.', 'PHYSICAL_MEASUREMENT', 1, 'CRITICAL', NULL, '{"measurement_type": "TRENCH_DEPTH", "requires_authorized_spec": true}', 5, SYSDATETIMEOFFSET());
INSERT INTO quality_inspection_criteria (id, template_id, criterion_code, name, description, category, is_mandatory, severity, target_detection_class, evaluation_rule_json, order_index, created_at)
VALUES
('crit-rd-01', 'tmpl-road-001', 'RD-EVD-COMPL', 'Resurfacing Evidence Completeness', 'Evidence documenting complete resurfaced segment.', 'EVIDENCE_COMPLETENESS', 1, 'CRITICAL', NULL, '{"min_photos": 2, "required_categories": ["WORK_IN_PROGRESS", "AFTER_WORK"]}', 1, SYSDATETIMEOFFSET()),
('crit-rd-02', 'tmpl-road-001', 'RD-POTHOLE-CHK', 'Pothole & Cavity Detection', 'Verification that no unpaved potholes remain on the finished surface.', 'VISUAL_DETECTION', 1, 'CRITICAL', 'pothole', '{"max_allowed_detections": 0, "confidence_threshold": 0.60}', 2, SYSDATETIMEOFFSET()),
('crit-rd-03', 'tmpl-road-001', 'RD-CRACK-CHK', 'Surface Crack Inspection', 'Surface crack detection on freshly laid pavement.', 'VISUAL_DETECTION', 1, 'HIGH', 'crack', '{"max_allowed_detections": 0, "confidence_threshold": 0.60}', 3, SYSDATETIMEOFFSET()),
('crit-rd-04', 'tmpl-road-001', 'RD-THICK-VERIF', 'Asphalt Layer Thickness Verification', 'Physical core test measurement of asphalt layer thickness against project specification.', 'PHYSICAL_MEASUREMENT', 1, 'CRITICAL', NULL, '{"measurement_type": "ASPHALT_THICKNESS", "requires_authorized_spec": true}', 4, SYSDATETIMEOFFSET());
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
WHERE contract_reference IS NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261214080757_InitialInfraPulse', N'10.0.16');

COMMIT;
GO

BEGIN TRANSACTION;
DROP INDEX [uk_work_evidence_duplicate_status] ON [work_evidence];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261214084918_CorrectEvidenceStatusIndex', N'10.0.16');

COMMIT;
GO

BEGIN TRANSACTION;
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[work_evidence]') AND [c].[name] = N'storage_provider');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [work_evidence] DROP CONSTRAINT ' + @var + ';');
ALTER TABLE [work_evidence] ADD DEFAULT ('SQL_SERVER') FOR [storage_provider];

ALTER TABLE [work_evidence] ADD [file_content] varbinary(max) NULL;

ALTER TABLE [work_evidence] ADD [preview_content] varbinary(max) NULL;

ALTER TABLE [users] ADD [department] nvarchar(255) NULL;

ALTER TABLE [users] ADD [duty_station] nvarchar(255) NULL;

ALTER TABLE [contract_documents] ADD [document_content] varbinary(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261214094927_SqlPersistence', N'10.0.16');

COMMIT;
GO

BEGIN TRANSACTION;
ALTER TABLE [human_inspection_reviews] ADD [checklist_json] nvarchar(max) NULL;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261214095840_PersistReviewChecklist', N'10.0.16');

COMMIT;
GO

