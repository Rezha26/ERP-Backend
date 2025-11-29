using Dapper;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Data;
using static ERPMono.Model.GeoTag;

namespace ERPMono.Repository
{
    public class GeoTagRepository
    {
        GeneralService general = new GeneralService();
        public string Update(geoTagUpdate param,string user) //Mengupdate longitude dan latitude ketika user login, untuk penitikan lokasi di dashboard
        {
            try
            {
                var usr = general.GetUserByToken(user);
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"Update tUserLoginInfo set longitude=@longitude,latitude=@latitude,updateDate=getdate() where userId=@userId";
                    conn.Open();
                    conn.Execute(query, new { longitude = param.longitude,latitude=param.latitude,userId=usr.id });

                    return "Success";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Fail, " + ex.Message);
            }
        }
        public IEnumerable<geoTag> GetAllData() //Mengambil semua data untuk ditampilkan di dashboard
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"select mUser.id userId,mUser.fullName,info.longitude,info.latitude from tUserLoginInfo info inner join mUser on info.userId=mUser.id";
                    conn.Open();
                    var list = conn.Query<geoTag>(query);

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
