using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ERPMono.Infrastructure;
using ERPMono.Model;
using ERPMono.Repository;
using static Org.BouncyCastle.Math.EC.ECCurve;
using static ERPMono.Model.Login;
using static ERPMono.Model.Notif;

namespace ERPMono.Controllers
{
    [Route("api/[controller]")]//Attribut untuk mengambil nama controller sebagai nama route
    [ApiController]//Attribut yang menindikasikan bahwa semua tipe yang dipakai digunakan untuk melayani HTTP request

    public class GeneralController : ControllerBase
    {
        private readonly GeneralRepository generalRepository;//Deklarasi variabel generalRepository
        public GeneralController()
        {
            generalRepository = new GeneralRepository();//Inject generalRepository ke variabel yang sudah di declare
        }

        [HttpPost("Login")]//Route login 

        public async Task<ActionResult<loginRequest>> Login([FromBody] loginRequest login)
        {
            try
            {
                return Ok(await generalRepository.Login(login));//Memanggil method Login dari repository generalRepository
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        } 

        //[HttpPost("Register")]
        //public mUser Register([FromBody] mUser register)
        //{
        //   if (ModelState.IsValid)
        //   {
        //       return generalRepository.Register(register);
        //   }
        //   return null;
        //}

        [HttpPost("RefreshToken")]//Mengupdate refreshToken
        [Authorize]//Menandakan bahwa untuk mengakses route ini memerlukan autentikasi terlebih dahulu
        public async Task<ResultLogin> RefreshToken([FromBody] RefreshLogin data)
        {
            if (ModelState.IsValid)
            {
                return await generalRepository.RefreshToken(data);//Mengembalikan status 200 dan hasil method RefreshToken 
            }
            return null;
        }

        [HttpGet("UpdateToken/{token}")]//Mengupdate token
        [Authorize]//Menandakan bahwa untuk mengakses route ini memerlukan autentikasi terlebih dahulu
        public ActionResult UpdateToken(string token)
        {
            try { 
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;
                return Ok(generalRepository.UpdateToken(token,user));//Mengembalikan status 200 dan hasil method UpdateToken 
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }

        }

        
        [HttpGet("Pengguna")]//Mengambil semua notifikasi
        public IEnumerable<notif> Pengguna()
        {
            return generalRepository.Pengguna();//Memanggil method Pengguna dari repository generalRepository
        }


        [HttpPost("ForgetPassword/{email}")]
        public async Task<IActionResult> SendForgetPassword(string email)
        {
            try
            {
                return Ok(await generalRepository.SendForgetPassword(email));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("ResetPassword")]

        public async Task<IActionResult> ResetPassword(ResetPass data)
        {
            try
            {
                return Ok(await generalRepository.ResetPassword(data));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ResetCode/{resetCode}")]
        public IActionResult CheckResetCode(string resetCode)
        {
            try
            {
                return Ok(generalRepository.CheckResetCode(resetCode));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
