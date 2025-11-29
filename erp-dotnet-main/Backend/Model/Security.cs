using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ERPMono.Model
{
    public class DashboardAttribute
    {
        public int id { get; set; }
        public string nama { get; set; }
        public int order { get; set; }
        public List<DashboardAkses> akses { get; set; }
    }

    public class DashboardAkses
    {
        public int id { get; set; }
        public int dashboard_attribute_id { get; set; }
        public int role { get; set; }
        public string RoleName { get; set; }
        public bool akses { get; set; }

    }

    public class MainMenu
    {
        public int id { get; set; }
        public string url { get; set; }
        public string nama { get; set; }
        public int order { get; set; }
        public string icon { get; set; }
        public List<MainAksesRole> akses { get; set; }
        public List<Submenu> submenu { get; set; }


    }


    public class MainAksesRole
    {
        public int Id { get; set; }
        public int id_menu { get; set; }
        public int role { get; set; }
        public string RoleName { get; set; }

        public bool akses { get; set; }
    }

    public class DashboardAndMenu
    {
        public Dictionary<string, List<DashboardAttribute>> Dashboard { get; set; }
        public Dictionary<string, List<MainMenu>> MainMenu { get; set; }
    }

    public class MainAndSubmenuAkses
    {
        public List<MainAksesRoleByUser> main_menu { get; set; }
        public List<SubmenuRoleByUser> sub_menu { get; set; }
    }
    public class MainAksesRoleByUser
    {
        public int id { get; set; }
        public int id_menu { get; set; }
        public string nama_menu { get; set; }
        public bool akses { get; set; }
    }
    public class SubmenuRoleByUser
    {
        public int id { get; set; }
        public int id_submenu { get; set; }
        public string nama_submenu { get; set; }

        public int akses { get; set; }
    }





    public class Submenu
    {
        public int id { get; set; }
        public string nama { get; set; }
        public string url { get; set; }
        public int id_menu { get; set; }
        public int order { get; set; }
        public string icon { get; set; }


        // Navigasi ke SubmenuRole
        public List<SubmenuRole> SubmenuRoles { get; set; }
        public List<SubmenuAttribute> attributes { get; set; }

    }

    public class SubmenuRole
    {
        public int id { get; set; }
        public int id_submenu { get; set; }
        public int role { get; set; }
        public int akses { get; set; }
        public string RoleName { get; set; }
    }
    public class SubmenuAttribute
    {
        public int id { get; set; } // ID, Primary Key
        public int id_submenu { get; set; } // ID Submenu yang terkait
        public string nama { get; set; } // Nama hak akses (misalnya: Create, Edit, Delete, dll.)
        public int order { get; set; } // Order yang terkait dengan hak akses tertentu
    }



    public class UpdateDashboardAkses
{
    public int id { get; set; }
    public bool akses { get; set; }
}

    public class UpdateMainmenuAkses
    {
        public int id { get; set; }
        public bool akses { get; set; }
    }

    public class UpdateSubmenuAkses
    {
        public int id { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "invalid nilai")]
        public int akses { get; set; } // Nilai akses berupa bilangan bit (1, 2, 4, dst.)
    }

    public class UpdateAksesRequest
    {
        public List<UpdateDashboardAkses> dashboard_akses { get; set; }
        public List<UpdateMainmenuAkses> mainmenu_akses { get; set; }
        public List<UpdateSubmenuAkses> submenu_akses { get; set; }
    }


}
