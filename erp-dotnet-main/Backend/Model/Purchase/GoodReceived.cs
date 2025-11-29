using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.TagHelpers;

namespace ERPMono.Model
{
    public class TGoodReceivedH
    {
        public int id { get; set; }
        public string kd_gr { get; set; }
        public DateTime tanggal { get; set; }
        public int id_po { get; set; }
        public string no_sj { get; set; }
        public string cabang { get; set; }
        public int id_gudang { get; set; }
        public string keterangan { get; set; }
        public int createby { get; set; }
        public string status { get; set; }
        public DateTime createdate { get; set; }
        public DateTime updatedate { get; set; }
        public int updateby { get; set; }
        public List<TGoodReceivedD> items { get; set; } = new List<TGoodReceivedD>();

    }
    public class TGoodReceivedD
    {
        public int id { get; set; }
        public int id_grh { get; set; }
        public int id_barang { get; set; }
        public string batch { get; set; }
        public decimal qty_gr { get; set; }
        public decimal qty_po { get; set; }
        public string satuan { get; set; }
        public int id_gudang { get; set; }
        public DateTime expired { get; set; }
        public int createby { get; set; }
        public DateTime createdate { get; set; }
        public DateTime updatedate { get; set; }
        public int updateby { get; set; }
    }

    public class TGoodReceivedHCreateDTO
    {

        [Required]
        public DateTime tanggal { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id PO harus lebih dari 0.")]
        public int id_po { get; set; }
        [Required]
        [MaxLength(50, ErrorMessage = "kode proses tidak boleh lebih dari 50 karakter.")]
        public string no_sj { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "kode proses tidak boleh lebih dari 100 karakter.")]
        public string cabang { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id Gudang harus lebih dari 0.")]
        public int id_gudang { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "kode proses tidak boleh lebih dari 100 karakter.")]
        public string keterangan { get; set; }
        [Required]
        [RegularExpression("^(Open|Selesai|Belum Posting)$", ErrorMessage = "Masukan Status yang sesuai.")]
        public string status { get; set; }
        [Required]
        public List<TGoodReceivedDCreateDTO> items { get; set; } = new List<TGoodReceivedDCreateDTO>();
    }


    public class TGoodReceivedDCreateDTO
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id Gudang harus lebih dari 0.")]
        public int id_barang { get; set; }

        [Required]
        [MaxLength(50, ErrorMessage = "batch tidak boleh lebih dari 50 karakter.")]
        public string batch { get; set; }
        [Required]
        public decimal qty_gr { get; set; }
        [Required]
        public decimal qty_po { get; set; }
        [Required]
        [RegularExpression("^(kg|ons|g|liter|ml)$", ErrorMessage = "Masukan stauan yang sesuai kg,ons,g,liter,ml.")]
        public string satuan { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id Gudang harus lebih dari 0.")]
        public int id_gudang { get; set; }
        [Required]
        public DateTime expired { get; set; }
    }
































    public class GoodReceived
    {
        public int id { get; set; }
        public string no_gr { get; set; }
        public string no_po { get; set; }
        public string cabang { get; set; }
        public string keterangan { get; set; }
        public DateTime tanggal { get; set; }
        public string no_surat_jalan { get; set; }
        public string gudang { get; set; }
        public int created_by {get;}
        public int updated_by {get;}
        public List<DetailItems> Barang { get; set; } = new List<DetailItems>();
    }



    public class DetailItems
    {
        public int id { get; set; }
        public int purchase_request { get; set; }
        public int id_grh { get; set; }
        public int item_id { get; set; }
        public string batch { get; set; }
        public float qty_po { get; set; }

        public float qty_gr { get; set; }

        public string satuan { get; set; }
        public string gudang { get; set; }
        public DateTime tgl_expired { get; set; }


        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }

        public DetailItems()
        {
            // // Nilai default untuk properti
            // IsGoodReceived = true;
            // IsPurchaseOrder = false;
            // IsPurchaseRequest = false;
            created_at = DateTime.Now;
            updated_at = DateTime.Now;
        }
    }

    public class GoodReceivedDTO
    {
        // public int id { get; set; }
        public string no_gr { get; set; }
        public string no_po { get; set; }
        public string cabang { get; set; }
        public string keterangan { get; set; }
        public DateTime tanggal { get; set; }
        public string no_surat_jalan { get; set; }
        public string gudang { get; set; }
        public int created_by = 1;
        public int updated_by = 1;

        public List<DetailItems> Barang { get; set; } = new List<DetailItems>();
    }

    public class DetailItemsDTO
    {
        public int purchase_request { get; set; }
        public int item_id { get; set; }
        public string batch { get; set; }
        public float qty_po { get; set; }
        public float qty_gr { get; set; }
        public string satuan { get; set; }
        public string gudang { get; set; }
        public DateTime tgl_expired { get; set; }


        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }

        public DetailItemsDTO()
        {
            // Nilai default untuk properti
            // IsGoodReceived = true;
            // IsPurchaseOrder = false;
            // IsPurchaseRequest = false;
            created_at = DateTime.Now;
            updated_at = DateTime.Now;
        }
    }

    public class GRFilterDto
    {
        public GRFilterDto()
        {
            PageNumber = 1; // Default PageNumber
            PageSize = 20;  // Default PageSize
        }

        public string? searchTerm { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public DateTime? Tanggal { get; set; }
        public string? Cabang { get; set; }     // Nama cabang
        public int? Gudang { get; set; }     // Nama supplier
    }



}