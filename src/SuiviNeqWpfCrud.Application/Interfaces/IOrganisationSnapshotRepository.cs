using SuiviNeqWpfCrud.Domain.Models;

namespace SuiviNeqWpfCrud.Application.Interfaces;

public interface IOrganisationSnapshotRepository
{
    Task<OrganisationSnapshotDto?> GetByNeqAsync(string neq, CancellationToken ct);
}
