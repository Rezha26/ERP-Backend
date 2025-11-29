using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
namespace ERPMono.Model.Stock
{
    public class TStockOpnameH
    {
        public int id { get; set; }
        public string kd_opname { get; set; }
        public string cabang { get; set; }
        public string status { get; set; }
        public int id_gudang { get; set; }
        public string jenis_barang { get; set; }
        public DateTime? tanggal { get; set; }
        public DateTime? tanggal_opname { get; set; }
        public string keterangan { get; set; }
        public string keterangan_revisi { get; set; }
        public DateTime? createdate { get; set; }
        public int? createby { get; set; }
        public DateTime? updated_at { get; set; }
        public int? updateby { get; set; }

        public List<TStockOpnameD> items { get; set; } = new List<TStockOpnameD>();
    }

    public class TStockOpnameD
    {
        public int id { get; set; }
        public int id_opnameh { get; set; }
        public string kd_barang { get; set; }
        public string batch { get; set; }
        public float qty_fisik { get; set; }
        public string satuan { get; set; }
        public string keterangan { get; set; }
        public DateTime? createdate { get; set; }
        public int? createby { get; set; }
        public DateTime? updated_at { get; set; }
        public int? updateby { get; set; }
    }
    public class TStockOpnameHCreate
    {
        public string cabang { get; set; }
        [Required]
        [RegularExpression("^(Open|Proses|Selesai|Revisi|Cancel)$", ErrorMessage = "Masukan Status yang sesuai.")]
        public string status { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id Gudang harus lebih dari 0.")]
        public int id_gudang { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "jenis barang tidak boleh lebih dari 50 karakter.")]
        public string jenis_barang { get; set; }
        public DateTime? tanggal { get; set; }
        public DateTime? tanggal_opname { get; set; }
        public string keterangan { get; set; }
        public string keterangan_revisi { get; set; }
        public List<TStockOpnameDCreate> items { get; set; } = new List<TStockOpnameDCreate>();

    }

    public class TStockOpnameHCreateRevisi
    {
        [Required]
        public string keterangan_revisi { get; set; }
    }

    public class TStockOpnameDCreate
    {
        [Required]
        [MaxLength(20, ErrorMessage = "kd_barang tidak boleh lebih dari 20 karakter.")]
        public string kd_barang { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "batch tidak boleh lebih dari 50 karakter.")]
        public string batch { get; set; }
        [Required]
        public float qty_fisik { get; set; }
        [Required]
        [RegularExpression("^(kg|ons|g|liter|ml)$", ErrorMessage = "Masukan stauan yang sesuai kg,ons,g,liter,ml.")]
        public string satuan { get; set; }
        public string keterangan { get; set; }
    }


















    public class GetAllStockOpnameRequest
    {
        public string SearchTerm { get; set; } = string.Empty;
        public DateTime? Tanggal { get; set; }
        public int? GudangAsal { get; set; }
        public string Cabang { get; set; }
        public string JenisBarang { get; set; }
        public string Status { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }


}