using ERPMono.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ERPMono.Model;
using ERPMono.Repository;
using System.Linq;
using System.Threading.Tasks;
using System;
using ERPMono.Model;

namespace ERPMono.Controllers
{
    [Route("api/[controller]")]//Attribut untuk mengambil nama controller sebagai nama route 
    [ApiController]//Attribut yang menindikasikan bahwa semua tipe yang dipakai digunakan untuk melayani HTTP request
    [Authorize]//Menandakan bahwa untuk mengakses route ini memerlukan autentikasi terlebih dahulu
    public class RoleController : ControllerBase
    {
        private readonly RoleRepository roleRepository;//Deklarasi variabel roleRepository
        public RoleController()
        {
            roleRepository = new RoleRepository();//Inject roleRepository ke variabel yang sudah di declare
        }
        [HttpGet]//Mengambil semua Role
        public ActionResult Get()
        {
            try
            {
                var list = roleRepository.getAllRole();//Memanggil method getAllRole dari repository roleRepository
                return Ok(list);//Mengembalikan status 200 dan hasil method getAllRole dari repository roleRepository  
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
        
        [HttpGet("{id}")]//Mengambil role sesuai id
        public ActionResult GetById(int id)
        {
            try
            {
                var list = roleRepository.GetRoleById(id);//Memanggil method GetRoleById dari repository roleRepository
                return Ok(list);//Mengembalikan status 200 dan hasil method GetRoleById dari repository roleRepository  
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
        
        [HttpPost]//Menambahkan role baru
        public ActionResult Create([FromBody] Role role)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                return Ok(roleRepository.AddRole(role, user));//Mengembalikan status 200 dan hasil method AddRole dari repository roleRepository  
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        } 
        
        [HttpPut]//Mengupdate role sesuai data yang dikirim
        public ActionResult Update([FromBody] Role role)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                return Ok(roleRepository.UpdateRole(role, user));//Mengembalikan status 200 dan hasil method UpdateRole dari repository roleRepository  
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
       
        [HttpDelete("{id}")]//Menghapus role sesuai id
        public ActionResult Delete(int id)
        {
            try
            {
                return Ok(roleRepository.DeleteRole(id));//Mengembalikan status 200 dan hasil method DeleteRole dari repository roleRepository  
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
    }
}
