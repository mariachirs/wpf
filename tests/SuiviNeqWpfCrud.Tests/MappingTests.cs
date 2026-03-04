using AutoMapper;
using SuiviNeqWpfCrud.Domain.Mapping;
using Xunit;

namespace SuiviNeqWpfCrud.Tests;

public sealed class MappingTests
{
    [Fact]
    public void AutoMapper_Config_IsValid()
    {
        var cfg = new MapperConfiguration(c => c.AddProfile<OrganisationProfile>());
        cfg.AssertConfigurationIsValid();
    }
}
