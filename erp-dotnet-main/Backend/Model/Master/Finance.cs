using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace ERPMono.Model.Master
{
    public class MasterFinance
    {
        public int id { get; set; }
        public string kd_keuangan { get; set; }
        public string nama { get; set; }
        public string jenis_transaksi { get; set; }
        public string kategori { get; set; }
        public bool isLabaRugi { get; set; }

    }

    public class CreateMasterFinanceDTO{

        [Required(ErrorMessage = "Kode Keuangan tidak boleh kosong.")]
        [StringLength(10, ErrorMessage = "Kode Keuangan maksimal 10 karakter.")]
        public string kd_keuangan { get; set; }

        [StringLength(150, ErrorMessage = "Nama maksimal 150 karakter.")]
        public string nama { get; set; }
        public string jenis_transaksi { get; set; }
        public string kategori {get; set; }
        public bool isLabaRugi { get; set; }
    }
}