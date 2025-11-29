using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model.Purchase
{
    public class PurchaseDetails
    {
    public int id { get; set; }
    public int purchase_request_id { get; set; }
    public int purchase_order_id { get; set; }
    public int retur_pembelian_id { get; set; }


    }
}