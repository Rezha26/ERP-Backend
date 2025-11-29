using static ERPMono.Model.Service;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using ERPMono.Model;
using System.Threading.Tasks;

namespace ERPMono.Repository
{
    public class ServiceRepository
    {
        GeneralService general = new GeneralService();
        public IEnumerable<mService> Get(string user)//Mengambil semua service
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"select id, service FROM mService";
                    conn.Open();
                    var list = conn.Query<mService>(query);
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
