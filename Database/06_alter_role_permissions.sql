ALTER TABLE role_permissions
ADD COLUMN can_view_audit BOOLEAN NOT NULL DEFAULT FALSE;

ALTER TABLE role_permissions
ADD CONSTRAINT chk_role_permissions_audit
CHECK (can_view_audit = FALSE OR can_view = TRUE);