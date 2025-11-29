using ERPMono.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model.Master;
using ERPMono.Model;
using ERPMono.Helpers;
using Microsoft.AspNetCore.Http;
using ERPMono.Repository.Master;

namespace ERPMono.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    

    public class mRoleController : ControllerBase
    {

        private readonly mRoleRepository _repository;

        public mRoleController()
        {
            _repository = new mRoleRepository(); // Inject MasterCustomerRepository ke variabel yang sudah dideklarasikan
        }

        // Helper method untuk memformat error dari ModelState
        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .ToList();
        }

        // Mendapatkan semua role dari database
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MasterRole>>> GetAllAsync()
        {
            // Memanggil metode repository untuk mendapatkan semua role
            var masterRoles = await _repository.GetAllAsync();

            // Mengonversi hasil dari model ke DTO
            var masterRoleDtos = masterRoles.Select(role => new MasterRole
            {
                id = role.id,
                role = role.role,
            }).ToList();

            // Mengembalikan hasil dalam format HTTP 200 (OK)
            return Ok(masterRoleDtos);
        }

        // Mendapatkan role berdasarkan ID
        [HttpGet("{id}")]
        public async Task<ActionResult<MasterRole>> GetByIdAsync(int id)
        {
            // Memanggil metode repository untuk mendapatkan role berdasarkan ID
            var masterRole = await _repository.GetByIdAsync(id);

            // Jika tidak ditemukan, mengembalikan HTTP 404 (Not Found)
            if (masterRole == null)
            {
                return NotFound();
            }

            // Mengonversi hasil dari model ke DTO
            var masterRoleDto = new MasterRole
            {
                id = masterRole.id,
                role = masterRole.role,
            };

            // Mengembalikan hasil dalam format HTTP 200 (OK)
            return Ok(masterRoleDto);
        }

        // Membuat role baru
        [HttpPost]
        public async Task<ActionResult<MasterRole>> CreateAsync([FromBody] MasterRole masterRoleCreateDto)
        {
            // Memeriksa validitas data input
            if (!ModelState.IsValid)
            {
                // // Mengumpulkan semua pesan error dari ModelState
                // var errors = ModelState.Values.SelectMany(v => v.Errors)
                //                               .Select(e => e.ErrorMessage)
                //                               .ToList();

                // Mengembalikan HTTP 400 (Bad Request) dengan pesan error
                return BadRequest(new
                {
                    message = "Data yang anda masukkan tidak valid",
                    details = ModelState
                });
            }

            // Memeriksa apakah role sudah ada di database
            var roleExists = await _repository.RoleExistsAsync(masterRoleCreateDto.role);
            if (roleExists)
            {
                // Mengembalikan HTTP 400 (Bad Request) jika role sudah ada
                return BadRequest(new
                {
                    message = "Role sudah tersedia"
                });
            }

            // Membuat objek role baru berdasarkan DTO yang diterima
            var masterRole = new MasterRole
            {
                role = masterRoleCreateDto.role,
            };

            // Menyimpan role baru ke database dan mendapatkan ID yang dihasilkan
            var id = await _repository.CreateAsync(masterRole);
            masterRole.id = id;

            // Mengonversi hasil dari model ke DTO
            var MasterRole = new MasterRole
            {
                id = masterRole.id,
                role = masterRole.role,
            };

            // Mengembalikan hasil dalam format HTTP 200 (OK) dengan data role yang baru dibuat
            return Ok(MasterRole);
        }

        // Memperbarui role yang sudah ada
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] MasterRole masterRoleCreateDto)
        {
            // Memeriksa validitas data input
            if (!ModelState.IsValid)
            {
                // Mengembalikan HTTP 400 (Bad Request) dengan pesan error dari ModelState
                return BadRequest(ModelState);
            }

            // Memeriksa apakah role dengan ID yang diberikan ada di database
            var existingMasterRole = await _repository.GetByIdAsync(id);
            if (existingMasterRole == null)
            {
                // Mengembalikan HTTP 404 (Not Found) jika role tidak ditemukan
                return NotFound(new { message = "Data tidak ditemukan" });
            }

            // Memperbarui nilai properti role
            existingMasterRole.role = masterRoleCreateDto.role;

            // Menyimpan perubahan ke database
            await _repository.UpdateAsync(existingMasterRole);

            // Mengembalikan HTTP 200 (OK) dengan pesan sukses
            return Ok(new { message = "Data berhasil diedit" });
        }

        // Menghapus role berdasarkan ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            // Memeriksa apakah role dengan ID yang diberikan ada di database
            var masterRole = await _repository.GetByIdAsync(id);
            if (masterRole == null)
            {
                // Mengembalikan HTTP 404 (Not Found) jika role tidak ditemukan
                return NotFound();
            }

            // Menghapus role dari database
            await _repository.DeleteAsync(id);

            // Mengembalikan HTTP 200 (OK) dengan pesan sukses
            return Ok(new { message = "Data berhasil dihapus" });
        }
    }
}
