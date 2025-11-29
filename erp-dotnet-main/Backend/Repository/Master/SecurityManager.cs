using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using ERPMono.Model;

public class DashboardRepository
{
    private readonly IDbConnection _dbConnection;

    public DashboardRepository(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<Dictionary<string, List<DashboardAkses>>> GetDashboardDataAsync()
    {
        var query = @"
            SELECT da.id AS DashboardAttributeId,
                   da.nama AS DashboardAttributeName,
                   dak.id AS DashboardAksesId,
                   dak.role,
                   dak.akses
            FROM dashboard_attribute da
            LEFT JOIN dashboard_akses dak ON da.id = dak.dashboard_attribute_id
            ORDER BY da.""order"", dak.role;
        ";

        var lookup = new Dictionary<string, List<DashboardAkses>>();

        var result = await _dbConnection.QueryAsync<DashboardAttribute, DashboardAkses, DashboardAttribute>(
            query,
            (attribute, akses) =>
            {
                if (!lookup.TryGetValue(attribute.nama, out var aksesList))
                {
                    aksesList = new List<DashboardAkses>();
                    lookup[attribute.nama] = aksesList;
                }

                if (akses != null)
                {
                    aksesList.Add(akses);
                }

                return attribute;
            },
            splitOn: "DashboardAksesId"
        );

        return lookup;
    }
}
