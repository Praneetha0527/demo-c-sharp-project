CREATE TABLE role_permissions(
    role_id INTEGER NOT NULL,
    menu_id INTEGER NOT NULL,
    can_new BOOLEAN NOT NULL DEFAULT FALSE,
    can_modify BOOLEAN NOT NULL DEFAULT FALSE,
    can_view BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMPTZ NOT NULL
        DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMPTZ,

    CONSTRAINT pk_role_permissions
        PRIMARY KEY (role_id, menu_id),
    CONSTRAINT fk_role_permissions_role
        FOREIGN KEY (role_id)
        REFERENCES roles (role_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_role_permissions_menu
        FOREIGN KEY (menu_id)
        REFERENCES menus (menu_id)
        ON DELETE RESTRICT,
    CONSTRAINT chk_role_permissions_view
        CHECK (
            can_view = TRUE
            OR (
                can_new = FALSE
                AND can_modify = FALSE)));
CREATE INDEX idx_role_permissions_menu_id
ON role_permissions (menu_id);