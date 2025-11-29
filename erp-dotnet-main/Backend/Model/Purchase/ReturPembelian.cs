using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model.Purchase
{
    public class ReturPembelian
    {
        public int id { get; set; } 
        public string no_rp {get; set;}
        public string no_po { get; set; }
        public string no_gr { get; set; }
        public int idCabang { get; set; }
        public int idSupplier { get; set; }
        public string kode_request { get; set; }
        public DateTime tanggal { get; set; }
        public string keterangan { get; set; }
        public List<ReturPembelianItem> ItemDetails { get; set; }= new List<ReturPembelianItem>();
        // public List<ReturPembelianItem> ItemDetails { get; set; }

    }

    public class CreateReturPembelian
    {
        public string no_rp {get; set;}
        public string no_po { get; set; }
        public string no_gr { get; set; }
        public int idCabang { get; set; }
        public int idSupplier { get; set; }
        public string kode_request { get; set; }
        public DateTime tanggal { get; set; }
        public string keterangan { get; set; }
        public List<ReturPembelianItem> ItemDetails { get; set; }
    }
    public class ReturPembelianFilterRequest
    {
        [DefaultValue("")]
        public string SearchTerm { get; set; } = ""; // Kata kunci pencarian
        [DefaultValue(null)]
        public DateTime? Tanggal { get; set; } = null; // Filter ID cabang
        [DefaultValue(null)]
        public int? CabangId { get; set; } = null; // Filter ID cabang
        [DefaultValue(null)]
        public int? SupplierId { get; set; } = null; // Filter ID cabang
        [DefaultValue(null)]
        public int PageNumber { get; set; } = 1; // Nomor halaman
        [DefaultValue(10)]
        public int PageSize { get; set; } = 10; // Jumlah data per halaman
    }
}