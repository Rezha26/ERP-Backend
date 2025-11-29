using ERPMono.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ERPMono.Model;
using System.Linq;
using System;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.IO;

namespace ERPMono.Controllers
{
    [Route("api/[controller]")]//Attribut untuk mengambil nama controller sebagai nama route 
    [ApiController]//Attribut yang menindikasikan bahwa semua tipe yang dipakai digunakan untuk melayani HTTP request
    [Authorize]//Menandakan bahwa untuk mengakses route ini memerlukan autentikasi terlebih dahulu
    public class RequestController : ControllerBase
    {
        private readonly RequestRepository requestRepository;//Deklarasi variabel RequestRepository
        public RequestController()
        {
            requestRepository = new RequestRepository();//Inject RequestRepository ke variabel yang sudah di declare
        }
        [HttpGet]//Mengambil semua ticket
        public ActionResult GetAll()
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var list = requestRepository.GetAll(user);//Mengembalikan status 200 dan hasil method GetAll dari repository RequestRepository   
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
        [HttpGet("row/{row}")]//Mengambil semua ticket berdasrkan baris
        public ActionResult GetByRow(int row)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var list = requestRepository.GetTopRow(row, user);//Mengembalikan status 200 dan hasil method GetTopRow dari repository RequestRepository   
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }   
        [HttpPost("status")]//Mengambil semua ticket berdasarkan status
        public ActionResult GetByStatus([FromBody] RequestReadParam param)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var list = requestRepository.GetByStatus(param, user);//Mengembalikan status 200 dan hasil method GetTopRow dari repository RequestRepository   
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
        [HttpGet("{id}")]//Mengambil semua ticket berdasarkan id
        public ActionResult GetById(int id)
        {
            try
            {
                var list = requestRepository.GetById(id);//Memanggil method GetById dari repository RequestRepository
                return Ok(list);//Mengembalikan status 200 dan hasil method GetById dari repository RequestRepository   
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }

        [HttpGet("GetFile/{filename}")]//Mengambil file sesuai nama file
        public IActionResult GetFile(string filename)
        {
            try
            {
                var fullPath = Path.Combine("./Files/", filename);

                Byte[] b = System.IO.File.ReadAllBytes(@fullPath);   //You can use your own method over here.         
                return File(b, "image/jpeg");
            }
            catch (Exception e)
            {
                return StatusCode(500, e);
            }
        }

        [HttpGet("history/{requestId}")]//Mengambil history ticket sesuai idnya
        public ActionResult GetHistoryAll(int requestId)
        {
            try
            {
                var list = requestRepository.GetHistoryRequestAll(requestId);//Memanggil method GetHistoryRequestAll dari repository RequestRepository
                return Ok(list);//Mengembalikan status 200 dan hasil method GetHistoryRequestAll dari repository RequestRepository   
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
        
        [HttpPost("updateStatus")]//Mengupdate status ticket sesuai body yang dikirim
        public ActionResult UpdateStatus([FromBody]RequestLog log)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var result = requestRepository.UpdateStatus(log,user);//Memanggil method UpdateStatus dari repository RequestRepository
                return Ok(result);//Mengembalikan status 200 dan hasil method UpdateStatus dari repository RequestRepository   
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
        [HttpPost]//Menambahkan ticket baru sesuai data yang dikirim
        public ActionResult Create([FromForm] string param, [FromForm] IFormFile file)
        {
            try
            {
                Request request = JsonConvert.DeserializeObject<Request>(param);
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                return Ok(requestRepository.Add(request, file, user));//Mengembalikan status 200 dan hasil method Add dari repository RequestRepository   
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
        [HttpDelete("{id}")]//Menghapus ticket sesuai id
        public ActionResult Delete(int id)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                return Ok(requestRepository.Delete(id));//Mengembalikan status 200 dan hasil method Delete dari repository RequestRepository   
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);//Mengembalikan status 400 dengan error message
            }
        }
    }
}
