using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ERPMono.Repository;
using System;
using System.Linq;
using System.Threading.Tasks;
using static ERPMono.Model.Notif;
using static ERPMono.Model.GeoTag;
using Microsoft.AspNetCore.Authorization;

namespace ERPMono.Controllers
{
    [Route("api/[controller]")]//Attribut untuk mengambil nama controller sebagai nama route
    [ApiController]//Attribut yang menindikasikan bahwa semua tipe yang dipakai digunakan untuk melayani HTTP request
    [Authorize]//Menandakan bahwa untuk mengakses route ini memerlukan autentikasi terlebih dahulu
    public class GeoTagController : ControllerBase
    {
        private readonly GeoTagRepository GeoTagRepository; //Deklarasi variabel GeoTagRepository
        public GeoTagController()
        {
            GeoTagRepository = new GeoTagRepository();//Inject GeoTagRepository ke variabel yang sudah di declare
        }
        [HttpGet]//Mengambil semua geoTag
        public ActionResult Get(int row)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var list = GeoTagRepository.GetAllData();//Memanggil method GetAllData dari repository GeoTagRepository
                return Ok(list);//Mengembalikan status 200 dan hasil method GetAllData 
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message   
            }
        }
        [HttpPut]//Mengupdate geoTag
        public  ActionResult Update([FromBody] geoTagUpdate param)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                return Ok( GeoTagRepository.Update(param, user));//Mengembalikan status 200 dan hasil method Update dari repository GeoTagRepository
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message   
            }
        }
    }
}
