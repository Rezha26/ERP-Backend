using System;
using System.Collections.Generic;

namespace ERPMono.Model
{
    public class Role
    {
        public int id { get; set; }
        public string roleName { get; set; }
        public string RoleName { get; internal set; }

        public List<RoleAccess> roleAccess { get; set; }
    }

    public class RoleAccess
    {
        public int id { get; set; }
        public int roleId { get; set; }
        public int menuId { get; set; }
        public int akses { get; set; }
    }

    public class MasterRole
    {
        public int id { get; set; }
        public string role { get; set; }
    }
}
