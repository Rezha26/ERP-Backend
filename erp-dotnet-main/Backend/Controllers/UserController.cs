using ERPMono.Helpers;
using ERPMono.Model;
using ERPMono.Repository;
using ERPMono.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using System;
using System.Collections;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using static ERPMono.Model.Login;
//For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ERPMono.Controllers
{
    [Route("api/worker")]//Attribut untuk mengambil nama controller sebagai nama route
    [ApiController]//Attribut yang menindikasikan bahwa semua tipe yang dipakai digunakan untuk melayani HTTP request
    [Authorize]//Menandakan bahwa untuk mengakses route ini memerlukan autentikasi terlebih dahulu
    public class UserController : ControllerBase
    {
        private readonly UserRepository userRepository;//Deklarasi variabel UserRepository
        GeneralService general = new GeneralService();
        public UserController()
        {
            userRepository = new UserRepository();//Inject UserRepository ke variabel yang sudah di declare
        }

        [HttpGet("getall")] // get all data
        public  ActionResult GetAll()
        {
            try
            {
                var list = userRepository.GetAll();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("all/filter")] // Mengambil semua user menggunakan POST
        public async Task<IActionResult> GetAll([FromBody] GetAllUsersRequest request)
        {
            try
            {
                var result = await userRepository.GetAllFilter(request,
                    request.PageNumber,
                    request.PageSize = 10,
                    request.Search
                    // request.Division,
                    // request.KdRole,
                    // request.IsAktif,
                    // request.Cabang
                );

                return Ok(result); // Mengembalikan status 200 dan hasil dari method GetAll dari repository
            }
            catch
            {
                return StatusCode(500, "An error occurred while retrieving users.");
            }
        }



        [HttpGet("{id}")] // Mengambil user sesuai ID
        public IActionResult GetById(int id)
        {
            try
            {
                var user = userRepository.GetById(id);
                if (user == null)
                {
                    return StatusCode(404, "User not found.");
                }
                return Ok(user);
            }
            catch
            {
                return StatusCode(500, "An error occurred while retrieving user.");
            }
        }


        [HttpPost]//Menambahkan user baru sesuai data yang dikirim

        public async Task<ActionResult> Create([FromBody] ms_user_create data)
        {
            try
            {
                if (ModelState.IsValid && data != null)
                {
                    var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                    var usr = general.GetUserByToken(user);
                    int userId = await userRepository.Create(data, usr.id);
                    return Ok("Created succesfully");//Mengembalikan status 200 dan hasil method Create dari repository UserRepository
                }
                return BadRequest("Invalid data");//Mengembalikan status 400 dengan error message
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }

        [HttpPut]//Mengupdate user sesuai data yang dikirim
        // [Authorize]//Menandakan bahwa untuk mengakses route ini memerlukan autentikasi terlebih dahulu
        public async Task<ActionResult> Update([FromBody] ms_user_create data)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                    var usr = general.GetUserByToken(user);
                    int userId = await userRepository.UpdateAsync(data, usr.id);
                    return Ok("Updated Successfully");//Mengembalikan status 200 dan hasil method Update dari repository UserRepository
                }
                return BadRequest("Invalid data");//Mengembalikan status 400 dengan error message
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var username = User.Claims.Where(x => x.Type == ClaimTypes.Name).FirstOrDefault().Value;
                int userId = general.GetUserByToken(username).id;
                var result = userRepository.Delete(id,userId);
                return StatusCode(result.StatusCode, result.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Terjadi kesalahan: {ex.Message}" });
            }
        }



        [HttpPost("ChangePassword")]//Mengubah password sesuai data yang dikirim
        public ActionResult ChangePassword([FromBody] ChangePass ChangePass)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                    return Ok(userRepository.ChangePassword(ChangePass, user));//Mengembalikan status 200 dan hasil method ChangePassword dari repository UserRepository
                }
                return null;
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }

    }
}
