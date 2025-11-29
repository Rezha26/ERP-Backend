
// JUST DUMY FOR DEPLOYMENT
CREATE TABLE ms_role (
    id SERIAL PRIMARY KEY,
    role VARCHAR(50) NOT NULL
);
CREATE TABLE dashboard_attribute (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(200),
    "order" INT
);
INSERT INTO dashboard_attribute (nama, "order")
VALUES
    ('all', 1),
    ('pembelian', 2),
    ('gudang', 3),
    ('ppic', 4),
    ('penjualan', 5),
    ('keuangan', 6);

CREATE TABLE dashboard_akses (
    id SERIAL PRIMARY KEY,
    id_dashboard_attribute INT,
    role INT,
    akses INT
);

CREATE TABLE main_menu (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(200),
    "order" INT
);
INSERT INTO main_menu (nama, "order")
VALUES
    ('master', 1),
    ('pembelian', 2),
    ('gudang', 3),
    ('ppic', 4),
    ('produksi', 5),
    ('penjualan', 6),
    ('keuangan', 7),
    ('security-manager', 8);


CREATE TABLE main_akses_role (
    id SERIAL PRIMARY KEY,
    id_menu INT,
    role INT,
    akses INT
);
INSERT INTO main_akses_role (id_menu, role, akses)
VALUES
    (1, 1, 1),
    (1, 2, 2);


CREATE TABLE sub_menu (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(200),
    parent INT NULL,
    "order" INT
);
INSERT INTO sub_menu (nama, parent, "order")
VALUES
    ('Purchase Request', 1, 1),
    ('Purchase Order', 1, 2),
    ('Return Pembelian', 1, 3),
    ('Invoice DP', 1, 4),
    ('Invoid Pembelian', 1, 5),
    ('Laporan PO', 1, 6),
    ('Laporan', 1, 7);

CREATE TABLE sub_menu_attribute (
    id SERIAL PRIMARY KEY,
    id_sub_menu INT,
    nama VARCHAR(200),
    "order" INT
);
INSERT INTO sub_menu_attribute (id_sub_menu, nama, "order")
VALUES
    (1, 'approve', 1),
    (1, 'unapprove', 2);


CREATE TABLE sub_menu_attribute_role (
    id SERIAL PRIMARY KEY,
    id_sub_menu_attribute INT,
    role INT,
    akses INT
);
INSERT INTO sub_menu_attribute_role (id_sub_menu_attribute, role, akses)
VALUES
    (1, 1, 1),
    (1, 2, 2);




