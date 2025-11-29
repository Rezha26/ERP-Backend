using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model.Master
{
    public class Branch
    {
        public int id {get; set;}
        public string cabang {get; set;}
        public string nama {get; set;}
        public string alamat {get; set;}
    }

    public class CreateBranchDto
    {

        public int id {get; set;} 

        [StringLength(200, ErrorMessage = "Tidak Boleh Melebihi 200 Karakter.")]
        public string cabang {get; set;}

        [StringLength(200, ErrorMessage = "Tidak Boleh Melebihi 200 Karakter.")]
        public string nama {get; set;}
        public string alamat {get; set;}
    }

    public class UpdateBranchDto
    {
        [StringLength(200, ErrorMessage = "Tidak Boleh Melebihi 200 Karakter.")]
        public string cabang {get; set;}

        [StringLength(200, ErrorMessage = "Tidak Boleh Melebihi 200 Karakter.")]
        public string nama {get; set;}
        public string alamat {get; set;}
    }
}