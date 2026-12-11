CREATE TABLE audit_logs(
    audit_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id INTEGER NOT NULL,
    menu_id INTEGER NOT NULL,
    action_type VARCHAR(30) NOT NULL,
    entity_name VARCHAR(100) NOT NULL,
    record_id VARCHAR(100) NOT NULL,
    description VARCHAR(1000) NOT NULL,
    old_values JSONB,
    new_values JSONB,
    created_at TIMESTAMPTZ NOT NULL
        DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT chk_audit_logs_action
        CHECK (
            action_type IN (
                'NEW',
                'MODIFY',
                'ACTIVATE',
                'DEACTIVATE',
                'ISSUE',
                'RETURN',
                'RESET_PASSWORD',
                'CHANGE_PASSWORD',
                'ASSIGN_ROLE',
                'UPDATE_PERMISSION')),
    CONSTRAINT fk_audit_logs_user
        FOREIGN KEY (user_id)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_audit_logs_menu
        FOREIGN KEY (menu_id)
        REFERENCES menus (menu_id)
        ON DELETE RESTRICT);

CREATE INDEX idx_audit_logs_user_id
ON audit_logs (user_id);
CREATE INDEX idx_audit_logs_menu_id
ON audit_logs (menu_id);
CREATE INDEX idx_audit_logs_created_at
ON audit_logs (created_at DESC);
CREATE INDEX idx_audit_logs_record
ON audit_logs (entity_name, record_id);