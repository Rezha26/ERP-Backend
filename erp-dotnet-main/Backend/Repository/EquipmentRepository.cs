using static ERPMono.Model.Menu;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using ERPMono.Model;
using System.Threading.Tasks;
using System.Linq;

namespace ERPMono.Repository
{
    public class EquipmentRepository
    {
        GeneralService general = new GeneralService();
        public IEnumerable<Equipment> Get(string user) //Mengambil semua equipment diurutkan berdasarkan equipment
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    var usr = general.GetUserByToken(user);
                    string query = @"select id,equipment,modelName,description,location from mUserEquipment where userId=@id order by equipment";
                    conn.Open();
                    var list = conn.Query<Equipment>(query,new {id=usr.id});
                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }       
        public Equipment GetById(int id) //Mengambil equipment berdasarkan id
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"select id,equipment,modelName,description,location from mUserEquipment WHERE id = @id";
                    conn.Open();
                    return conn.Query<Equipment>(query , new { id }).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public string Create(Equipment param, string user) //Membuat equipment baru dari body yang dikirim dengan user yang terlogin
        {
            try
            {
                var usr = general.GetUserByToken(user);
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"insert into mUserEquipment 
                                        (equipment,modelName,description,location,userId,createBy) values 
                                        (@equipment,@modelName,@description,@location,@creator,@creator);";
                    conn.Open();
                    conn.Execute(query, 
                        new { equipment = param.equipment, 
                            modelName = param.modelName, 
                            description = param.description, 
                            location = param.location,
                            creator=usr.id });                    
                    return "Success";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Fail, " + ex.Message);
            }
        }
        public string Update(Equipment param, string user) //Update equipment dengan data yang baru dikirim dengan user yang terlogin
        {
            try
            {
                var usr = general.GetUserByToken(user);
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"update mUserEquipment set [equipment]=@equipment, modelName=@modelName, description=@description, location=@location where id=@id";
                    conn.Open();
                    conn.Execute(query,
                        new
                        {
                            equipment = param.equipment,
                            modelName = param.modelName,
                            description = param.description,
                            location = param.location,
                            creator = usr.id,
                            id=param.id
                        });
                    return "Success";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Fail, " + ex.Message);
            }
        }
        public string Delete(int id, string user) //Menghapus equipment berdasarkan id
        {
            try
            {
                var usr = general.GetUserByToken(user);
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"delete from mUserEquipment 
                                         where id=@id";
                    conn.Open();
                    conn.Execute(query,
                        new
                        {                            
                            id = id
                        });
                    return "Success";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Fail, " + ex.Message);
            }
        }
    }
}
