CREATE TABLE ms_pekerja (
    id SERIAL PRIMARY KEY,
    nik VARCHAR(20),
    nama VARCHAR(200),
    telp VARCHAR(20),
    jenis_kelamin VARCHAR(10),
    tgl_lahir DATE,
    divisi INT,
    cabang VARCHAR(100),
    id_pekerjaan INT,
    alamat VARCHAR(200),
    isaktif BOOLEAN,
    createdate DATE,
    createdby INT,
    updatedate DATE,
    updateby INT
);


CREATE TABLE ms_work(
    id SERIAL PRIMARY KEY,
    jenis_pekerjaan VARCHAR(200) NULL
);

CREATE TABLE ms_lainya (
    id SERIAL PRIMARY KEY,
    kode VARCHAR(200),
    jenis VARCHAR(20),
    nama VARCHAR(200),
    urutan INT,
    createdate TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);


CREATE TABLE ms_branch (
    id SERIAL PRIMARY KEY NOT NULL,
    cabang VARCHAR(200) NULL,
    nama VARCHAR(200) NULL,
    alamat TEXT NULL
);
CREATE TABLE ms_brand (
    id SERIAL PRIMARY KEY,
    no_seq INTEGER,
    name VARCHAR(100) NOT NULL,
    quantity INTEGER,
    selling_price BIGINT,
    tariff BIGINT,
    series  VARCHAR(100),
    no_kep INTEGER
);

-- ms_items = ms_barang
-- CREATE TABLE ms_items (
--     id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
--     kd_barang VARCHAR(15) NOT NULL,
--     nama_barang VARCHAR(200),
--     jenis_barang VARCHAR(50),
--     satuan VARCHAR(20),
--     tipe_barang VARCHAR(50),
--     idKategori INTEGER,
--     harga_jual FLOAT(18,2),
--     hpp FLOAT(18,2),
--     default_expired TIMESTAMP,
--     lokasi_penyimpanan VARCHAR(100),
--     verpak VARCHAR(100),
--     id_brand INTEGER,
--     pita_cukai VARCHAR(100),
--     createdDate TIMESTAMP,
--     createdBy VARCHAR(20),
--     updateDate TIMESTAMP,
--     updateBy VARCHAR(20)
-- );

CREATE TABLE ms_items_bom (
    kd_barang VARCHAR(15) NOT NULL,
    kd_bahan VARCHAR(15) NOT NULL,
    nama_bahan VARCHAR(200),
    qty VARCHAR(20),
    satuan VARCHAR(20),
    alternatif VARCHAR(20),
    createdDate TIMESTAMP,
    createdBy VARCHAR(20),
    updateDate TIMESTAMP,
    updateBy VARCHAR(20)
);

CREATE TABLE ms_items_process (
    kd_barang VARCHAR(15) NOT NULL,
    kd_proses VARCHAR(15),
    nama_proses VARCHAR(100),
    kd_barang_hasil VARCHAR(15),
    target_day VARCHAR(25) NOT NULL,
    satuan VARCHAR(20),
    manpower VARCHAR(20),
    idPekerjaan INT,
    isGlobal BOOLEAN,
    upah BIGINT,
    createdDate TIMESTAMP,
    createdBy VARCHAR(20),
    updateDate TIMESTAMP,
    updateBy VARCHAR(20)
);

CREATE TABLE ms_supplierh (
    id SERIAL PRIMARY KEY,
    kd_supplier VARCHAR(15) NOT NULL,
    nama_supplier VARCHAR(100) NULL,
    kontak_person VARCHAR(50) NULL,
    nama_penagihan VARCHAR(50) NULL,
    telp_supplier VARCHAR(20) NULL,
    fax_supplier VARCHAR(20) NULL,
    email_supplier VARCHAR(50) NULL,
    npwp VARCHAR(50) NULL,
    jenis_produk VARCHAR(100) NULL,
    alamat VARCHAR(200) NULL,
    isAktif BOOLEAN NULL,
    keterangan varchar(200) NULL,
    createdDate TIMESTAMP WITHOUT TIME ZONE NULL,
    createdBy BIGINT NULL,
    updateDate TIMESTAMP WITHOUT TIME ZONE  NULL,
    updateBy BIGINT NULL
);

CREATE TABLE ms_supplierd (
    id SERIAL PRIMARY KEY,
    kd_supplier VARCHAR(15) NULL,
    kd_barang VARCHAR(15) NULL,
    nama_barang VARCHAR(200) NULL,
    qty_minimal NUMERIC NULL,
    qty_maksimal NUMERIC NULL,
    no_rekening VARCHAR(20) NULL,
    satuan VARCHAR(50) NULL,
    harga_beli_netto FLOAT NULL,
    createdDate TIMESTAMP WITHOUT TIME ZONE  NULL,
    createdBy BIGINT NULL,
    updateDate TIMESTAMP WITHOUT TIME ZONE  NULL,
    updateBy BIGINT NULL
);

-- ms_items = ms_barang
CREATE TABLE ms_items (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kd_barang VARCHAR(15) NOT NULL,
    nama_barang VARCHAR(200),
    jenis_barang VARCHAR(50),
    satuan VARCHAR(20),
    tipe_barang VARCHAR(50),
    idKategori INTEGER,
    harga_jual FLOAT,
    hpp FLOAT,
    default_expired TIMESTAMP,
    lokasi_penyimpanan VARCHAR(100),
    verpak VARCHAR(100),
    id_brand INTEGER,
    pita_cukai VARCHAR(100),
    createdDate TIMESTAMP without time zone,
    createdBy INTEGER,
    updateDate TIMESTAMP without time zone,
    updateBy INTEGER
);

CREATE TABLE ms_items_bom (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kd_barang VARCHAR(15) NOT NULL,
    kd_bahan VARCHAR(15) NOT NULL,
    nama_bahan VARCHAR(200),
    qty NUMERIC,
    satuan VARCHAR(20),
    alternatif VARCHAR(20),
    createdDate TIMESTAMP without time zone,
    createdBy INTEGER,
    updateDate TIMESTAMP without time zone,
    updateBy INTEGER
);

CREATE TABLE ms_items_process (
    id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    kd_barang VARCHAR(15) NOT NULL,
    kd_proses VARCHAR(15),
    nama_proses VARCHAR(100),
    kd_barang_hasil VARCHAR(15),
    target_day VARCHAR(25) NOT NULL,
    satuan VARCHAR(20),
    manpower VARCHAR(20),
    idPekerjaan INT,
    isGlobal BOOLEAN,
    upah BIGINT,
    createdDate TIMESTAMP without time zone,
    createdBy INTEGER,
    updateDate TIMESTAMP without time zone,
    updateBy INTEGER
);

CREATE TABLE ms_supplierh (
    id SERIAL PRIMARY KEY,
    kd_supplier VARCHAR(15) NOT NULL,
    nama_supplier VARCHAR(100) NULL,
    kontak_person VARCHAR(50) NULL,
    nama_penagihan VARCHAR(50) NULL,
    telp_supplier VARCHAR(20) NULL,
    fax_supplier VARCHAR(20) NULL,
    email_supplier VARCHAR(50) NULL,
    npwp VARCHAR(50) NULL,
    jenis_produk VARCHAR(100) NULL,
    alamat VARCHAR(200) NULL,
    isAktif BOOLEAN NULL,
    createdDate TIMESTAMP NULL,
    createdBy BIGINT NULL,
    updateDate TIMESTAMP NULL,
    updateBy BIGINT NULL
);

CREATE TABLE ms_supplierd (
    kd_supplier VARCHAR(15) NULL,
    kd_barang VARCHAR(15) NULL,
    nama_barang VARCHAR(200) NULL,
    qty_minimal VARCHAR(10) NULL,
    qty_maksimal VARCHAR(10) NULL,
    satuan VARCHAR(50) NULL,
    harga_beli_netto FLOAT(18, 2) NULL,
    createdDate TIMESTAMP NULL,
    createdBy BIGINT NULL,
    updateDate TIMESTAMP NULL,
    updateBy BIGINT NULL
);

CREATE TABLE ms_finance (
    id SERIAL PRIMARY KEY,
    kd_keuangan VARCHAR(10) NOT NULL,
    nama VARCHAR(150),
    jenis_transaksi VARCHAR(50),
    kategori VARCHAR(100),
    isLabaRugi BOOLEAN
);

CREATE TABLE ms_category (
    id SERIAL PRIMARY KEY,
    kategori VARCHAR(200)
);

CREATE TABLE ms_customer (
    id SERIAL PRIMARY KEY,
    kd_customer VARCHAR(15) NOT NULL,
    nama_customer VARCHAR(100),
    kontak_person VARCHAR(20) NOT NULL,
    nama_penagihan VARCHAR(50),
    telp_customer VARCHAR(20),
    fax_customer VARCHAR(20),
    email_customer VARCHAR(50),
    alamat_customer VARCHAR(200),
    isAktif BOOLEAN,
    createddate TIMESTAMP,
    createdby BIGINT,
    updateddate TIMESTAMP,
    updatedby BIGINT
);

CREATE TABLE ms_top (
    id SERIAL PRIMARY KEY,
    term_of_payment VARCHAR(100),
    jangka_waktu VARCHAR(5),
    satuan VARCHAR(50) NOT NULL CHECK (satuan IN ('Hari', 'Minggu', 'Bulan')),
    createddate TIMESTAMP,
    createdby BIGINT,
    updateddate TIMESTAMP,
    updatedby BIGINT
);

CREATE TABLE ms_role (
    id SERIAL PRIMARY KEY,
    role VARCHAR(200)NULL,
);

CREATE TABLE ms_kasbank (
    id SERIAL PRIMARY KEY,
    kd_kasbank VARCHAR(15) NOT NULL,
    nama VARCHAR(50),
    jenis VARCHAR(10),
    atas_nama VARCHAR(150),
    nama_bank VARCHAR(100),
    no_rekening VARCHAR(100),
    saldo NUMERIC(18,2)
);

CREATE TABLE t_goodreceivedh(
    id SERIAL PRIMARY KEY,
    kd_gr varchar(20),
    tanggal Date,
    id_po int,
    no_sj VARCHAR(50),
    cabang VARCHAR(100),
    id_gudang int,
    keterangan VARCHAR(200),
    status VARCHAR(200),
    createby int,
    createdate date,
    updatedate date,
    updateby int
);

CREATE TABLE t_goodreceivedd(
    id SERIAL PRIMARY KEY,
    id_grh int,
    id_barang int,
    batch varchar(50),
    qty_gr numeric,
    qty_po numeric,
    satuan varchar(20),
    id_gudang int,
    expired date,
    createby int,
    createdate date,
    updatedate date,
    updateby int
);

CREATE TABLE t_goodreceivedh_log(
    id SERIAL PRIMARY KEY,
    kd_gr varchar(20),
    tanggal Date,
    id_po int,
    no_sj VARCHAR(50),
    cabang VARCHAR(100),
    id_gudang int,
    keterangan VARCHAR(200),
    status VARCHAR(200),
    createby int,
    createdate date
);
CREATE TABLE t_goodreceivedd_log(
    id SERIAL PRIMARY KEY,
    id_grh int,
    id_barang int,
    batch varchar(50),
    qty_gr numeric,
    qty_po numeric,
    satuan varchar(20),
    id_gudang int,
    expired date,
    createby int,
    createdate date
);


-- jenis_barang VARCHAR(50),
-- cabang VARCHAR(50), ini dari gudang

CREATE TABLE stock (
    id SERIAL PRIMARY KEY,
    kd_barang VARCHAR(20) NOT NULL,
    stock NUMERIC,
    id_gudang INT NOT NULL,
    batch VARCHAR(50),
    tanggal_produksi DATE,
    createdate date,
    updatedate date,
    createby int,
    updateby int
);






--BUAT PR,PO,GR
CREATE TABLE detail_items (
    id SERIAL PRIMARY KEY,
    id_ip int,
    purchase_order_id INT,
    good_received_id INT,
    purchase_request_id INTEGER,
    retur_pembelian_id INT,
    item_id INTEGER NOT NULL,
    batch VARCHAR(15),
    qty_pr FLOAT ,
    qty_rp FLOAT ,
    qty_po FLOAT ,
    qty_gr FLOAT,
    qty_ip FLOAT,
    qty_outstanding FLOAT,
	harga int,
    satuan VARCHAR(10),
    gudang VARCHAR(150),
    tgl_expired DATE,
    tanggal_target DATE,
    status VARCHAR(10),
    keterangan_revisi TEXT,
    total INT,
    subtotal INT,
    vat INT,
    vat_amount INT,
    grand_total INT,
    kode_request INT,

    -- is_good_received BOOLEAN DEFAULT TRE,
    -- is_purchase_order BOOLEAN DEFAULT FALSE,
    -- is_purchase_request BOOLEAN DEFAULT FALSE,

    created_at TIMESTAMP DEFAULT CURRENT_DATE,
    updated_at TIMESTAMP DEFAULT CURRENT_DATE
);

CREATE TABLE purchase_request (
    id SERIAL PRIMARY KEY,
    kode_request VARCHAR(100) NOT NULL,
    status VARCHAR(50) NOT NULL,
    tanggal DATE NOT NULL,
    request_by INTEGER NOT NULL,
    cabang_id INTEGER NOT NULL,
    keterangan VARCHAR(255),
    handled_by INTEGER,
    keterangan_rejected VARCHAR(255) DEFAULT NULL,
    created_at DATE DEFAULT CURRENT_DATE,
    updated_at DATE DEFAULT CURRENT_DATE
);

CREATE TABLE retur_pembelian(
    id SERIAL PRIMARY KEY,
    no_rp VARCHAR(50) NOT NULL,
    no_po VARCHAR(50),
    no_gr VARCHAR(50),
    idSupplier INT,
    tanggal DATE,
    keterangan TEXT,
    idCabang INT,
    create_by INT,
    update_by INT
);


CREATE TABLE t_purchaseorderh (
    id SERIAL PRIMARY KEY,
    kd_po VARCHAR(20),
    tanggal DATE,
    kd_supplier VARCHAR(100),
    cabang VARCHAR(100),
    mata_uang VARCHAR(100),
    id_top INT,
    status VARCHAR(50),
    kurs_idr NUMERIC(18,2),
    eta DATE,
    keterangan VARCHAR(200),
    createdby INT,
    updatedby INT,
    updatedate DATE,
    keterangan_rejecte VARCHAR(200),
    rejectdate DATE,
    rejectedby INT
    );

CREATE TABLE t_purchaseorderd (
    id SERIAL PRIMARY KEY,
    kd_po VARCHAR(20),
    kd_pr VARCHAR(20),
    kd_barang VARCHAR(20),
    nama_barang VARCHAR(20),
    qty_po NUMERIC(18,2),
    qty_gr NUMERIC(18,2),
    qty_pr NUMERIC(18,2),
    qty_outstanding NUMERIC(18,2),
    satuan VARCHAR(20),
    harga NUMERIC(18,2),
    total NUMERIC(18,2),
    status VARCHAR(100),
    vat VARCHAR(5),
    createdby INT,
    createdate DATE,
    updatedate DATE,
    updatedby INT
);


CREATE TABLE ms_user (
    id SERIAL PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    password TEXT NOT NULL,
    nama VARCHAR(100) NOT NULL,
    nik VARCHAR(20) UNIQUE,
    no_telp VARCHAR(15),
    salt TEXT NOT NULL,
    kd_role INT NOT NULL,
    refresh_token VARCHAR(255),
    jenis_kelamin CHAR(1),
    divisi INT,
    alamat TEXT,
    tanggal_lahir DATE,
    cabang_id INT,
    isaktif BOOLEAN NOT NULL,
    createdby INT NOT NULL,
    createdat TIMESTAMP WITHOUT TIME ZONE,
    updatedby INT,
    updatedat TIMESTAMP WITHOUT TIME ZONE
);


CREATE TABLE t_mutasistockh (
    id                  SERIAL PRIMARY KEY,
    kd_mutasi   VARCHAR(20) ,
    status              VARCHAR(100),
    tanggal             DATE,
    id_mr               int,
    cabang              varchar(100),
    id_gudang_asal      INTEGER,
    id_gudang_tujuan    INTEGER,
    keterangan          TEXT,
    keterangan_revisi   TEXT,
    unpostingdate          date,
    unpostingby          INTEGER,
    createdate          date,
    updatedate          date,
    createby          INTEGER,
    updateby          INTEGER
);

CREATE TABLE t_mutasistockd (
    id                  SERIAL PRIMARY KEY,
    id_mutasih   INTEGER,
    kd_proses   VARCHAR(20),
    id_barang   INT,
    batch          VARCHAR(50) NOT NULL,
    qty                 numeric(18,2),
    satuan              varchar(20),
    createdate          date,
    updatedate          date,
    createby          INTEGER,
    updateby          INTEGER
);

CREATE TABLE t_mutasistockh_log (
    id                  SERIAL PRIMARY KEY,
    kd_mutasi   VARCHAR(20) ,
    status              VARCHAR(100),
    tanggal             DATE,
    id_mr               int,
    cabang              varchar(100),
    id_gudang_asal      INTEGER,
    id_gudang_tujuan    INTEGER,
    keterangan          TEXT,
    keterangan_revisi   TEXT,
    unpostingdate          date,
    unpostingby          INTEGER,
    createdate          date,
    createby          int
);

CREATE TABLE t_mutasistockd_log (
    id                  SERIAL PRIMARY KEY,
    id_mutasih   INTEGER,
    kd_proses   VARCHAR(20),
    id_barang   INT,
    batch          VARCHAR(50) NOT NULL,
    qty                 numeric(18,2),
    satuan              varchar(20),
    createdate          date,
    createby          int
);



CREATE TABLE t_stockopnameh (
    id                  SERIAL PRIMARY KEY,
    kd_opname   VARCHAR(50) NOT NULL,
    cabang           varchar(100),
    status              VARCHAR(100),
    id_gudang      INTEGER NOT NULL,
    jenis_barang   VARCHAR(50) NOT NULL,
    tanggal                date,
    tanggal_opname   date,
    keterangan         varchar(200),
    keterangan_revisi varchar(200),
    createdate          date,
    createby          INTEGER,
    updatedate          date,
    updateby          INTEGER
);

CREATE TABLE t_stockopnamed (
    id                  SERIAL PRIMARY KEY,
    id_opnameh   INTEGER NOT NULL,
    kd_barang              VARCHAR(20),
    batch          VARCHAR(50) NOT NULL,
    qty_fisik                 FLOAT NOT NULL,
    satuan           VARCHAR(20),
    keterangan          VARCHAR(200),
    createdate          date,
    createby          INTEGER,
    updatedate          date,
    updateby          INTEGER

);


CREATE TABLE invoice_dp
(
    id serial PRIMARY KEY,
    no_invoice_dp VARCHAR(100),
    no_po VARCHAR(100),
    supplier VARCHAR(100),
    top_id int,
    dp NUMERIC(18,2),
    cabang VARCHAR(100),
    tanggal DATE,
    tipe VARCHAR(100),
    no_faktur VARCHAR(100),
    jatuh_tempo Datetime,
    vat INT,
    keterangan TEXT,
    created_at TIMESTAMP,
    created_by int,
    update_by TIMESTAMP,
    updated_by int
);

CREATE TABLE retur_pembelian(
    id SERIAL PRIMARY KEY,
    no_rp VARCHAR(50),
    no_po VARCHAR(50),
    no_gr VARCHAR(50),
    idSupplier INT,
    tanggal DATE,
    keterangan TEXT,
    idCabang INT,
    create_by INT,
    update_by INT,
    updated_at TIMESTAMP DEFAULT CURRENT_DATE,
    created_at TIMESTAMP DEFAULT CURRENT_DATE
);

CREATE TABLE invoice_pembelian (
    id serial primay key,
    no_ip varchar(100),
    no_po varchar (100),
    supplier varchar(100),
    top_id int,
    dp numeric (18.2),
    tanggal date,
    no_gr varchar(100),
    no_faktur varchar(50),
    jatuh_tempo date,
    cabang varchar (100),
    keterangan varchar (200),
    created_by int,
    updated_by int
);

CREATE TABLE mRole (
    id SERIAL PRIMARY KEY,
    role_name VARCHAR(100),
    createdDate timestamp default CURRENT_TIMESTAMP,
    createdBy int
);
CREATE TABLE mRoleAccess (
    id SERIAL PRIMARY KEY,
    role_id INT ,
    menu_id INT ,
    akses INT  ,
    createdDate timestamp default CURRENT_TIMESTAMP,
    createdBy int
);


CREATE TABLE ms_gudang (
    id SERIAL PRIMARY KEY,
    nama VARCHAR(200) NOT NULL,
    cabang VARCHAR(100) NOT NULL,
    keterangan VARCHAR(200),
    created_at TIMESTAMP WITHOUT TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP WITHOUT TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    created_by INT NOT NULL,
    updated_by INT NOT NULL
);



