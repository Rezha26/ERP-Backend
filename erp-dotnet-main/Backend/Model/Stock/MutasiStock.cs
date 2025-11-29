using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;
namespace ERPMono.Model.Stock
{
    public class TMutasiStockH
    {
        public int id { get; set; }
        public string kd_mutasi { get; set; }
        public string status { get; set; }
        public DateTime tanggal { get; set; }
        public int id_mr { get; set; }
        public string cabang { get; set; }
        public int id_gudang_asal { get; set; }
        public int id_gudang_tujuan { get; set; }
        public string keterangan { get; set; }
        public string? keterangan_revisi { get; set; }
        public int? unpostingby { get; set; }
        public DateTime? unpostingdate { get; set; }
        public DateTime? createdate { get; set; }
        public DateTime? updatedate { get; set; }
        public int? createby { get; set; }
        public int? updateby { get; set; }
        public List<TMutasiStockD> items { get; set; } = new List<TMutasiStockD>();

    }
    public class TMutasiStockD
    {
        public int id { get; set; }
        public int id_mutasih { get; set; }
        public string? kd_proses { get; set; }
        public int id_barang { get; set; }
        public string batch { get; set; } = string.Empty;
        public decimal qty { get; set; }
        public string? satuan { get; set; }
        public DateTime? createdate { get; set; }
        public DateTime? updatedate { get; set; }
        public int? createby { get; set; }
        public int? updateby { get; set; }
    }



    public class TMutasiStockHCreate
    {

        [RegularExpression("^(Open|Selesai|Belum Posting)$", ErrorMessage = "Masukan Status yang sesuai.")]
        [MaxLength(100, ErrorMessage = "status tidak boleh lebih dari 100 karakter.")]
        public string? status { get; set; }

        [Required(ErrorMessage = "tanggal wajib diisi.")]
        public DateTime tanggal { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id mr asal harus lebih dari 0.")]
        public int? id_mr { get; set; }

        [Required]
        [MaxLength(100, ErrorMessage = "cabang tidak boleh lebih dari 100 karakter.")]
        public string? cabang { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id Gudang asal harus lebih dari 0.")]
        public int? id_gudang_asal { get; set; }


        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id Gudang tujuan harus lebih dari 0.")]
        public int? id_gudang_tujuan { get; set; }

        public string? keterangan { get; set; }

        public string? keterangan_revisi { get; set; }

        // public int? revisedby { get; set; }

        [Required(ErrorMessage = "items wajib diisi.")]
        public List<TMutasiStockDCreate> items { get; set; } = new List<TMutasiStockDCreate>();
    }

    public class TMutasiStockDCreate
    {

        [Required]
        [MaxLength(20, ErrorMessage = "kd_proses tidak boleh lebih dari 20 karakter.")]
        public string? kd_proses { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Id barang tujuan harus lebih dari 0.")]
        public int id_barang { get; set; }

        [Required(ErrorMessage = "batch wajib diisi.")]
        [MaxLength(50, ErrorMessage = "batch tidak boleh lebih dari 50 karakter.")]
        public string batch { get; set; } = string.Empty;
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Id Gudang tujuan harus lebih dari 0.")]
        public decimal qty { get; set; }

        [Required]
        [RegularExpression("^(kg|hg|dag|g|dg|cg|mg|ton|ons)$", ErrorMessage = "Masukan Status yang sesuai kg, hg, dag, g, dg, cg, mg, ton, ons")]
        public string? satuan { get; set; }
    }

    public class TMutasiStockHCreateRevisi
    {

        [Required]
        [MaxLength(255, ErrorMessage = "kd_proses tidak boleh lebih dari 255 karakter.")]
        public string keterangan_revisi { get; set; }

    }



    public class FilterMutationStock
    {
        public FilterMutationStock()
        {
            PageNumber = 1; // Default PageNumber
            PageSize = 20;  // Default PageSize
        }

        public string? searchTerm { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public DateTime? Tanggal { get; set; }
        public int? GudangAsal { get; set; }
        public int? GudangTujuan { get; set; }
        public string? Status { get; set; }
    }




}