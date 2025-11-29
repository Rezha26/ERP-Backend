using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using backend.Models;
using Dapper;
using ERPMono.Model;
using ERPMono.Services;

namespace backend.Repositories
{
    public class LainyaRepository
    {

        private readonly GeneralService _generalService;

        public LainyaRepository(GeneralService generalService)
        {
            _generalService = generalService;
        }

        public async Task<IEnumerable<Lainya>> GetAllAsync()
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = "SELECT * FROM ms_lainya ORDER BY urutan";
                    return await conn.QueryAsync<Lainya>(query);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve master lainya: {ex.Message}");
            }
        }

        public async Task<IEnumerable<Lainya>> GetByKodeAsync(string kode)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = @"SELECT * FROM ms_lainya WHERE kode = @Kode ORDER BY urutan";
                    return await conn.QueryAsync<Lainya>(query, new { kode = kode });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve data by kode and jenis: {ex.Message}");
            }
        }
        public async Task<IEnumerable<Lainya>> GetByJenisAsync(string jenis)
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    string query = @"SELECT * FROM ms_lainya WHERE jenis = @jenis ORDER BY urutan";
                    return await conn.QueryAsync<Lainya>(query, new { jenis = jenis });
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve data by jenis and jenis: {ex.Message}");
            }
        }
    }
}
