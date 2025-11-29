using Microsoft.AspNetCore.Mvc;
using ERPMono.Repository;
using System;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model;
using Microsoft.AspNetCore.Authorization;

namespace ERPMono.Controllers
{
    [Route("api/[controller]")]//Attribut untuk mengambil nama controller sebagai nama route 
    [ApiController]//Attribut yang menindikasikan bahwa semua tipe yang dipakai digunakan untuk melayani HTTP request
    [Authorize]//Menandakan bahwa untuk mengakses route ini memerlukan autentikasi terlebih dahulu
    public class ServiceController : ControllerBase
    {
        private readonly ServiceRepository ServiceRepository;//Deklarasi variabel ServiceRepository
        public ServiceController()
        {
            ServiceRepository = new ServiceRepository();//Inject ServiceRepository ke variabel yang sudah di declare
        }
        [HttpGet]//Mengambil semua service
        public ActionResult Get(int row)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var list = ServiceRepository.Get( user);//Memanggil method Get dari repository ServiceRepository
                return Ok(list);//Mengembalikan status 200 dan hasil method Get dari repository ServiceRepository    
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
    }
}
