using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model.Purchase
{
    public class InvoicePembelian
    {
        public int id { get; set; }
        public string no_ip { get; set; }
        public string no_po { get; set; }
        public string supplier { get; set; }
        public int top_id { get; set; } // Term of Payment
        public decimal dp { get; set; }
        public DateTime tanggal { get; set; }
        public string no_gr { get; set; }
        public string no_faktur { get; set; }
        public DateTime jatuh_tempo { get; set; }
        public string cabang { get; set; }
        public string keterangan { get; set; }
        public int created_by {get;}
        public int updated_by {get;}

        public List<DetailIp> Barang { get; set; } = new List<DetailIp>();

    }

    public class InvoicePembelianDTO
    {
        public string no_ip { get; set; }
        public string no_po { get; set; }
        public string supplier { get; set; }
        public int top_id { get; set; } // Term of Payment
        public decimal dp { get; set; }
        public DateTime tanggal { get; set; }
        public string no_gr { get; set; }
        public string no_faktur { get; set; }
        public DateTime jatuh_tempo { get; set; }
        public string cabang { get; set; }
        public string keterangan { get; set; }
        public int created_by = 1;
        public int updated_by = 1;

        public List<DetailIp> Barang { get; set; } = new List<DetailIp>();

    }

    public class DetailIp
    {
        public int id { get; set; }
        public int id_ip { get; set; }
        public int item_id { get; set; }
        public decimal qty_ip { get; set; }
        public string satuan { get; set; }
        public decimal harga { get; set; }
        public decimal total { get; set; }
        public decimal subtotal { get; set; }
        // public decimal VatPercentage { get; set; } 
        public decimal vat { get; set; }
        public decimal grand_total { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

    }

    public class InvoicePembelianFilterDto
    {
        public DateTime? Tanggal { get; set; } // Tanggal awal
        public string Cabang { get; set; }       // Nama cabang
        public string Supplier { get; set; }     // Nama supplier
    }



}
