using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static ERPMono.Model.Notif;
using System.Data;
using Dapper;
using RestSharp;

namespace ERPMono.Repository
{
    public class NotifRepository
    {
        GeneralService general = new GeneralService();
        
        public IEnumerable<notif> GetTopRow(int row,string user) //Mengambil data notif paling terbaru berdasarkan baris yang diminta, sesuai user yang terlogin
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    var usr = general.GetUserByToken(user);
                    string query = @"select top (@row) * from tNotif where userId=@userId order by createDate desc";
                    conn.Open();
                    var list = conn.Query<notif>(query, new { row=row,userId = usr.id });

                    return list;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public string UpdateRead(int id) //Update status notifikasi ketika sudah dibuka user
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {                    
                    string query = @"Update tNotif set isRead=1,readDate=getdate() where id=@id";
                    conn.Open();
                    conn.Execute(query, new { id = id });

                    return "Success";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Fail, "+ex.Message);
            }
        }
        public async Task<string> Create(notif param,string user) //Membuat notifikasi baru sesuai data yang dikirim
        {
            try
            {
                var usr = general.GetUserByToken(user);
                using (IDbConnection conn = general.Connection)
                {
                    string query = @"insert into tNotif 
                                        (userId,title,message,createBy) values 
                                        (@userId,@title,@message,@creator);select SCOPE_IDENTITY();";
                    conn.Open();
                    var notifid = int.Parse(conn.ExecuteScalar(query, new { userId = param.userId,title=param.title,message=param.message,creator=usr.id }).ToString());
                    query = @"select token from tUserLoginInfo where userId=@userId";                    
                    var token = conn.Query<string>(query, new { userId = usr.id }).FirstOrDefault();
                    if (token != null)
                    {   
                        var send = await general.SendNotif(token, param.title, param.message, notifid, general.NotifClickAction);    //Mengirim notifikasi                    
                    }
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
