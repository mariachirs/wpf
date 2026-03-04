using AutoMapper;
using NSubstitute;
using SuiviNeqWpfCrud.Application.Interfaces;
using SuiviNeqWpfCrud.Application.Services;
using SuiviNeqWpfCrud.Domain.Mapping;
using SuiviNeqWpfCrud.Domain.Models;
using Xunit;

namespace SuiviNeqWpfCrud.Tests;

public sealed class OrganisationSnapshotServiceTests
{
    [Fact]
    public async Task GetByNeqAsync_Maps_Dto_To_Vm()
    {
        var repo = Substitute.For<IOrganisationSnapshotRepository>();
        repo.GetByNeqAsync("12345", Arg.Any<CancellationToken>())
            .Returns(new OrganisationSnapshotDto
            {
                OrganisationId = 10,
                NEQ = "12345",
                NomOrganisation = "Test",
                CodeAcces = null,
                DossierId = 55
            });

        var mapper = new Mapper(new MapperConfiguration(c => c.AddProfile<OrganisationProfile>()));
        var svc = new OrganisationSnapshotService(repo, mapper);

        var vm = await svc.GetByNeqAsync("12345", CancellationToken.None);

        Assert.NotNull(vm);
        Assert.Equal("12345", vm!.NEQ);
        Assert.Equal("55", vm.DossierId);
        Assert.Equal("", vm.CodeAcces);
    }

    [Fact]
    public async Task GetByNeqAsync_ReturnsNull_WhenInvalid()
    {
        var repo = Substitute.For<IOrganisationSnapshotRepository>();
        var mapper = new Mapper(new MapperConfiguration(c => c.AddProfile<OrganisationProfile>()));
        var svc = new OrganisationSnapshotService(repo, mapper);

        var vm = await svc.GetByNeqAsync("12", CancellationToken.None);

        Assert.Null(vm);
        await repo.DidNotReceiveWithAnyArgs().GetByNeqAsync(default!, default);
    }
}
