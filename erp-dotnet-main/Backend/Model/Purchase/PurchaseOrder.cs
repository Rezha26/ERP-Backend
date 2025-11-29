
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model.Purchase;


namespace ERPMono.Model.Purchase
{
    public class PurchaseOrder
{
    public int id { get; set; }
    public string kd_po { get; set; }  
    public DateTime tanggal { get; set; }
    public string kd_supplier { get; set; }
    public int id_top { get; set; }
    public decimal kurs_idr { get; set; }
    public string status { get; set; }
    public string cabang { get; set; }
    public DateTime eta { get; set; }
    public string mata_uang { get; set; }
    public string keterangan { get; set; }
    public string vat { get; set; }

    // public DateTime updatedate { get; set; }
    public List<PurchaseOrderItems> Details { get; set; } = new List<PurchaseOrderItems>();
}
    public class PurchaseOrderDto
{
    public string kd_po { get; set; }  
    public DateTime tanggal { get; set; }
    public int id_top { get; set; }
    public string cabang { get; set; }
    public DateTime eta { get; set; }
    public string keterangan { get; set; }
    public List<PurchaseOrderItemsDto> Details { get; set; }

}
    public class PurchaseOrderCreate
    {
        public string kd_po { get; set; }
        public DateTime tanggal { get; set; }
        public string kd_supplier { get; set; }
        public int id_top { get; set; }
        public decimal kurs_idr { get; set; }
        public string status { get; set; }
        public string cabang { get; set; }
        public DateTime eta { get; set; }
        public string mata_uang { get; set; }
        public string vat { get; set; }

        public string keterangan { get; set; }

        // public DateTime updatedate { get; set; }
    public List<PurchaseOrderItemsCreate> Details { get; set; } = new List<PurchaseOrderItemsCreate>();
    }
public class PurchaseOrderFilterRequest
    {
        [DefaultValue("")]
        public string SearchTerm { get; set; } = ""; // Kata kunci pencarian
        [DefaultValue(null)]
        public DateTime? Tanggal { get; set; } = null; // Filter ID cabang
        [DefaultValue(null)]
        public string Cabang { get; set; } = null; // Filter ID cabang
        [DefaultValue("")]
        public string Supplier { get; set; } = null; // Filter ID cabang
        [DefaultValue("")]
        public string Status { get; set; } = ""; // Filter status aktif/nonaktif
        [DefaultValue(1)]
        public int PageNumber { get; set; } = 1; // Nomor halaman
        [DefaultValue(10)]
        public int PageSize { get; set; } = 10; // Jumlah data per halaman
    }
    public class RejectOrderReason
    {
        public int id {get; set;}
        public string keretangan_reject {get; set;}
        public DateTime rejectdate {get; set;}
        // public int rejectedby {get; set;}
    }
}