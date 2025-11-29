using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model.Master
{
    public class Work
    {
        public int id { get; set; }
        public string jenis_pekerjaan{ get; set;}
        
    }

    public class WorkDto
    {
        // public int id { get; set; }

        [StringLength(200, ErrorMessage = "Tidak Boleh Melebihi 200 Karakter.")]
        public string jenis_pekerjaan { get; set; }
    }

}