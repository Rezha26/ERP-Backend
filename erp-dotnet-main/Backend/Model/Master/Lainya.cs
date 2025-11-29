using System;
using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
            public class Lainya
        {
            public int id { get; set; }
            public string kode { get; set; }
            public string jenis { get; set; }
            public string nama { get; set; }
            public int urutan { get; set; }
            public DateTime CreateDate { get; set; }
        }
}

