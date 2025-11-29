using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using ERPMono.Model;
using RestSharp;
using ERPMono.Services;
using WebApplication1;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace ERPMono.Repository
{
    public class RequestRepository
    {
        GeneralService general = new GeneralService();
        NotifRepository notifRepository = new NotifRepository();

        public string Add(Request request,IFormFile file,string user) //Membuat ticket baru sesuai data yang dikirim
        {
            using (IDbConnection conn = general.Connection)
            {
                conn.Open();
                using (IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    try
                    {   
                        Validator.ValidateInteger("equipmentId", request.equipmentId.ToString());//Validasi equipmentId

                        var usr = general.GetUserByToken(user);

                        const string filePath = "./Files/";
                        string fileName = "";
                        if (!Directory.Exists(filePath))Directory.CreateDirectory(filePath);//Check jika directory sudah ada atau belum, jika belum maka buat directory sesuai filePath
                        if (file.Length > 0)
                        {
                            fileName = $"{usr.email}{"_"}{file.FileName}";
                            using (var stream = new FileStream($"{filePath}{fileName}", FileMode.Create))//Membuat filestream baru untuk menerima gambar yang dikirim
                            {
                                file.CopyTo(stream);//Upload file ke stream yang telah dibuat
                            }
                        }
                        request.requestNo = GenerateRequestNo();//Generate nomer ticket 
                        request.userId = usr.id;
                        request.createBy = usr.id;
                        
                        request.capture = fileName;
                        string queryEquipment = @"select id from mUserEquipment where equipment=@equipment";
                        request.equipmentId = conn.Query<int>(queryEquipment, new {equipment=request.equipmentId}, trans).FirstOrDefault();
                        string query = @"INSERT INTO dbo.tRequest (requestNo ,userId ,equipmentId ,latitude ,longitude ,description ,capture ,status ,createDate ,createBy) VALUES (@requestNo ,@userId ,@equipmentId ,@latitude ,@longitude ,@description ,@capture ,1 ,getDate() ,@createBy);select SCOPE_IDENTITY()";
                        request.id = conn.Query<int>(query, request,trans).FirstOrDefault();

                        for (int i = 0; i < request.details.Count; i++)
                        {
                            conn.Execute("INSERT INTO dbo.tRequestD (requestId ,serviceId) VALUES (@requestId,@serviceId);", new { requestId = request.id, serviceId = request.details[i].serviceId }, trans);
                        }

                        query = "INSERT INTO dbo.tRequestLog(requestId,status,note,createBy)VALUES(@requestId,@status,@note,@createBy);";

                        RequestLog log = new RequestLog();
                        log.requestId = request.id;
                        log.status = request.status;
                        log.note = "Ticket Created";
                        log.createBy = request.createBy;

                        conn.Execute(query,log,trans);

                        trans.Commit();
                        conn.Close();

                        return "Success Create Ticket";

                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        if (conn.State == ConnectionState.Open) conn.Close();
                        throw new Exception(ex.Message);
                    }
                }
            }
        }
        public IEnumerable<Request> GetAll(string user) //Mengambil semua notifikasi, jika role admin maka mengambil notifikasi sesuai user yang terlogin
        {
            using (IDbConnection conn = general.Connection)
            {
                var usr = general.GetUserByToken(user);

                string query = String.Format(@"SELECT * FROM tRequest {0} ORDER BY createDate",usr.role == 1? "WHERE userId=@userId":"");
                conn.Open();
                return conn.Query<Request>(query, new { userid = usr.id});
            }
        }
        public IEnumerable<Request> GetTopRow(int row,string user)//Mengambil semua notifikasi berdasarkan baris, jika role admin maka mengambil notifikasi sesuai user yang terlogin
        {
            using (IDbConnection conn = general.Connection)
            {
                var usr = general.GetUserByToken(user);
                string query = String.Format(@"SELECT top (@row) * FROM tRequest {0} ORDER BY createDate", usr.role == 1 ? "WHERE userId=@userId" : "");
                conn.Open();
                return conn.Query<Request>(query, new {row = row, userid = usr.id });
            }
        }
        public Request GetById(int id)//Mengambil semua notifikasi berdasarkan id
        {
            using (IDbConnection conn = general.Connection)
            {
                string query = @"SELECT r.*,e.*,rd.id idDetail,rd.requestId,rd.serviceId,u.fullName,u.emailAddress,u.companyName,u.telp FROM tRequest r 
                                LEFT JOIN mUserEquipment e ON r.equipmentId = e.id 
                                LEFT JOIN tRequestD rd ON rd.requestId = r.id 
                                LEFT JOIN mService s ON rd.serviceId = s.id 
                                LEFT JOIN mUser u ON r.userid = u.id WHERE r.id=@id";
                conn.Open();
                var requestDict = new Dictionary<int, Request>();
                var request = conn.Query<Request,RequestD,RequestUser,Request>(query,(request,requestD,user) => {

                    request.details = new List<RequestD>();

                    if(requestDict.TryGetValue(request.id, out var existing))
                    {
                        request = existing;
                    }
                    else
                    {
                        requestDict.Add(request.id, request);
                    }

                    request.details.Add(requestD);
                    request.user = user;
                    
                    return request;

                    },new {id},splitOn:"idDetail,fullName").ToList();
                //query = @"SELECT * FROM tRequestD d LEFT JOIN mService s ON d.serviceId = s.id WHERE requestId=@id";
                //request.details = conn.Query<RequestD>(query, new { requestId = id }).ToList();
                return request.FirstOrDefault();
            }
        }       
        public IEnumerable<Request> GetByStatus(RequestReadParam param,string user)//Mengambil semua notifikasi berdasarkan status
        {
            using (IDbConnection conn = general.Connection)
            {
                var usr = general.GetUserByToken(user);
                string queryroleaccess = @"select akses from 
                                mUser u inner join mrole r on u.roleId=r.id
                                inner join mroleaccess a on a.roleId=r.id where u.id=@id and a.menuId=5";
                string query = @"SELECT r.*,e.equipment FROM tRequest r 
                                LEFT JOIN mUserEquipment e ON r.equipmentId = e.id                                 
                                WHERE ((@akses&4)>0 or r.userid=@id) AND (r.status=@status or @status='0') 
                                ORDER BY r.id desc offset @skip rows fetch next @rowcount rows only";
                conn.Open();
                var akses = conn.Query<int>(queryroleaccess, new { id=usr.id}).FirstOrDefault();
                var request = conn.Query<Request>(query, new {usr.id,param.status,param.skip,param.rowcount,akses}).ToList();
                foreach (var item in request)
                {
                    query = @"SELECT d.id as idDetail, requestId,d.serviceId,s.service FROM tRequestD d LEFT JOIN mService s ON d.serviceId = s.id WHERE requestId=@id";
                    item.details = conn.Query<RequestD>(query, new { item.id }).ToList();
                } 
                return request;
            }
        }
        public IEnumerable<RequestLog> GetHistoryRequestAll(int requestId)//Mengambil semua history ticket
        {
            IEnumerable<RequestLog> data = null;

            using (IDbConnection conn = general.Connection)
            {
                conn.Open();
                data = conn.Query<RequestLog>("SELECT * FROM tRequestLog WHERE requestId = @id ORDER BY createDate DESC", new { id=requestId }).ToList<RequestLog>();
                return data.Where(x => x != null);
            }
        }
        public string UpdateStatus(RequestLog log,string user)//Mengupdate status ticket
        {
            try
            {
                //if (!isRequestExist(log.requestId)) throw new Exception( "ticket does not exist" );
                using (IDbConnection conn = general.Connection)
                {

                    var usr = general.GetUserByToken(user);
                    conn.Open();
                    string queryRequest = @"select requestNo,userid from dbo.tRequest WHERE id=@id";
                    string query = @"INSERT INTO dbo.tRequestLog(requestId,status,note,createBy)VALUES(@requestId,@status,@note,@createBy);UPDATE dbo.tRequest SET status=@status WHERE id=@requestId";
                    
                    log.createBy = usr.id;
                    conn.Execute(query, log);
                    var request = conn.Query<Request>(queryRequest, new {id=log.requestId}).FirstOrDefault();
                    Notif.notif notif = new Notif.notif();
                    notif.userId = request.userId;                    
                    if (log.status == "2") 
                    {
                        notif.title = "Ticket diproses";
                        notif.message = String.Format("Ticket anda dengan nomor {0} sedang dalam proses pengerjaan. Note : {1}", log.requestId, log.note);
                    }
                    if (log.status == "3")
                    {
                        notif.title = "Ticket selesai";
                        notif.message = String.Format("Ticket anda dengan nomor {0} sudah selesai dikerjakan. Note : {1}", log.requestId, log.note);
                    }
                    if (log.status == "4")
                    {
                        notif.title = "Ticket ditolak";
                        notif.message = String.Format("Ticket anda dengan nomor {0} ditolak. Note : {1}", log.requestId, log.note);
                    }
                    notifRepository.Create(notif, user);//Membuat notifikasi
                    return "Success update ticket";
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public string Delete(int id)//Menghapus ticket sesuai id
        {
            try
            {
                using (IDbConnection conn = general.Connection)
                {
                    conn.Open();
                    string query = @"DELETE tRequest WHERE id=@id;DELETE tRequestD WHERE requestId=@id;DELETE tRequestLog WHERE requestId=@id";
                    var data = conn.Query<int>(query, new { id = id }).FirstOrDefault();

                    return "Success delete Ticket";
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool isRequestExist(int id)//Mengcheck apakah ticket sudah ada
        {
            using (IDbConnection conn = general.Connection)
            {
                string query = @"SELECT COUNT(id) FROM tRequest WHERE id=@id";
                conn.Open();
                var request = conn.Query<int>(query, new { id }).FirstOrDefault();
                return request > 0;
            }
        }

       
        public string GenerateRequestNo()//Generate nomor ticket
        {

            using (IDbConnection conn = general.Connection)
            {
                //Template: 7 digit angka dengan awalan T => T0000004
                //Mengambil requestNo dengan angka terbesar lalu + 1
                string query = @"  select CAST(MAX(SUBSTRING(requestNo,2,7)) As int) + 1 from tRequest where requestNo like 't%' and LEN(requestNo) =8 and isNumeric(SUBSTRING(requestNo,2,7)) = 1";
                conn.Open();
                int? requestNo = conn.Query<int?>(query).FirstOrDefault(0);
                if (requestNo == null) requestNo = 1;
                return "T"+requestNo.ToString().PadLeft(7, '0');
            }
        }
    }
}

