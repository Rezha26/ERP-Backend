using ERPMono.Model;
using ERPMono.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace ERPMono.Repository
{
    public class SupplierRepository
    {
        private readonly GeneralService _generalService;

        public SupplierRepository(GeneralService generalService)
        {
            _generalService = generalService;
        }

        private IDbConnection Connection => _generalService.Connection;

        public IEnumerable<Supplierh> GetAll()
        {
            try
            {
                using (IDbConnection conn = _generalService.Connection)
                {
                    conn.Open();
                    string query = @"SELECT
                        h.*,
                        d.*
                    FROM ms_supplierh h
                    LEFT JOIN ms_supplierd d ON h.kd_supplier = d.kd_supplier
                    WHERE (h.isdeleted = false OR h.isdeleted IS NULL) AND 
                    (d.isdeleted = false OR d.isdeleted IS NULL)
                    ORDER BY nama_supplier ASC";

                    // var list = conn.Query<Supplierh>(query);
                    var supplierDictionary = new Dictionary<long, Supplierh>();

                    var items = conn.Query<Supplierh, MsSupplierd, Supplierh>(
                        query,
                        (supplierh, supplierd) =>
                        {
                            if (!supplierDictionary.TryGetValue(supplierh.id, out var currentSupplierh))
                            {
                                currentSupplierh = supplierh;
                                currentSupplierh.MsSupplierdList = new List<MsSupplierd>();
                                supplierDictionary.Add(supplierh.id, currentSupplierh);
                            }

                            if (supplierd != null)
                            {
                                currentSupplierh.MsSupplierdList.Add(supplierd);
                            }

                            return currentSupplierh;
                        }, splitOn: "kd_supplier");

                    return supplierDictionary.Values.ToList();

                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<PaginatedResult<Supplierh>> GetAllAsync(SupplierhRequest filter, int pageNumber, string SearchTerm = "", int pageSize = 10)
        {
            try
            {
                if (pageSize <= 0) pageSize = 10; // Atur nilai default jika pageSize tidak valid
                if (pageNumber <= 0) pageNumber = 1; // Atur nilai default jika pageNumber tidak valid

                using (IDbConnection conn = Connection)
                {
                    int offset = (pageNumber - 1) * pageSize;
                    Console.WriteLine($"searchTerm: %{SearchTerm}%, filter.isAktif: {filter.isAktif}, pageSize: {pageSize}, offset: {offset}");

                    // Query untuk menghitung total jumlah data
                    string countQuery = @"
                        SELECT COUNT(DISTINCT h.id)
                        FROM ms_supplierh h
                        LEFT JOIN ms_supplierd d ON h.kd_supplier = d.kd_supplier
                        WHERE (h.isdeleted = false OR h.isdeleted IS NULL) AND 
                            (d.isdeleted = false OR d.isdeleted IS NULL) AND
                            (@isAktif IS NULL OR h.isAktif = @isAktif) AND
                            (h.nama_supplier ILIKE @SearchTerm);";

                    // Query untuk mendapatkan data dengan pagination
                    string dataQuery = @"
                        SELECT h.*, d.*
                        FROM ms_supplierh h
                        LEFT JOIN ms_supplierd d ON h.kd_supplier = d.kd_supplier
                        WHERE (h.isdeleted = false OR h.isdeleted IS NULL) AND 
                            (d.isdeleted = false OR d.isdeleted IS NULL) AND
                            (@isAktif IS NULL OR h.isAktif = @isAktif) AND
                            (h.nama_supplier ILIKE @SearchTerm)
                        ORDER BY h.nama_supplier ASC
                        LIMIT @PageSize OFFSET @Offset;";

                    // Hitung total jumlah data
                    var totalCount = await conn.ExecuteScalarAsync<int>(
                        countQuery,
                        new
                        {
                            SearchTerm = $"%{SearchTerm}%",
                            filter.isAktif
                        }
                    );

                    // Ambil data dengan pagination
                    var supplierDictionary = new Dictionary<long, Supplierh>();

                    var items = await conn.QueryAsync<Supplierh, MsSupplierd, Supplierh>(
                        dataQuery,
                        (supplierh, supplierd) =>
                        {
                            if (!supplierDictionary.TryGetValue(supplierh.id, out var currentSupplierh))
                            {
                                currentSupplierh = supplierh;
                                currentSupplierh.MsSupplierdList = new List<MsSupplierd>();
                                supplierDictionary.Add(supplierh.id, currentSupplierh);
                            }

                            if (supplierd != null)
                            {
                                currentSupplierh.MsSupplierdList.Add(supplierd);
                            }

                            return currentSupplierh;
                        },
                        new
                        {
                            SearchTerm = $"%{SearchTerm}%",
                            offset,
                            pageSize,
                            filter.isAktif
                        },
                        splitOn: "kd_supplier"
                    );

                    Console.WriteLine($"TotalCount: {totalCount}, Items Count: {supplierDictionary.Count}");


                    // Return hasil dalam bentuk PaginatedResult
                    return new PaginatedResult<Supplierh>
                    {
                        Items = supplierDictionary.Values.ToList(),
                        TotalCount = totalCount,
                        PageNumber = pageNumber,
                        PageSize = pageSize
                    };
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw new Exception($"Error fetching suppliers: {ex.Message}");
            }
        }


        public async Task<(int StatusCode, string Message)> AddSupplierAsync(CreateSupplierRequest createSupplierRequest, long userId)
        {
            using (var conn = Connection)
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string checkkdQuery = "SELECT COUNT(1) FROM ms_supplierh WHERE kd_supplier = @kd_supplier";
                        int count = await conn.ExecuteScalarAsync<int>(checkkdQuery, new { kd_supplier = createSupplierRequest.MsSupplierh.kd_supplier });

                        if (count > 0)
                        {
                            return (400, "kode supplier sudah digunakan.");
                        }
                        string checknamaQuery = "SELECT COUNT(1) FROM ms_supplierh WHERE nama_supplier = @nama_supplier";
                        int countnama = await conn.ExecuteScalarAsync<int>(checknamaQuery, new { nama_supplier = createSupplierRequest.MsSupplierh.nama_supplier });

                        if (countnama > 0)
                        {
                            return (400, "nama supplier sudah digunakan.");
                        }
                        // Validasi jika kd_supplier sudah ada


                        // Insert into ms_supplierh
                        string supplierhQuery = @"
                            INSERT INTO ms_supplierh (
                                kd_supplier, nama_supplier, kontak_person, nama_penagihan,
                                telp_supplier, fax_supplier, email_supplier, npwp, jenis_produk, alamat, keterangan, isAktif,
                                createddate, createdby, updateddate, updatedby, isdeleted
                            )
                            VALUES (
                                @kd_supplier, @nama_supplier, @kontak_person, @nama_penagihan,
                                @telp_supplier, @fax_supplier, @email_supplier, @npwp, @jenis_produk, @alamat, @keterangan, @isAktif,
                                @createddate, @createdby, @updateddate, @updatedby, false
                            );
                            INSERT INTO ms_supplierh_log (
                                kd_supplier, nama_supplier, kontak_person, nama_penagihan,
                                telp_supplier, fax_supplier, email_supplier, npwp, jenis_produk, alamat, keterangan, isAktif,
                                createddate, createdby
                            )
                            VALUES (
                                @kd_supplier, @nama_supplier, @kontak_person, @nama_penagihan,
                                @telp_supplier, @fax_supplier, @email_supplier, @npwp, @jenis_produk, @alamat, @keterangan, @isAktif,
                                @createddate, @createdby
                            );";

                        var supplierhParams = new
                        {
                            createSupplierRequest.MsSupplierh.kd_supplier,
                            createSupplierRequest.MsSupplierh.nama_supplier,
                            createSupplierRequest.MsSupplierh.kontak_person,
                            createSupplierRequest.MsSupplierh.nama_penagihan,
                            createSupplierRequest.MsSupplierh.telp_supplier,
                            createSupplierRequest.MsSupplierh.fax_supplier,
                            createSupplierRequest.MsSupplierh.email_supplier,
                            createSupplierRequest.MsSupplierh.npwp,
                            createSupplierRequest.MsSupplierh.jenis_produk,
                            createSupplierRequest.MsSupplierh.alamat,
                            createSupplierRequest.MsSupplierh.keterangan,
                            createSupplierRequest.MsSupplierh.isAktif,
                            createddate = DateTime.UtcNow,
                            createdby = userId,
                            updateddate = DateTime.UtcNow,
                            updatedby = userId
                        };

                        await conn.ExecuteAsync(supplierhQuery, supplierhParams, transaction);

                        // Validate MsSupplierdList: cek jika null atau invalid
                        if (createSupplierRequest.MsSupplierdList == null || createSupplierRequest.MsSupplierdList.Count == 0)
                        {
                            return (400, "Supplierd data is missing or invalid."); // BadRequest
                        }

                        // Validasi each supplierd item
                        foreach (var supplierd in createSupplierRequest.MsSupplierdList)
                        {
                            if (supplierd.kd_barang == null || supplierd.qty_minimal < 0 || supplierd.qty_maksimal < 0)
                            {
                                return (400, "Invalid supplierd data."); // BadRequest
                            }
                        }

                        // Generate multiple row values
                        var supplierdValues = createSupplierRequest.MsSupplierdList.Select(supplierd => $@"
                            ('{createSupplierRequest.MsSupplierh.kd_supplier}', 
                            '{supplierd.kd_barang}', 
                            {supplierd.qty_minimal}, 
                            {supplierd.qty_maksimal}, 
                            '{supplierd.satuan}', 
                            {supplierd.harga_beli_netto}, 
                            '{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}', 
                            '{userId}', 
                            '{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}', 
                            '{userId}',
                            '{false}')");

                        string supplierdQuery = $@"
                                INSERT INTO ms_supplierd (
                                    kd_supplier, kd_barang, qty_minimal, qty_maksimal, 
                                    satuan, harga_beli_netto, createddate, createdby, updateddate, updatedby, isdeleted
                                )
                                VALUES {string.Join(", ", supplierdValues)};
                                INSERT INTO ms_supplierd_log (
                                    kd_supplier, kd_barang, qty_minimal, qty_maksimal, 
                                    satuan, harga_beli_netto, createddate, createdby
                                )
                                VALUES {string.Join(", ", supplierdValues)};";
                        // Execute the query
                        await conn.ExecuteAsync(supplierdQuery, null, transaction);


                        // Commit transaction
                        transaction.Commit();
                        return (200, "Supplier added successfully."); // OK
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return (500, $"Internal server error: {ex.Message}"); // Internal Server Error
                    }
                }
            }
        }

        public async Task<Supplierh> GetByIdAsync(long id)
        {
            try
            {
                string query = @"
                    SELECT
                        h.*,
                        d.*
                    FROM ms_supplierh h
                    LEFT JOIN ms_supplierd d ON h.kd_supplier = d.kd_supplier
                    WHERE (h.isdeleted = false OR h.isdeleted IS NULL) AND (d.isdeleted = false OR d.isdeleted IS NULL)
                    AND h.id = @id_supplier;";

                using (IDbConnection conn = Connection)
                {
                    var supplierDictionary = new Dictionary<long, Supplierh>();

                    var result = await conn.QueryAsync<Supplierh, MsSupplierd, Supplierh>(
                        query,
                        (supplierh, supplierd) =>
                        {
                            if (!supplierDictionary.TryGetValue(supplierh.id, out var currentSupplierh))
                            {
                                currentSupplierh = supplierh;
                                currentSupplierh.MsSupplierdList = new List<MsSupplierd>();
                                supplierDictionary.Add(supplierh.id, currentSupplierh);
                            }

                            if (supplierd != null)
                            {
                                currentSupplierh.MsSupplierdList.Add(supplierd);
                            }

                            return currentSupplierh;
                        },
                        new { id_supplier = id },
                        splitOn: "kd_supplier"
                    );

                    return supplierDictionary.Values.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching supplier with ID {id}: {ex.Message}");
            }
        }

        public async Task<(int StatusCode, string Message)> UpdateSupplierAsync(long id, CreateSupplierRequest updateSupplierRequest, long userId)
        {
            using (var conn = Connection)
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Validasi jika id_supplierh tidak ditemukan
                        string checkSupplierByIdQuery = "SELECT kd_supplier FROM ms_supplierh WHERE (isdeleted IS FALSE OR isdeleted IS NULL) AND id = @id_supplierh;";
                        string currentKdSupplier = await conn.ExecuteScalarAsync<string>(
                            checkSupplierByIdQuery,
                            new { id_supplierh = id },
                            transaction
                        );

                        if (string.IsNullOrEmpty(currentKdSupplier))
                        {
                            return (404, $"Supplier with ID '{id}' not found."); // Not Found
                        }

                        // Validasi jika kd_supplier baru sudah ada untuk supplier lain
                        string checkkdQuery = "SELECT COUNT(1) FROM ms_supplierh WHERE kd_supplier = @kd_supplier AND id <> @id";
                        int count = await conn.ExecuteScalarAsync<int>(checkkdQuery, new { kd_supplier = updateSupplierRequest.MsSupplierh.kd_supplier, id });

                        if (count > 0)
                        {
                            return (400, "kode supplier sudah digunakan.");
                        }
                        string checknamaQuery = "SELECT COUNT(1) FROM ms_supplierh WHERE nama_supplier = @nama_supplier AND id <> @id";
                        int countnama = await conn.ExecuteScalarAsync<int>(checknamaQuery, new { nama_supplier = updateSupplierRequest.MsSupplierh.nama_supplier, id });

                        if (countnama > 0)
                        {
                            return (400, "nama supplier sudah digunakan.");
                        }

                        // Update ms_supplierh
                        string supplierhQuery = @"
                    UPDATE ms_supplierh
                    SET
                        kd_supplier = @kd_supplier,
                        nama_supplier = @nama_supplier,
                        kontak_person = @kontak_person,
                        nama_penagihan = @nama_penagihan,
                        telp_supplier = @telp_supplier,
                        fax_supplier = @fax_supplier,
                        email_supplier = @email_supplier,
                        npwp = @npwp,
                        jenis_produk = @jenis_produk,
                        alamat = @alamat,
                        keterangan = @keterangan,
                        isAktif = @isAktif,
                        updateddate = @updateddate,
                        updatedby = @updatedby,
                        isdeleted = false
                    WHERE (isdeleted = false OR isdeleted IS NULL) AND id = @id_supplierh;
                    
                    INSERT INTO ms_supplierh_log (
                                kd_supplier, nama_supplier, kontak_person, nama_penagihan,
                                telp_supplier, fax_supplier, email_supplier, npwp, jenis_produk, alamat, keterangan, isAktif,
                                createddate, createdby
                            )
                            VALUES (
                                @kd_supplier, @nama_supplier, @kontak_person, @nama_penagihan,
                                @telp_supplier, @fax_supplier, @email_supplier, @npwp, @jenis_produk, @alamat, @keterangan, @isAktif,
                                @createddate, @createdby
                            );";

                        var supplierhParams = new
                        {
                            id_supplierh = id,
                            updateSupplierRequest.MsSupplierh.kd_supplier,
                            updateSupplierRequest.MsSupplierh.nama_supplier,
                            updateSupplierRequest.MsSupplierh.kontak_person,
                            updateSupplierRequest.MsSupplierh.nama_penagihan,
                            updateSupplierRequest.MsSupplierh.telp_supplier,
                            updateSupplierRequest.MsSupplierh.fax_supplier,
                            updateSupplierRequest.MsSupplierh.email_supplier,
                            updateSupplierRequest.MsSupplierh.npwp,
                            updateSupplierRequest.MsSupplierh.jenis_produk,
                            updateSupplierRequest.MsSupplierh.alamat,
                            updateSupplierRequest.MsSupplierh.keterangan,
                            updateSupplierRequest.MsSupplierh.isAktif,
                            updateddate = DateTime.UtcNow,
                            updatedby = userId
                        };
                        await conn.ExecuteAsync(supplierhQuery, supplierhParams, transaction);

                        // Hapus semua data ms_supplierd terkait kd_supplier
                        string deleteSupplierdQuery = @"
                                DELETE FROM ms_supplierd
                                WHERE kd_supplier = @kd_supplier;";

                        await conn.ExecuteAsync(deleteSupplierdQuery, new
                        {
                            kd_supplier = updateSupplierRequest.MsSupplierh.kd_supplier
                        }, transaction);

                        // Insert ulang data ms_supplierd
                        var supplierdValues = updateSupplierRequest.MsSupplierdList.Select(supplierd => $@"
                            ('{updateSupplierRequest.MsSupplierh.kd_supplier}', 
                            '{supplierd.kd_barang}', 
                            {supplierd.qty_minimal}, 
                            {supplierd.qty_maksimal}, 
                            '{supplierd.satuan}', 
                            {supplierd.harga_beli_netto}, 
                            '{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}', 
                            '{userId}', 
                            '{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}', 
                            '{userId}',
                            '{false}')");

                        string supplierdQuery = $@"
                                INSERT INTO ms_supplierd (
                                    kd_supplier, kd_barang, qty_minimal, qty_maksimal, 
                                    satuan, harga_beli_netto, createddate, createdby, updateddate, updatedby, isdeleted
                                )
                                VALUES {string.Join(", ", supplierdValues)};
                                INSERT INTO ms_supplierd_log (
                                    kd_supplier, kd_barang, qty_minimal, qty_maksimal, 
                                    satuan, harga_beli_netto, createddate, createdby
                                )
                                VALUES {string.Join(", ", supplierdValues)};";
                                
                        // Execute the query
                        await conn.ExecuteAsync(supplierdQuery, null, transaction);
                        // Commit transaksi
                        transaction.Commit();
                        return (200, "Supplier updated successfully.");
                    }

                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return (500, $"Internal server error: {ex.Message}");
                    }
                }
            }
        }

        public async Task<(int StatusCode, string Message)> DeleteAsync(int iduser, long id_supplier)
        {
            using (var conn = Connection)
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Ambil kd_supplier berdasarkan id_supplier
                        string getKdSupplierQuery = "SELECT kd_supplier FROM ms_supplierh WHERE id = @id_supplier AND (isdeleted = false OR isdeleted IS NULL)";
                        var kd_supplier = await conn.QueryFirstOrDefaultAsync<string>(getKdSupplierQuery, new { id_supplier }, transaction);

                        if (string.IsNullOrEmpty(kd_supplier))
                        {
                            transaction.Rollback();
                            return (404, "Supplier not found."); // Not Found
                        }

                        // Hapus dari ms_supplierd
                        string deleteSupplierdQuery = @"UPDATE ms_supplierd 
                                                        SET 
                                                        isdeleted = true , 
                                                        deleteddate = CURRENT_TIMESTAMP, 
                                                        deletedby = @userId
                                                        WHERE kd_supplier = @kd_supplier";
                        await conn.ExecuteAsync(deleteSupplierdQuery, new { kd_supplier, userId = iduser }, transaction);

                        // Hapus dari ms_supplierh
                        string deleteSupplierhQuery = @"UPDATE ms_supplierh SET
                                                        isdeleted = true , 
                                                        deleteddate = CURRENT_TIMESTAMP, 
                                                        deletedby = @userId 
                                                        WHERE id = @id_supplier";
                        int affectedRows = await conn.ExecuteAsync(deleteSupplierhQuery, new { id_supplier, userId = iduser }, transaction);

                        if (affectedRows == 0)
                        {
                            transaction.Rollback();
                            return (404, "Failed to delete supplier."); // Not Found
                        }

                        transaction.Commit();
                        return (200, "Supplier deleted successfully."); // OK
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        return (500, $"Failed to delete supplier. Error: {ex.Message}"); // Internal Server Error
                    }
                }
            }
        }


    }
}
