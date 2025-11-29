using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Dapper;
using ERPMono.Model.Master;
using ERPMono.Helpers;
using System.Linq;
using ERPMono.Model;

namespace ERPMono.Repository.Master
{
    public class mRoleRepository
    {
        GeneralService general = new GeneralService();

        // Memeriksa apakah role sudah ada di database
        public async Task<bool> RoleExistsAsync(string role)
        {
            // SQL query untuk menghitung jumlah role yang sama di database
            var query = "SELECT COUNT(1) FROM ms_role WHERE role = @role";

            // Menggunakan koneksi untuk menjalankan query
            using (IDbConnection conn = general.Connection)
            {
                // Mengembalikan true jika role ditemukan, sebaliknya false
                var count = await conn.ExecuteScalarAsync<int>(query, new { Role = role });
                return count > 0;
            }
        }

        // Mengambil semua data dari tabel ms_role
        public async Task<IEnumerable<MasterRole>> GetAllAsync()
        {
            using (IDbConnection conn = general.Connection)
            {
                // SQL query untuk mendapatkan semua record dari ms_role
                var sql = "SELECT * FROM ms_role";
                return await conn.QueryAsync<MasterRole>(sql);
            }
        }

        // Mengambil data berdasarkan ID
        public async Task<MasterRole> GetByIdAsync(int id)
        {
            using (IDbConnection conn = general.Connection)
            {
                // SQL query untuk mendapatkan record dari ms_role berdasarkan ID
                var sql = "SELECT * FROM ms_role WHERE id = @id";
                return await conn.QueryFirstOrDefaultAsync<MasterRole>(sql, new { id });
            }
        }

        // Membuat record baru pada tabel ms_role
        public async Task<int> CreateAsync(MasterRole masterRole)
        {
            using (IDbConnection conn = general.Connection)
            {
                // SQL query untuk menyisipkan record baru ke dalam ms_role dan mengembalikan ID yang dihasilkan
                var sql = @"
                INSERT INTO ms_role (role)
                VALUES (@role)
                RETURNING id;"; // Mengembalikan ID yang baru saja diinsert

                return await conn.QuerySingleAsync<int>(sql, masterRole);
            }
        }

        // Memperbarui record yang ada pada tabel ms_role
        public async Task<int> UpdateAsync(MasterRole masterRole)
        {
            using (IDbConnection conn = general.Connection)
            {
                // SQL query untuk memperbarui record pada ms_role berdasarkan ID
                var sql = @"
                UPDATE ms_role
                SET role = @role
                WHERE id = @id";

                return await conn.ExecuteAsync(sql, masterRole);
            }
        }

        // Menghapus record berdasarkan ID
        public async Task<int> DeleteAsync(int id)
        {
            using (IDbConnection conn = general.Connection)
            {
                // SQL query untuk menghapus record dari ms_role berdasarkan ID
                var sql = "DELETE FROM ms_role WHERE id = @id";
                return await conn.ExecuteAsync(sql, new { id });
            }
        }
    }
}