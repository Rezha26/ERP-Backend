using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model.Purchase
{
    public class InvoiceDP
    {

        public int Id { get; set; }
        public string no_invoice_dp { get; set; } // no_invoice_dp
        public string no_po { get; set; } // no_po
        public string supplier { get; set; }
        public int top_id { get; set; } // top_id
        public decimal dp { get; set; } // dp
        public string cabang { get; set; } // cabang_id
        public DateTime tanggal { get; set; } // tanggal
        public string tipe { get; set; }
        public string no_faktur { get; set; } // no_faktur
        public DateTime jatuh_tempo { get; set; } // jatuh_tempo
        public int vat { get; set; }
        public string keterangan { get; set; }
        public int created_by {get;}
        public int updated_by {get;}
    }

    public class InvoiceDPDTO
    {

          public string no_invoice_dp { get; set; } // no_invoice_dp
        public string no_po { get; set; } // no_po
        public string supplier { get; set; }
        public int top_id { get; set; } // top_id
        public decimal dp { get; set; } // dp
        public string cabang { get; set; } // cabang_id
        public DateTime tanggal { get; set; } // tanggal
        public string tipe { get; set; }
        public string no_faktur { get; set; } // no_faktur
        public DateTime jatuh_tempo { get; set; } // jatuh_tempo
        public int vat { get; set; }
        public string keterangan { get; set; }
        public int created_by = 1;
        public int updated_by = 1;
    }

    public class InvoiceDPFilterDto
    {
        public DateTime? Tanggal { get; set; } // Tanggal awal
        public string Cabang { get; set; }       // Nama cabang
        public string Supplier { get; set; }     // Nama supplier
    }

}
