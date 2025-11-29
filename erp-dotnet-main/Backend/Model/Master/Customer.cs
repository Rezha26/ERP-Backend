using System;
using System.ComponentModel.DataAnnotations;


namespace ERPMono.Model.Master
{
    public class MasterCustomer
    {
        public int id { get; set; }
        public string kd_customer { get; set; }
        public string nama_customer { get; set; }
        public string kontak_person { get; set; }
        public string nama_penagihan { get; set; }
        public string telp_customer { get; set; }
        public string fax_customer { get; set; }
        public string email_customer { get; set; }
        public string alamat_customer { get; set; }
        public Boolean isAktif { get; set; }
        public string keterangan { get; set; }
        public DateTime createdDate { get; set; }
        public long createdBy { get; set; }
        public DateTime updatedDate { get; set; }
        public long updatedBy { get; set; }
    }

    public class CreateMasterCustomerDTO
    {
        [Required]
        [StringLength(15, ErrorMessage = "KD Customer tidak boleh lebih dari 15 karakter.")]
        public string? kd_customer { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Nama Customer tidak boleh lebih dari 100 karakter.")]
        public string? nama_customer { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Kontak Person tidak boleh lebih dari 20 karakter.")]
        public string? kontak_person { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Nama Penagihan tidak boleh lebih dari 50 karakter.")]
        public string? nama_penagihan { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Telp Customer tidak boleh lebih dari 20 karakter.")]
        public string? telp_customer { get; set; }

        [Required]
        [StringLength(20, ErrorMessage = "Fax Customer tidak boleh lebih dari 20 karakter.")]
        public string? fax_customer { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Alamat Email tidak valid.")]
        [StringLength(50, ErrorMessage = "Email Customer tidak boleh lebih dari 50 karakter.")]
        public string? email_customer { get; set; }

        [Required]
        [StringLength(200, ErrorMessage = "Alamat Customer tidak boleh lebih dari 200 karakter.")]
        public string? alamat_customer { get; set; }

        [Required]
        public Boolean isAktif { get; set; } 

        public string? keterangan { get; set; }


    }

    public class MsCustomerFilterDto
    {
        public string? searchTerm {get; set; }
        public Boolean? isAktif { get; set; } 
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}