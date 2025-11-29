using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace ERPMono.Model
{
    public class PurchaseRequest
    {
        public int id { get; set; }
        public string kode_request { get; set; }
        public string status { get; set; }
        public DateTime tanggal { get; set; }
        public int request_by { get; set; }
        public int cabang_id { get; set; }
        public string keterangan { get; set; }

        public int? handled_by { get; set; }
        public string? keterangan_rejected { get; set; }

        public DateTime created_at { get; set; }

        public DateTime updated_at { get; set; }

        public List<PurchaseRequestItem> items { get; set; }

    }
    public class PurchaseRequestCreate
    {

        [Required(ErrorMessage = "Status tidak boleh kosong.")]
        [StringLength(50, ErrorMessage = "Status tidak boleh lebih dari 50 karakter.")]
        public string status { get; set; }

        [Required(ErrorMessage = "Tanggal tidak boleh kosong.")]
        public DateTime tanggal { get; set; }

        [Required(ErrorMessage = "id cabang tidak boleh kosong")]
        public int cabang_id { get; set; }


        [StringLength(255, ErrorMessage = "Keterangan tidak boleh lebih dari 255 karakter.")]
        public string keterangan { get; set; }
    }
}
