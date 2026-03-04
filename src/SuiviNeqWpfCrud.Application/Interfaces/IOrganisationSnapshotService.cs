using SuiviNeqWpfCrud.Domain.Models;

namespace SuiviNeqWpfCrud.Application.Interfaces;

public interface IOrganisationSnapshotService
{
    Task<OrganisationSnapshotVm?> GetByNeqAsync(string neq, CancellationToken ct);
}
