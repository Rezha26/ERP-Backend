using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;


namespace ERPMono.Model.Purchase
{
    public class PurchaseOrderItems
{
    public int id { get; set; } 
    public string kd_pr { get; set; }
    public string kd_po { get; set; } 
    public string kd_barang { get; set; } 
    public string nama_barang { get;set;}
    public decimal qty_po { get; set; } 
    public decimal qty_pr { get; set; } 
    public decimal qty_gr { get; set; } 
    public decimal qty_outstanding { get; set; } 
    public string satuan { get; set; } 
    public decimal harga { get; set; } 
    public decimal total { get; set; } 
    public string status { get; set; }  
    public string vat { get; set; } 
    public int urutan { get; set; } 
    // public int updateby { get; set; }
    // public int createby { get; set; } 
    // public DateTime createdate { get; set; } 
    // public DateTime updatedate { get; set; } 
}
    public class PurchaseOrderItemsCreate
{
    // public int id { get; set; } 
    public string kd_pr { get; set; }
    public string kd_po { get; set; } 
    public string kd_barang { get; set; } 
    public string nama_barang { get;set;}
    public decimal qty_po { get; set; } 
    public decimal qty_pr { get; set; } 
    public decimal qty_gr { get; set; } 
    public decimal qty_outstanding { get; set; } 
    public string satuan { get; set; } 
    public decimal harga { get; set; } 
    public decimal total { get; set; } 
    public string status { get; set; }  
    public string vat { get; set; } 
    public int urutan { get; set; } 
    // public int updateby { get; set; }
    // public int createby { get; set; } 
    // public DateTime createdate { get; set; } 
    // public DateTime updatedate { get; set; } 
}

    public class PurchaseOrderItemsDto
{

    public string kd_barang { get; set; } 
    public string nama_barang { get;set;}
    public decimal qty_po { get; set; } 
    public string satuan { get; set; } 
    public decimal harga { get; set; } 
    public decimal total { get; set; } 
    public string vat { get; set; } 
}
}
