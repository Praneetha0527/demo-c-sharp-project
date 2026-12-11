CREATE TABLE menus(
    menu_id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    menu_code VARCHAR(50) NOT NULL,
    menu_name VARCHAR(100) NOT NULL,
    parent_menu_id INTEGER,
    route_path VARCHAR(200),
    icon_name VARCHAR(50),
    display_order INTEGER NOT NULL DEFAULT 0,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL
        DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMPTZ,

    CONSTRAINT fk_menus_parent
        FOREIGN KEY (parent_menu_id)
        REFERENCES menus (menu_id)
        ON DELETE RESTRICT,
    CONSTRAINT chk_menus_code
        CHECK (TRIM(menu_code) <> ''),
    CONSTRAINT chk_menus_name
        CHECK (TRIM(menu_name) <> ''),
    CONSTRAINT chk_menus_display_order
        CHECK (display_order >= 0),
    CONSTRAINT chk_menus_parent
        CHECK (parent_menu_id <> menu_id),
    CONSTRAINT chk_menus_route
        CHECK (
            route_path IS NULL
            OR route_path LIKE '/%'));

CREATE UNIQUE INDEX uq_menus_code
ON menus (LOWER(TRIM(menu_code)));
CREATE UNIQUE INDEX uq_menus_route
ON menus (LOWER(TRIM(route_path)))
WHERE route_path IS NOT NULL;
CREATE INDEX idx_menus_parent
ON menus (parent_menu_id);
CREATE INDEX idx_menus_display_order
ON menus (display_order);