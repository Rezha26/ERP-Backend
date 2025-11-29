using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;


namespace ERPMono.Model
{
    public class Supplierh
    {

        public int id  { get; set; }
        public string kd_supplier  { get; set; }
        public string nama_supplier   { get; set; }
        public string kontak_person    { get; set; }
        public string nama_penagihan     { get; set; }
        public string telp_supplier      { get; set; }
        public string fax_supplier      { get; set; }
        public string email_supplier       { get; set; }
        public string npwp        { get; set; }
        public string jenis_produk         { get; set; }
        public string alamat          { get; set; }
        public string keterangan          { get; set; }
       public bool isAktif { get; set; }
        public DateTime createddate { get; set; }
        public int createdby { get; set; }
        public DateTime updateddate { get; set; }
        public int updatedby { get; set; }

        public List<MsSupplierd> MsSupplierdList { get; set; }

    }
    public class MsSupplierd
    {
        // public int id  { get; set; }

        public string kd_supplier { get; set; }
        public string kd_barang { get; set; }
        public string nama_barang { get; set; }
        public int qty_minimal { get; set; }
        public int qty_maksimal { get; set; }
        public string satuan { get; set; }
        public decimal harga_beli_netto { get; set; }
        public DateTime createddate { get; set; }
        public int createdby { get; set; }
        public DateTime updateddate { get; set; }
        public int updatedby { get; set; }
    }

    public class CreateMsSupplierhRequest
    {

        [Required]
        [StringLength(15, ErrorMessage = "kode supplier tidak boleh lebih dari 15 karakter.")]
        public string kd_supplier  { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Nama supplier tidak boleh lebih dari 100 karakter.")]
        public string nama_supplier   { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Kontak Person tidak boleh lebih dari 20 karakter.")]
        public string kontak_person    { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Nama Penagihan tidak boleh lebih dari 50 karakter.")]
        public string nama_penagihan     { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Telp tidak boleh lebih dari 20 karakter.")]
        public string telp_supplier      { get; set; }
        public string fax_supplier      { get; set; }
        public string email_supplier       { get; set; }
        public string npwp        { get; set; }
        public string jenis_produk         { get; set; }
        public string alamat          { get; set; }
        public string keterangan          { get; set; }
        public bool isAktif           { get; set; }
        // public DateTime createdDate { get; set; }
        // public int createdBy { get; set; }
        // public DateTime updateDate { get; set; }
        // public int updateBy { get; set; }

    }

    public class UpdateMsSupplierhRequest
    {
        [Required]
        [StringLength(15, ErrorMessage = "kode supplier tidak boleh lebih dari 15 karakter.")]
        public string kd_supplier  { get; set; }
        public string nama_supplier   { get; set; }
        public string kontak_person    { get; set; }
        public string nama_penagihan     { get; set; }
        [Required]
        [StringLength(20, ErrorMessage = "Telp tidak boleh lebih dari 20 karakter.")]
        public string telp_supplier      { get; set; }
        public string fax_supplier      { get; set; }
        public string email_supplier       { get; set; }
        public string npwp        { get; set; }
        public string jenis_produk         { get; set; }
        public string alamat          { get; set; }
        public string keterangan          { get; set; }

        public bool isAktif           { get; set; }

    }


    public class CreateMsSupplierdDto
    {
        // public string kd_supplier { get; set; }
        // public long id  { get; set; }


        [Required]
        [StringLength(15, ErrorMessage = "kode barang tidak boleh lebih dari 15 karakter.")]
        public string kd_barang { get; set; }

        [Required]
        [Range(0, 999999999999999, ErrorMessage = "Qty minimal harus berada dalam rentang yang valid.")]
        public decimal qty_minimal { get; set; }

        [Required]
        [Range(0, 999999999999999, ErrorMessage = "Qty maksimal harus berada dalam rentang yang valid.")]
        public decimal qty_maksimal { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Satuan tidak boleh lebih dari 50 karakter.")]
        public string satuan { get; set; }

        [Required]
        [Range(0, 9999999999999999.99, ErrorMessage = "Harga jual harus berada dalam rentang yang valid.")]
        public decimal harga_beli_netto { get; set; }
        // public DateTime createdDate { get; set; }
        // public string createdBy { get; set; }
        // public DateTime updateDate { get; set; }
        // public string updateBy { get; set; }


    }

     public class CreateSupplierRequest
        {
            public CreateMsSupplierhRequest MsSupplierh { get; set; }
            public List<CreateMsSupplierdDto> MsSupplierdList { get; set; }
        }

        public class SupplierhRequest
        {
            public string? SearchTerm { get; set; }
            public int PageNumber { get; set; }
            public int PageSize { get; set; }
            public bool? isAktif { get; set; }
        }




}