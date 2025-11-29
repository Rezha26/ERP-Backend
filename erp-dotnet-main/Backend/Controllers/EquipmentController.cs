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
    public class EquipmentController : ControllerBase
    {
        private readonly EquipmentRepository EquipmentRepository; //Deklarasi variabel EquipmentRepository
        public EquipmentController()
        {
            EquipmentRepository = new EquipmentRepository();//Inject EquipmentRepository ke variabel yang sudah di declare
        }
        [HttpGet]//Mengambil semua equipment
        public ActionResult Get()
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var list = EquipmentRepository.Get( user);//Memanggil method Get dari repository EquipmentRepository
                return Ok(list);//Mengembalikan status 200 
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); //Mengembalikan status 400 dengan error message
            }
        }    
        [HttpGet("{id}")]//Mengambil equipment berdasarkan id
        public ActionResult GetById(int id)
        {
            try
            {
                return Ok(EquipmentRepository.GetById(id));//Mengembalikan status 200 dan hasil memanggil method GetById dari repository EquipmentRepository
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); //Mengembalikan status 400 dengan error message
            }
        }
        [HttpDelete("{id}")] //Menghapus equipment sesuai id
        public ActionResult Delete(int id)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var result = EquipmentRepository.Delete(id,user);//Memanggil method Delete dari repository EquipmentRepository
                return Ok(result);//Mengembalikan status 200
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
        [HttpPost] //Menambahkan equipment sesuai data yang dikirim
        public ActionResult Create([FromBody] Equipment param)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                return Ok(EquipmentRepository.Create(param, user));//Mengembalikan status 200 dan hasil method Create dari repository EquipmentRepository
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
        [HttpPut] //Mengupdate equipment
        public ActionResult Update([FromBody] Equipment param)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                return Ok(EquipmentRepository.Update(param, user));//Mengembalikan status 200 dan hasil method Update dari repository EquipmentRepository   
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message   
            }
        }
    }
}
