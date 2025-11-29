using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model.Purchase
{
    public class ReturPembelianItem
    {
        public int id { get; set; } 
        [Required]
        public int item_id { get; set; } 
        [Required]
        public int retur_pembelian_id {get;set;}
        public float qty_po { get; set; } 
        [Required]
        public float qty_rp { get; set; } 
        public float? qty_gr { get; set; } 
        public int batch { get; set; } 
        public float harga { get; set; } 
        public string satuan { get; set; } 
        public float total { get; set; } 
        public float subtotal { get; set; } 
        public float vat { get; set; } 
        public float vat_amount { get; set; }  
        public float grand_total { get; set; } 
        [Required]
        public DateTime created_at { get; set; } 
        [Required]
        public DateTime updated_at { get; set; } 
    }
        public class ReturPembelianItemCreate
    {
        public int id { get; set; } 
        [Required]
        public int item_id { get; set; } 
        [Required]
        public int retur_pembelian_id {get;set;}
        public float qty_po { get; set; } 
        [Required]
        public float qty_rp { get; set; } 
        public float? qty_gr { get; set; } 
        public int batch { get; set; } 
        public float harga { get; set; } 
        public string satuan { get; set; } 
        public float total { get; set; } 
        public float subtotal { get; set; } 
        public float vat { get; set; } 
        public float vat_amount { get; set; }  
        public float grand_total { get; set; } 
        [Required]
        public DateTime created_at { get; set; } 
        [Required]
        public DateTime updated_at { get; set; } 
    }
}