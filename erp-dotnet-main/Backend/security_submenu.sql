INSERT INTO submenu (id, nama, url, id_menu, "order", icon) VALUES
( 1 , 'Master Barang', '/master-barang', 1, 1, 'icon-barang'),
( 2 , 'Master Gudang', '/master-gudang', 1, 2, 'icon-gudang'),
( 3 , 'Master T.O.P(Term of Payment)', '/master-top', 1, 3, 'icon-top'),
( 4 , 'Master Keuangan', '/master-keuangan', 2, 1, 'icon-keuangan'),
( 5 , 'Master Supplier', '/master-supplier', 2, 2, 'icon-supplier'),
( 6 , 'Master Customer', '/master-customer', 2, 3, 'icon-customer'),
( 7 , 'Data Karyawan', '/data-karyawan', 3, 1, 'icon-karyawan'),
( 8 , 'Data Buruh', '/data-buruh', 3, 2, 'icon-buruh');


-- Master Barang
INSERT INTO submenu_attribute (id_submenu, nama, "order")
VALUES
(1, 'Create', 1),
(1, 'Edit', 2),
(1, 'Delete', 4),
(1, 'Submit', 8);

INSERT INTO submenu_attribute (id_submenu, nama, "order")
VALUES
(2, 'Create', 1),
(2, 'Edit', 2),
(2, 'Delete', 4),
(2, 'Submit', 8),
(2, 'Approve', 16),
(2, 'Unapprove', 32),
(2, 'Rejected', 64),
(2, 'Unposting', 128),
(2, 'Cancel', 256),
(2, 'Print', 512);

INSERT INTO submenu_role (id_submenu, role, akses)
VALUES
(1, 1, 2),
(1, 2, 2),
(1, 3, 2),
(1, 4, 2),
(1, 5, 2),
(1, 6, 2),
(1, 7, 2),
(1, 8, 2),
(1, 9, 2);

-- Master Gudang


INSERT INTO submenu_role (id_submenu, role, akses)
VALUES
(2, 1, 2),
(2, 2, 2),
(2, 3, 2),
(2, 4, 2),
(2, 5, 2),
(2, 6, 2),
(2, 7, 2),
(2, 8, 2),
(2, 9, 2);

-- Master T.O.P(Term of Payment)
INSERT INTO submenu_role (id_submenu, role, akses)
VALUES
(3, 1, 2),
(3, 2, 2),
(3, 3, 2),
(3, 4, 2),
(3, 5, 2),
(3, 6, 2),
(3, 7, 2),
(3, 8, 2),
(3, 9, 2);

-- Master Keuangan
INSERT INTO submenu_role (id_submenu, role, akses)
VALUES
(4, 1, 2),
(4, 2, 2),
(4, 3, 2),
(4, 4, 2),
(4, 5, 2),
(4, 6, 2),
(4, 7, 2),
(4, 8, 2),
(4, 9, 2);

-- Master Supplier
INSERT INTO submenu_role (id_submenu, role, akses)
VALUES
(5, 1, 2),
(5, 2, 2),
(5, 3, 2),
(5, 4, 2),
(5, 5, 2),
(5, 6, 2),
(5, 7, 2),
(5, 8, 2),
(5, 9, 2);

-- Master Customer
INSERT INTO submenu_role (id_submenu, role, akses)
VALUES
(6, 1, 2),
(6, 2, 2),
(6, 3, 2),
(6, 4, 2),
(6, 5, 2),
(6, 6, 2),
(6, 7, 2),
(6, 8, 2),
(6, 9, 2);

-- Master Karyawan
INSERT INTO submenu_role (id_submenu, role, akses)
VALUES
(7, 1, 2),
(7, 2, 2),
(7, 3, 2),
(7, 4, 2),
(7, 5, 2),
(7, 6, 2),
(7, 7, 2),
(7, 8, 2),
(7, 9, 2);

-- Master Buruh
INSERT INTO submenu_role (id_submenu, role, akses)
VALUES
(8, 1, 2),
(8, 2, 2),
(8, 3, 2),
(8, 4, 2),
(8, 5, 2),
(8, 6, 2),
(8, 7, 2),
(8, 8, 2),
(8, 9, 2);





