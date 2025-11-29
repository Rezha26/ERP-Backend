using static ERPMono.Model.Menu;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace ERPMono.Repository
{
    public class MenuRepository
    {
        GeneralService general = new GeneralService();
        public IEnumerable<menuAccess> GetUserMenu(string user) //Mengambil data menu sesuai user
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    var usr = general.GetUserByToken(user);
                    string query = @"select menu menuName,route,sublink,akses access,icon,menuOrder from mMenu m inner join mRoleAccess a on m.id=a.menuId
                                inner join mRole r on a.roleId=r.id
                                inner join mUser u on r.id=u.roleid
                                where u.id=@userId
                                order by menuOrder";
                    conn.Open();
                    var list = conn.Query<menuAccess>(query,new {userId=usr.id});

                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public IEnumerable<menu> GetMenu() //Mengambil semua data menu
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"select id, menu menuName,route,isAkses,isCreate,isSpecialAction,menuOrder from mMenu m
                                order by menuOrder";
                    conn.Open();
                    var list = conn.Query<menu>(query);

                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
