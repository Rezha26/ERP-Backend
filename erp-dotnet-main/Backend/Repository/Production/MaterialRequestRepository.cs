using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Helpers;
using ERPMono.Services;
using static ERPMono.Model.Production.MaterialRequest;
namespace ERPMono.Repository.Production
{
    public class MaterialRequestRepository
    {
        private readonly GeneralService _general;
        public MaterialRequestRepository(GeneralService general)
        {
            _general = general;
        }
        public async Task<PaginatedResult<Material_ReqIndex>> GetAllMR_Async(MRFilter_Dto filter)
        {
            using (IDbConnection conn = _general.Connection)
            {
                conn.Open();
                try
                {
                    var sqlCount = await conn.QueryAsync<int>(@"
                    SELECT COUNT(mrh.id)
                    FROM 
                        t_materialreqh mrh
                    WHERE (@search = '' OR mrh.kd_mr ILIKE '%' || @search || '%')
                      AND (Date(tanggal) >= Date(@tanggal_dari) AND Date(tanggal) <= Date(@tanggal_sampai))
                      AND (@cabang = '' OR mrh.cabang = @cabang)
                      AND (@gudang_asal = 0 OR mrh.id_gudang_asal = @gudang_asal)
                      AND (@gudang_tujuan = 0 OR mrh.id_gudang_tujuan = @gudang_tujuan)
                      AND (@status = '' OR mrh.status = @status)
                      ", new
                    {
                        search = filter.search,
                        tanggal_dari = filter.tanggal_dari,
                        tanggal_sampai = filter.tanggal_sampai,
                        cabang = filter.cabang,
                        gudang_asal = filter.gudang_asal,
                        gudang_tujuan = filter.gudang_tujuan,
                        status = filter.status,
                    });

                    var sql = @"
                    SELECT 
                        mrh.id,
                        mrh.kd_mr, 
                        mrh.tanggal, 
                        mrh.cabang, 
                        ga.nama_gudang AS nama_gudang_asal, 
                        gt.nama_gudang AS nama_gudang_tujuan, 
                        mrh.kd_spk, 
                        mrh.status
                    FROM 
                        t_materialreqh mrh
                    LEFT JOIN
                        ms_gudang ga ON mrh.id_gudang_asal = ga.id
                    LEFT JOIN
                        ms_gudang gt ON mrh.id_gudang_tujuan = gt.id
                    WHERE (@search = '' OR mrh.kd_mr ILIKE '%' || @search || '%')
                      AND (Date(tanggal) >= Date(@tanggal_dari) AND Date(tanggal) <= Date(@tanggal_sampai))
                      AND (@cabang = '' OR mrh.cabang = @cabang)
                      AND (@gudang_asal = 0 OR mrh.id_gudang_asal = @gudang_asal)
                      AND (@gudang_tujuan = 0 OR mrh.id_gudang_tujuan = @gudang_tujuan)
                      AND (@status = '' OR mrh.status = @status)
                    ORDER BY mrh.id
                    OFFSET @Offset ROWS
                    FETCH NEXT @PageSize ROWS ONLY";


                    var materialRequests = await conn.QueryAsync<Material_ReqIndex>(sql, new
                    {
                        search = filter.search,
                        tanggal_dari = filter.tanggal_dari,
                        tanggal_sampai = filter.tanggal_sampai,
                        cabang = filter.cabang,
                        gudang_asal = filter.gudang_asal,
                        gudang_tujuan = filter.gudang_tujuan,
                        status = filter.status,
                        Offset = (filter.pageNumber - 1) * filter.pageSize,
                        PageSize = filter.pageSize
                    });

                    return new PaginatedResult<Material_ReqIndex>
                    {
                        Items = materialRequests,
                        TotalCount = sqlCount.FirstOrDefault(),
                        PageNumber = filter.pageNumber,
                        PageSize = filter.pageSize
                    };
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }


        public async Task<MaterialReq_Dto> GetById(int id)
        {
            using (IDbConnection conn = _general.Connection)
            {
                conn.Open();
                try
                {
                    var query = @"SELECT h.id,h.kd_mr,h.status,h.kd_spk,b.nama AS cabang,ga.nama_gudang,gt.nama_gudang,h.tanggal,h.tanggal_butuh,d.id id_detail, d.id,d.id_mr,d.kd_proses,d.batch,d.qty_mr,d.satuan 
                                FROM t_materialreqh h 
                                LEFT JOIN t_materialreqd d ON h.id = d.id_mr 
                                LEFT JOIN ms_branch b ON h.cabang = b.cabang 
                                LEFT JOIN ms_gudang ga ON h.id_gudang_asal = ga.id 
                                LEFT JOIN ms_gudang gt ON h.id_gudang_tujuan = gt.id
                                WHERE h.id = @id;";

                    var materialRequests = await conn.QueryAsync<Material_ReqH, Material_ReqD, MaterialReq_Dto>(
                        query,
                        (h, d) =>
                        {
                            var materialReqDto = new MaterialReq_Dto
                            {
                                material_request = h,
                                items = new List<Material_ReqD>()
                            };

                            if (d != null)
                            {
                                materialReqDto.items.Add(d);
                            }

                            return materialReqDto;
                        },
                        new { Id = id },
                        splitOn: "id_detail"
                    );

                    var groupedMaterialRequests = materialRequests
                        .GroupBy(p => p.material_request.id)
                        .Select(g =>
                        {
                            var groupedMaterialRequest = g.First();
                            groupedMaterialRequest.items = g.Select(p => p.items.Single()).ToList();
                            return groupedMaterialRequest;
                        })
                        .FirstOrDefault();

                    return groupedMaterialRequests;
                }

                catch (Exception ex)
                {
                    throw new Exception($"Error retrieving Material Request by ID: {ex.Message}");
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }

        public async Task<bool> CreateAsync(MaterialReq_Dto data, string username)
        {
            using (IDbConnection conn = _general.Connection)
            {
                conn.Open();
                using (IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        int userId = _general.GetUserByToken(username).id;

                        data.material_request.kd_mr = _general.GenerateNoTrans("t_materialreqh", "kd_mr", "MR", conn, trans);

                        var result = await conn.QueryAsync<int>(@"INSERT INTO t_materialreqh
                                       (kd_mr, tanggal,id_gudang_asal, id_gudang_tujuan, kd_spk, status, cabang, tanggal_butuh, createdby)
                                        VALUES (@kd_mr, @tanggal, @id_gudang_asal, @id_gudang_tujuan, @kd_spk, @status, @cabang, @tanggal_butuh, @createdby)
                                        RETURNING id", new
                        {
                            data.material_request.kd_mr,
                            data.material_request.tanggal,
                            data.material_request.id_gudang_asal,
                            data.material_request.id_gudang_tujuan,
                            data.material_request.kd_spk,
                            data.material_request.status,
                            data.material_request.cabang,
                            data.material_request.tanggal_butuh,
                            createdby = userId
                        }, trans);




                        int id = result.FirstOrDefault();
                        //data.items.ForEach(x =>
                        //{
                        //    conn.Execute(@"INSERT INTO t_materialreqd
                        //                   (kd_mr, kd_proses, kd_barang, nama_barang, batch, qty_mr, satuan)
                        //                    VALUES(@kd_mr, @kd_proses, @kd_barang, @nama_barang, @batch, @qty_mr, @satuan)", new { x }, trans);
                        //});

                        int index = 1;
                        data.items.ForEach(x => { x.id_mr = id; x.order = index++; });

                        await conn.ExecuteAsync(@"INSERT INTO t_materialreqd
                                           (id_mr, kd_proses, kd_barang, batch, qty_mr, satuan, urutan)
                                           VALUES (@id_mr, @kd_proses, @kd_barang, @batch, @qty_mr, @satuan, @order)", data.items, trans);
                        trans.Commit();
                        return true;

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex);
                        trans.Rollback();
                        throw ex;
                    }
                    finally
                    {
                        if (conn.State == ConnectionState.Open) conn.Close();
                    }
                }
            }
        }

        public async Task<int> UpdateMaterialRequest(int id, MaterialReq_Dto materialReqDto, string username)
        {
            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    conn.Open();
                    using (IDbTransaction transaction = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            var sqlUpdateH = @"
                            UPDATE t_materialreqh 
                            SET 
                                status = @status,
                                kd_spk = @kd_spk,
                                cabang = @cabang,
                                id_gudang_asal = @id_gudang_asal,
                                id_gudang_tujuan = @id_gudang_tujuan,
                                tanggal = @tanggal,
                                tanggal_butuh = @tanggal_butuh,
                                updatedby = @updatedby, 
                                updateddate = NOW()
                            WHERE id = @id
                            RETURNING id";

                            int userId = _general.GetUserByToken(username).id;

                            var result = await conn.QueryAsync<int>(sqlUpdateH,
                                new
                                {
                                    id = id,
                                    materialReqDto.material_request.kd_mr,
                                    materialReqDto.material_request.status,
                                    materialReqDto.material_request.kd_spk,
                                    materialReqDto.material_request.cabang,
                                    materialReqDto.material_request.id_gudang_asal,
                                    materialReqDto.material_request.id_gudang_tujuan,
                                    tanggal = materialReqDto.material_request.tanggal.ToUniversalTime(),
                                    tanggal_butuh = materialReqDto.material_request.tanggal_butuh.ToUniversalTime(),
                                    createdby = userId,
                                    materialReqDto.material_request.updatedby
                                }, transaction);

                           
                            int idDetail = result.FirstOrDefault();

                            // Delete existing Material_ReqD
                            string sqlDeleteD = @"DELETE FROM t_materialreqd WHERE id_mr = @id_mr";
                            await conn.ExecuteAsync(sqlDeleteD, new { id_mr = materialReqDto.material_request.id }, transaction);

                            // Insert new Material_ReqD
                            var sqlInsertD = @"
                            INSERT INTO t_materialreqd (id_mr, kd_proses, kd_barang, batch, qty_mr, satuan, urutan)
                            VALUES (@id_mr, @kd_proses, @kd_barang, @batch, @qty_mr, @satuan, @order)";

                            int index = 1;
                            materialReqDto.items.ForEach(x => { x.id_mr = idDetail; x.order = index++; });

                            await conn.ExecuteAsync(sqlInsertD, materialReqDto.items, transaction);
                            transaction.Commit();
                            conn.Close();

                            return 1;
                        }
                        catch
                        {
                            transaction.Rollback();
                            if (conn.State == ConnectionState.Open) conn.Close();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw new Exception("Failed to update data: " + ex.Message);
            }
        }

        public async Task<int> DeleteMaterialRequest(int id)
        {
            try
            {
                using (IDbConnection conn = _general.Connection)
                {
                    conn.Open();

                    // Delete Material_ReqD
                    var sqlDeleteD = @"DELETE FROM t_materialreqd WHERE id_mr IN (SELECT id_mr FROM t_materialreqh WHERE id = @id)";
                    await conn.ExecuteAsync(sqlDeleteD, new { id });

                    // Delete Material_ReqH
                    var sqlDeleteH = @"DELETE FROM t_materialreqh WHERE id = @id";
                    var affectedRows = await conn.ExecuteAsync(sqlDeleteH, new { id });

                    return affectedRows;

                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to delete Material : " + ex.Message);
            }
        }


        public async Task<Material_ReqPrint> GetPrint(int id)
        {
            using (IDbConnection conn = _general.Connection)
            {
                conn.Open();
                try
                {
                    var query = @"
                    SELECT  mrh.kd_mr, 
                            mrh.tanggal, 
                            b.nama as cabang, 
                            ga.nama_gudang AS nama_gudang_asal, 
                            gt.nama_gudang AS nama_gudang_tujuan, 
                            mrh.kd_spk,
                            mrd.id,
                            ip.nama_proses,
                            mrd.kd_barang,
                            mrd.batch,
                            mrd.qty_mr,
                            mrd.satuan,
                            mrd.urutan
                    FROM t_materialreqh mrh
                    LEFT JOIN ms_branch b ON h.cabang = b.cabang 
                    LEFT JOIN ms_gudang ga ON mrh.id_gudang_asal = ga.id
                    LEFT JOIN ms_gudang gt ON mrh.id_gudang_tujuan = gt.id
                    LEFT JOIN t_materialreqd mrd ON mrh.id = mrd.id_mr
                    LEFT JOIN ms_items_process ip ON mrd.kd_proses = ip.kd_proses
                    WHERE mrh.id = @id ORDER BY mrd.urutan";

                    var materialRequestDict = new Dictionary<string, Material_ReqPrint>();

                    var materialRequests = await conn.QueryAsync<Material_ReqPrint, Material_ReqDetailPrint, Material_ReqPrint>(
                        query,
                        (mrp, mrd) =>
                        {
                            if (!materialRequestDict.TryGetValue(mrp.kd_mr, out var materialRequestPrint))
                            {
                                materialRequestPrint = mrp;
                                materialRequestPrint.items = new List<Material_ReqDetailPrint>();
                                materialRequestDict.Add(mrp.kd_mr, materialRequestPrint);
                            }
                            if (mrd != null)
                            {
                                materialRequestPrint.items.Add(mrd);
                            }
                            return materialRequestPrint;
                        },
                        new { Id = id },
                        splitOn: "id"
                    );

                    var result = materialRequests.Distinct().FirstOrDefault();

                    return result;

                }

                catch (Exception ex)
                {
                    throw new Exception($"Error retrieving Material Request by ID: {ex.Message}");
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }
        
        public bool Cancel(int id)
        {

            using(IDbConnection conn = _general.Connection)
            {
                conn.Open();
                using(IDbTransaction trans = conn.BeginTransaction(IsolationLevel.ReadCommitted))
                {

                   try
                    {
                        string kd_mr = conn.Query<string>("SELECT kd_mr FROM t_mutasistockh WHERE id = @id",new { id },trans).FirstOrDefault();
                        
                        if (conn.Query<int>("SELECT id FROM t_mutasistockh WHERE kd_mr = @kd_mr", new { kd_mr}, trans).Count() >= 1) throw new Exception("Unpost mutasi stock first before cancel");

                        conn.Execute("UPDATE t_mutasistockh SET status = 'Cancel' WHERE kd_mr = @kd_mr",new { kd_mr },trans);
                        
                        trans.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        throw new Exception("Error while cancelling material request :" + ex.Message);
                    }
                    finally
                    {
                        if (conn.State == ConnectionState.Open) conn.Close();
                    }
                }
            }
        }
    }
}


