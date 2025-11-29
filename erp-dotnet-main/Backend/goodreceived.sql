CREATE TABLE t_mutasistockh (
    id                  SERIAL PRIMARY KEY,
    kd_mutasi   VARCHAR(20) ,
    status              VARCHAR(100),
    tanggal             DATE,
    kd_mr               VARCHAR(20),
    cabang              varchar(100),
    id_gudang_asal      INTEGER,
    id_gudang_tujuan    INTEGER,
    keterangan          TEXT,
    keterangan_revisi   TEXT,
    revisedby          date,
    revisedate          INTEGER,
    createdate          date,
    updatedate          date,
    createby          INTEGER,
    updateby          INTEGER
);

CREATE TABLE t_mutasistockd (
    id                  SERIAL PRIMARY KEY,
    id_mutasih   INTEGER,
    kd_proses   VARCHAR(20),
    kd_barang   VARCHAR(20),
    batch          VARCHAR(50) NOT NULL,
    qty                 numeric(18,2),
    satuan              varchar(20),
    createdate          date,
    updatedate          date,
    createby          INTEGER,
    updateby          INTEGER
);

ALTER TABLE stock
ADD CONSTRAINT stock_unique_constraint UNIQUE (id_gudang, id_barang);


CREATE TABLE stock (
    id SERIAL PRIMARY KEY,
    id_barang INT,
    stock NUMERIC(18,2),
    stock_reserved NUMERIC(18,2),
    stock_diperjalanan NUMERIC(18,2),
    id_gudang INT,
    jenis_barang varchar(100),
    cabang varchar(100),
    batch varchar(50),
    tanggal_produksi DATE
);

CREATE TABLE kartu_stock (
    id SERIAL PRIMARY KEY,
    id_barang INT,
    id_gudang INT,
    tanggal DATE,
    kd_transaksi varchar(100),
    tipe_transaksi varchar(100),
    masuk NUMERIC(18,2),
    keluar NUMERIC(18,2),
    satuan varchar(20),
    keterangan varchar(max),
    batch varchar(50),
    tanggal_produksi DATE,
    createdate          date,
    updatedate          date
);

