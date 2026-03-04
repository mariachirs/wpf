using Dapper;
using Microsoft.Data.SqlClient;
using SuiviNeqWpfCrud.Application.Interfaces;
using SuiviNeqWpfCrud.Domain.Models;

namespace SuiviNeqWpfCrud.Infrastructure.Repositories;

public sealed class OrganisationSnapshotRepository : IOrganisationSnapshotRepository
{
    private readonly string _connectionString;

    public OrganisationSnapshotRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<OrganisationSnapshotDto?> GetByNeqAsync(string neq, CancellationToken ct)
    {
        // Ajuste conforme teu schema real.
        const string sql = @"
SELECT
    o.OrganisationId,
    o.NEQ,
    o.NomOrganisation,

    o.CodeAcces,
    o.ID_Demande_Code_Acces,
    o.Statut_Demande_Code_Acces,

    o.CodeStatutOrganisation,
    o.Statut_Organisation,

    o.CodeTypeEtapeAdministrative,
    o.Etape_Administrative,

    o.CodeStatutAdministratif,
    o.Statut_Administratif,

    d.DossierId,
    d.CodeStatutDossier,
    d.Statut_Dossier
FROM dbo.Organisation o
LEFT JOIN dbo.Dossier d ON d.OrganisationId = o.OrganisationId
WHERE o.NEQ = @neq;";

        await using var conn = new SqlConnection(_connectionString);
        return await conn.QueryFirstOrDefaultAsync<OrganisationSnapshotDto>(
            new CommandDefinition(sql, new { neq }, cancellationToken: ct));
    }
}
