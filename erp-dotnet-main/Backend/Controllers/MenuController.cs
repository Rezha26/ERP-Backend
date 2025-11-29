using ERPMono.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using static ERPMono.Model.Notif;
namespace ERPMono.Controllers
{
    [Route("api/[controller]")]//Attribut untuk mengambil nama controller sebagai nama route
    [ApiController]//Attribut yang menindikasikan bahwa semua tipe yang dipakai digunakan untuk melayani HTTP request
    [Authorize]
    public class MenuController : ControllerBase
    {
        private readonly MenuRepository MenuRepository;//Deklarasi variabel GeoTagRepository
        public MenuController()
        {
            MenuRepository = new MenuRepository();//Inject GeoTagRepository ke variabel yang sudah di declare
        }
        [HttpGet]//Mengambil semua menu sesuai user yang login
        public ActionResult Get()
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;
                var list = MenuRepository.GetUserMenu(user);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message   
            }
        }
        [HttpGet("all")]
        public ActionResult GetAll()//Mengambil semua menu
        {
            try
            {                
                var list = MenuRepository.GetMenu();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
