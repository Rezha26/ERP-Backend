using ERPMono.Model;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Dapper;
using System.Linq;

namespace ERPMono.Repository
{
    public class SecurityRepository
    {
        private readonly GeneralService _general;

        public SecurityRepository()
        {
            _general = new GeneralService();
        }

        public async Task<DashboardAndMenu> GetDashboardDataAsync()
        {
            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    string query = @"
                        SELECT * FROM dashboard_attribute;

                        SELECT da.*, mr.role AS RoleName
                        FROM dashboard_akses da
                        JOIN ms_role mr ON da.role = mr.id;

                        SELECT * FROM main_menu;

                        SELECT mar.*, mr.role AS RoleName
                        FROM main_akses_role mar
                        JOIN ms_role mr ON mar.role = mr.id;

                        SELECT * FROM submenu;
                        SELECT mar.*, mr.role AS RoleName
                        FROM submenu_role mar
                        JOIN ms_role mr ON mar.role = mr.id;

                        SELECT * FROM submenu_attribute;

                    ";
                    conn.Open();

                    using (var multi = await conn.QueryMultipleAsync(query))
                    {
                        // Membaca data dari database
                        var dashboardAttributes = await multi.ReadAsync<DashboardAttribute>();
                        var dashboardAkses = await multi.ReadAsync<DashboardAkses>();
                        var mainMenus = await multi.ReadAsync<MainMenu>();
                        var mainAksesRoles = await multi.ReadAsync<MainAksesRole>();
                        var submenus = await multi.ReadAsync<Submenu>();
                        var submenuRoles = await multi.ReadAsync<SubmenuRole>();
                        var submenuAttributes = await multi.ReadAsync<SubmenuAttribute>();

                        // Tambahkan akses ke dashboardAttributes
                        foreach (var attribute in dashboardAttributes)
                        {
                            attribute.akses = dashboardAkses
                                .Where(a => a.dashboard_attribute_id == attribute.id)
                                .ToList();
                        }

                        // Tambahkan submenuRoles ke submenus
                        foreach (var submenu in submenus)
                        {
                            submenu.SubmenuRoles = submenuRoles
                                .Where(sr => sr.id_submenu == submenu.id)
                                .ToList();
                        }

                        // Tambahkan submenuRoles ke submenus
                        foreach (var submenu in submenus)
                        {
                            submenu.attributes = submenuAttributes
                                .Where(sr => sr.id_submenu == submenu.id)
                                .ToList();
                        }

                        // Tambahkan akses role dan submenu ke mainMenus
                        foreach (var menu in mainMenus)
                        {
                            menu.akses = mainAksesRoles
                                .Where(ar => ar.id_menu == menu.id)
                                .ToList();

                            menu.submenu = submenus
                                .Where(s => s.id_menu == menu.id)
                                .ToList();
                        }

                        // Mengelompokkan dashboardAttributes berdasarkan nama
                        var groupedDashboard = dashboardAttributes
                            .GroupBy(d => d.nama)
                            .ToDictionary(g => g.Key, g => g.ToList());

                        // Mengelompokkan mainMenus berdasarkan nama
                        var groupedMainMenu = mainMenus
                            .GroupBy(m => m.nama)
                            .ToDictionary(g => g.Key, g => g.ToList());

                        // Gabungkan hasil ke dalam model DashboardAndMenu
                        var result = new DashboardAndMenu
                        {
                            Dashboard = groupedDashboard,
                            MainMenu = groupedMainMenu
                        };

                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error while retrieving dashboard and menu data: " + ex.Message, ex);
            }
        }
        public async Task UpdateAksesAsync(UpdateAksesRequest updateRequest)
        {
            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        // Loop untuk dashboard_akses
                        if (updateRequest.dashboard_akses?.Count > 0)
                        {
                            foreach (var dashboard in updateRequest.dashboard_akses)
                            {
                                string updateDashboardQuery = "UPDATE dashboard_akses SET akses = @akses WHERE id = @id";
                                Console.WriteLine($"Updating dashboard_akses - ID: {dashboard.id}, Akses: {dashboard.akses}");
                                var result = await conn.ExecuteAsync(updateDashboardQuery, new { id = dashboard.id, akses = dashboard.akses }, transaction);
                                if (result == 0)
                                {
                                    Console.WriteLine($"No rows affected for dashboard with ID: {dashboard.id}");
                                }
                            }
                        }

                        // Loop untuk mainmenu_akses
                        if (updateRequest.mainmenu_akses?.Count > 0)
                        {
                            foreach (var mainmenu in updateRequest.mainmenu_akses)
                            {
                                string updateMainMenuQuery = "UPDATE main_akses_role SET akses = @akses WHERE id = @id";
                                Console.WriteLine($"Updating mainmenu_akses - ID: {mainmenu.id}, Akses: {mainmenu.akses}");
                                var result = await conn.ExecuteAsync(updateMainMenuQuery, new { id = mainmenu.id, akses = mainmenu.akses }, transaction);
                                if (result == 0)
                                {
                                    Console.WriteLine($"No rows affected for mainmenu with ID: {mainmenu.id}");
                                }
                            }
                        }

                        // Loop untuk submenu_akses
                        if (updateRequest.submenu_akses?.Count > 0)
                        {
                            foreach (var submenu in updateRequest.submenu_akses)
                            {
                                string updateSubmenuQuery = "UPDATE submenu_role SET akses = @akses WHERE id = @id";
                                Console.WriteLine($"Updating submenu_akses - ID: {submenu.id}, Akses: {submenu.akses}");
                                var result = await conn.ExecuteAsync(updateSubmenuQuery, new { id = submenu.id, akses = submenu.akses }, transaction);
                                if (result == 0)
                                {
                                    Console.WriteLine($"No rows affected for submenu with ID: {submenu.id}");
                                }
                            }
                        }

                        // Commit transaksi jika semua query berhasil
                        transaction.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating akses data.", ex);
            }
        }

        public async Task<MainAndSubmenuAkses> GetUserAksesByRole(int role)
{
    try
    {
        using (IDbConnection conn = _general.Connection)
        {
            conn.Open();

            // Query untuk main_akses_role tanpa join
            var mainAksesQuery = @"
                SELECT mar.*, mm.nama AS nama_menu
                FROM main_akses_role mar
                JOIN main_menu mm ON mar.id_menu = mm.id
                WHERE mar.role = @Role;
            ";
            var mainAkses = (await conn.QueryAsync<MainAksesRoleByUser>(mainAksesQuery, new { Role = role })).ToList();

            // Query untuk submenu_role tanpa join
           var submenuQuery = @"
                SELECT sr.*, s.nama AS nama_submenu
                FROM submenu_role sr
                JOIN submenu s ON sr.id_submenu = s.id
                WHERE sr.role = @Role;
            ";
            var submenuAkses = (await conn.QueryAsync<SubmenuRoleByUser>(submenuQuery, new { Role = role })).ToList();

            // Menyusun hasil dalam objek MainAndSubmenuAkses
            var result = new MainAndSubmenuAkses
            {
                main_menu = mainAkses,
                sub_menu = submenuAkses
            };

            return result;
        }
    }
    catch (Exception ex)
    {
        throw new Exception("Error fetching akses data.", ex);
    }
}



























    }
}
