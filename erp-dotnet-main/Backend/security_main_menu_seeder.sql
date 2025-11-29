

INSERT INTO main_menu (id,nama, "order")
VALUES
( 1, 'Master', 1),
( 2, 'Pembelian', 2),
( 3, 'Gudang', 3),
( 4, 'PPIC', 4),
( 5, 'Produksi', 5),
( 6, 'Penjualan', 6),
( 7, 'Keuangan', 7),
( 8, 'Security Manager', 8),
( 9, 'Laporan CSCK', 9);

-- Master
INSERT INTO main_akses_role (id_menu, role, akses)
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

-- Pembelian
INSERT INTO main_akses_role (id_menu, role, akses)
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

-- GUdang
INSERT INTO main_akses_role (id_menu, role, akses)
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


-- PPIC
INSERT INTO main_akses_role (id_menu, role, akses)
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

-- Produksi
INSERT INTO main_akses_role (id_menu, role, akses)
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

-- Penjualan
INSERT INTO main_akses_role (id_menu, role, akses)
VALUES
(6, 1, true),
(6, 2, true),
(6, 3, true),
(6, 4, true),
(6, 5, true),
(6, 6, true),
(6, 7, true),
(6, 8, true),
(6, 9, true);

-- Keuangan
INSERT INTO main_akses_role (id_menu, role, akses)
VALUES
(7, 1, true),
(7, 2, true),
(7, 3, true),
(7, 4, true),
(7, 5, true),
(7, 6, true),
(7, 7, true),
(7, 8, true),
(7, 9, true);

-- Security Manager
INSERT INTO main_akses_role (id_menu, role, akses)
VALUES
(8, 1, true),
(8, 2, true),
(8, 3, true),
(8, 4, true),
(8, 5, true),
(8, 6, true),
(8, 7, true),
(8, 8, true),
(8, 9, true);