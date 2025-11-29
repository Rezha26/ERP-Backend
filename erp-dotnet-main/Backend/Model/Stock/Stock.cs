using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
namespace ERPMono.Model.Stock
{
    // public class Stock
    // {
    //     public int id { get; set; }
    //     public string kd_barang { get; set; }
    //     public decimal stock { get; set; }
    //     public int id_gudang { get; set; }
    //     public string jenis_barang { get; set; }
    //     public string cabang { get; set; }
    //     public string batch { get; set; }
    //     public DateTime? tanggal_produksi { get; set; }
    //     public DateTime? createdate { get; set; }
    //     public DateTime? updatedate { get; set; }
    //     public int createby { get; set; }
    //     public int updateby { get; set; }
    // }


    public class Stock
    {
        public int id { get; set; }
        public int id_barang { get; set; }
        public decimal stock { get; set; }
        public decimal stock_reserved { get; set; }
        public decimal stock_diperjalanan { get; set; }
        public int id_gudang { get; set; }
        public string jenis_barang { get; set; } = string.Empty;
        public string cabang { get; set; } = string.Empty;
        public string? batch { get; set; }
        public DateTime? tanggal_produksi { get; set; }
    }
    public class StockCreateDto
    {
        public int id_barang { get; set; }
        public decimal stock { get; set; }
        public decimal stock_reserved { get; set; }
        public decimal stock_diperjalanan { get; set; }
        public int id_gudang { get; set; }
        public string jenis_barang { get; set; } = string.Empty;
        public string cabang { get; set; } = string.Empty;
        public string? batch { get; set; }
        public DateTime? tanggal_produksi { get; set; }
    }

    public class KartuStock
    {
        public int id { get; set; }
        public int id_barang { get; set; }
        public int id_gudang { get; set; }
        public DateTime tanggal { get; set; }
        public string kd_transaksi { get; set; } = string.Empty;
        public string tipe_transaksi { get; set; } = string.Empty;
        public decimal masuk { get; set; }
        public decimal keluar { get; set; }
        public string satuan { get; set; } = string.Empty;
        public string? keterangan { get; set; }
        public string? batch { get; set; }
        public DateTime? tanggal_produksi { get; set; }
        public DateTime createdate { get; set; }
        public DateTime updatedate { get; set; }
    }

}