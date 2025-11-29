using ERPMono.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using static ERPMono.Model.Notif;

namespace ERPMono.Controllers
{
    [Route("api/[controller]")]//Attribut untuk mengambil nama controller sebagai nama route 
    [ApiController]//Attribut yang menindikasikan bahwa semua tipe yang dipakai digunakan untuk melayani HTTP request
    [Authorize]//Menandakan bahwa untuk mengakses route ini memerlukan autentikasi terlebih dahulu
    public class NotifController : ControllerBase
    {
        private readonly NotifRepository NotifRepository;//Deklarasi variabel notifRepository
        public NotifController()
        {
            NotifRepository = new NotifRepository();//Inject NotifRepository ke variabel yang sudah di declare
        }
        [HttpGet("readByRow/{row}")]//Mengambil data notifikasi berdasarkan baris
        public ActionResult GetByRow(int row)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var list = NotifRepository.GetTopRow(row, user);//Memanggil method GetTopRow dari repository NotifRepository
                return Ok(list);//Mengembalikan status 200 dan hasil method GetTopRow dari repository NotifRepository    
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
        [HttpGet("updateRead/{id}")]//Mengupdate notifikasi ketika user membukanya
        public ActionResult UpdateRead(int id)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var result = NotifRepository.UpdateRead(id);
                return Ok(result);//Mengembalikan status 200 dan hasil method UpdateRead dari repository NotifRepository
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message  
            }
        }
        
    }
}
