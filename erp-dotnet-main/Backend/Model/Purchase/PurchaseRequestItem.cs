using System;
using System.ComponentModel.DataAnnotations;

namespace ERPMono.Model
{
    public class PurchaseRequestItem
    {
        public int id { get; set; } // id

        [Required]
        public int purchase_request_id { get; set; } // purchase_request_id

        [Required]
        public int item_id { get; set; } // item_id

        [Required]
        public float qty_pr { get; set; } // qty

        public float? qty_po { get; set; } // qty_po
        public float? qty_gr { get; set; } // qty_gr
        public float? qty_outstanding { get; set; } // qty_outstanding

        [StringLength(10, ErrorMessage = "satuan tidak boleh lebih dari 10 karakter.")]
        public string satuan { get; set; } // satuan

        public DateTime? tanggal_target { get; set; } // tanggal_target

        [StringLength(10, ErrorMessage = "status tidak boleh lebih dari 10 karakter.")]
        public string status { get; set; } // status

        public string keterangan_revisi { get; set; } // keterangan_revisi

        [Required]
        public DateTime created_at { get; set; } = DateTime.UtcNow; // created_at

        [Required]
        public DateTime updated_at { get; set; } = DateTime.UtcNow; // updated_at
    }

    public class PurchaseRequestItemCreate
{
    public int? id { get; set; } // id

    public int purchase_request_id { get; set; } // purchase_request_id

    [Required(ErrorMessage = "Item Id tidak boleh kosong.")]
    public int item_id { get; set; } // item_id

    [Required(ErrorMessage = "Qty tidak boleh kosong.")]
    public float qty_pr { get; set; } // qty

    public float? qty_po { get; set; } // qty_po
    public float? qty_gr { get; set; } // qty_gr
    public float? qty_outstanding { get; set; } // qty_outstanding

    [StringLength(10, ErrorMessage = "satuan tidak boleh lebih dari 10 karakter.")]
    public string satuan { get; set; } // satuan

    public DateTime? tanggal_target { get; set; } // tanggal_target

    [StringLength(10, ErrorMessage = "status tidak boleh lebih dari 10 karakter.")]
    public string status { get; set; } // status

    [StringLength(int.MaxValue, ErrorMessage = "Keterangan Revisi tidak boleh lebih dari ukuran maksimal teks.")]
    public string keterangan_revisi { get; set; } // keterangan_revisi
}

}
