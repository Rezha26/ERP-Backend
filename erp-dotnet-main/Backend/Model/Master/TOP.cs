using System.ComponentModel.DataAnnotations;

namespace ERPMono.Model.Master
{
    public class MasterTOP
    {
        public int id { get; set; } // SERIAL PRIMARY KEY

        public string term_of_payment { get; set; }

        public int jangka_waktu { get; set; } 

        [RegularExpression("^(Hari|Minggu|Bulan)$", ErrorMessage = "Satuan hanya boleh bernilai Hari, Minggu, atau Bulan.")]
        public string satuan { get; set; } 
    }

    public class CreateMasterTOPDto
    {
        [Required(ErrorMessage = "Term of Payment tidak boleh kosong.")]
        [StringLength(100, ErrorMessage = "Term of Payment maksimal 100 karakter.")]
        public string term_of_payment { get; set; } // VARCHAR(100) NOT NULL

        [Required(ErrorMessage = "Jangka Waktu tidak boleh kosong.")]
        public int jangka_waktu { get; set; } 

        [Required(ErrorMessage = "Satuan tidak boleh kosong.")]
        [RegularExpression("^(Hari|Minggu|Bulan)$", ErrorMessage = "Satuan hanya boleh bernilai Hari, Minggu, atau Bulan.")]
        public string satuan { get; set; } 
    }
}
