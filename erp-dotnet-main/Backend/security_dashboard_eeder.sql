TRUNCATE submenu_role;

TRUNCATE dashboard_attribute;
TRUNCATE dashboard_akses;

TRUNCATE main_akses_role;
TRUNCATE ms_role;



INSERT INTO ms_role (id,role)
VALUES
  (1,'Adminitstrator'),
  (2,'Direktur'),
  (3,'Manajer'),
  (4,'Purchasing'),
  (5,'Accounting'),
  (6,'Penjualan'),
  (7,'Admin Gudang'),
  (8,'PPIC'),
  (9,'Admin Produksi'),
  (10,'Quality Control');

INSERT INTO dashboard_attribute (id,nama, "order")
VALUES
(1,'Pembelian', 1),
(2,'Gudang', 2),
(3,'PPIC', 3),
(4,'Penjualan', 4),
(5,'Keuangan', 5);

-- Pembelian
INSERT INTO dashboard_akses (dashboard_attribute_id, role, akses)
VALUES
(1, 1, true),
(1, 2, true),
(1, 3, true),
(1, 4, true),
(1, 5, true),
(1, 6, true),
(1, 7, true),
(1, 8, true),
(1, 9, true);

-- Gudang
INSERT INTO dashboard_akses (dashboard_attribute_id, role, akses)
VALUES
(2, 1, true),
(2, 2, true),
(2, 3, true),
(2, 4, true),
(2, 5, true),
(2, 6, true),
(2, 7, true),
(2, 8, true),
(2, 9, true);

-- PPIC
INSERT INTO dashboard_akses (dashboard_attribute_id, role, akses)
VALUES
(3, 1, true),
(3, 2, true),
(3, 3, true),
(3, 4, true),
(3, 5, true),
(3, 6, true),
(3, 7, true),
(3, 8, true),
(3, 9, true);


-- Penjualan
INSERT INTO dashboard_akses (dashboard_attribute_id, role, akses)
VALUES
(4, 1, true),
(4, 2, true),
(4, 3, true),
(4, 4, true),
(4, 5, true),
(4, 6, true),
(4, 7, true),
(4, 8, true),
(4, 9, true);

-- Keuangan
INSERT INTO dashboard_akses (dashboard_attribute_id, role, akses)
VALUES
(5, 1, true),
(5, 2, true),
(5, 3, true),
(5, 4, true),
(5, 5, true),
(5, 6, true),
(5, 7, true),
(5, 8, true),
(5, 9, true);

