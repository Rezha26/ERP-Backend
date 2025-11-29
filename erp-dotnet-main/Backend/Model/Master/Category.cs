using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Model.Master
{
    public class MasterCategory
    {
        public int id { get; set; }
        public string kategori { get; set; }
    }

    public class CreateMasterCategoryDTO{
        
        public string kategori { get; set; }

    }
}