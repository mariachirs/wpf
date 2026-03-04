using AutoMapper;
using SuiviNeqWpfCrud.Application.Interfaces;
using SuiviNeqWpfCrud.Domain.Models;

namespace SuiviNeqWpfCrud.Application.Services;

public sealed class OrganisationSnapshotService : IOrganisationSnapshotService
{
    private readonly IOrganisationSnapshotRepository _repo;
    private readonly IMapper _mapper;

    public OrganisationSnapshotService(IOrganisationSnapshotRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<OrganisationSnapshotVm?> GetByNeqAsync(string neq, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(neq))
            return null;

        var clean = new string(neq.Trim().Where(char.IsDigit).ToArray());
        if (clean.Length < 5) return null;

        var dto = await _repo.GetByNeqAsync(clean, ct);
        return dto is null ? null : _mapper.Map<OrganisationSnapshotVm>(dto);
    }
}
