using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model;
using RestSharp;
using ERPMono.Services;
using ERPMono.Model;
using System.Diagnostics;
using System.IO;
using Microsoft.AspNetCore.WebUtilities;

namespace ERPMono.Repository
{
    public class RoleRepository
    {
        GeneralService general = new GeneralService();
        IDbTransaction trans = null;

        #region mRole
        public string AddRole(Role role,string user)//Membuat role baru
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    var usr = general.GetUserByToken(user);
                    conn.Open();
                    using (trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        string query = @"INSERT INTO mRole (roleName,createDate,createBy) VALUES (@roleName,getDate(),@createBy);SELECT SCOPE_IDENTITY();";
                        int roleId = conn.Query<int>(query, new {roleName=role.roleName, createBy =usr.id}, trans).FirstOrDefault();

                        query = @"INSERT INTO mRoleAccess(roleId,menuId,akses,createDate,createBy) VALUES(@roleId,@menuId,@akses,GETDATE(),@createBy)";
                        foreach (var item in role.roleAccess)
                        {   
                            conn.Execute(query, new { roleId,item.menuId,item.akses,createBy=usr.id }, trans);
                        }

                        trans.Commit();
                        conn.Close();
                    return "Success add role";
                    }
                    
                }
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw new Exception(ex.Message);
            }
        }  


        public string UpdateRole(Role role, string user)//Mengupdate role
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    var usr = general.GetUserByToken(user);
                    conn.Open();
                    using (trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {

                        string query = "DELETE FROM mRoleAccess WHERE roleId = @id";
                        conn.Execute(query, new { role.id }, trans);

                        query = @"UPDATE mRole SET roleName = @roleName WHERE id = @id;";
                        conn.Execute(query, new { role.id, roleName = role.roleName }, trans);

                        query = @"INSERT INTO mRoleAccess(roleId,menuId,akses,createDate,createBy) VALUES(@id,@menuId,@akses,GETDATE(),@createBy)";
                        foreach (var item in role.roleAccess)
                        {
                            conn.Execute(query, new { role.id, item.menuId, item.akses, createBy = usr.id }, trans);
                        }

                        trans.Commit();
                    }
                    conn.Close();
                    return "Success update role";
                }
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw new Exception(ex.Message);
            }
        }
        public IEnumerable<Role> getAllRole()//Mengambil semua role
        {
            using (IDbConnection conn = general.Connection)
            {
                conn.Open();
                string query = "SELECT * FROM mRole";
                var data = conn.Query<Role>(query).ToList();

                foreach (var item in data)
                {
                    item.roleAccess = new List<RoleAccess>();

                    var dataRoleAccess = conn.Query<RoleAccess>("SELECT * FROM mRoleAccess WHERE roleId = @id", new { item.id }).ToList();
                    foreach (var itemRoleAccess in dataRoleAccess)
                    {
                        item.roleAccess.Add(itemRoleAccess);

                    }
                }

                conn.Close();
                return data;
            }
        }
        public Role GetRoleById(int id)//Mengambil role sesuai id
        {
            using (IDbConnection conn = general.Connection)
            {
                conn.Open();

                string query = "SELECT * FROM mRole WHERE id = @id";
                var data = conn.Query<Role>(query, new { id }).FirstOrDefault();
                data.roleAccess = new List<RoleAccess>();

                var dataRoleAccess = conn.Query<RoleAccess>("SELECT * FROM mRoleAccess WHERE roleId = @id", new { id }).ToList();
                foreach (var itemRoleAccess in dataRoleAccess)
                {
                    data.roleAccess.Add(itemRoleAccess);
                }

                conn.Close();
                return data;
            }
        }
        public string DeleteRole(int id)//Menghapus role sesuai id
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    conn.Open();

                    string query = @"IF NOT EXISTS(SELECT id FROM mUser WHERE roleId = @id)
                                        BEGIN
                                        DELETE mRole WHERE id=@id;
                                        DELETE mRoleAccess WHERE roleId = @id
                                        END";
                    int res = conn.Execute(query, new { id });

                    if (res > 0)
                    {
                        return "Success delete role";
                    }
                    else
                    {
                        throw new Exception("Role masih dipakai oleh user");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion


    }
}

