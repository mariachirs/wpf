using AutoMapper;
using SuiviNeqWpfCrud.Domain.Models;

namespace SuiviNeqWpfCrud.Domain.Mapping;

public sealed class OrganisationProfile : Profile
{
    public OrganisationProfile()
    {
        CreateMap<OrganisationSnapshotDto, OrganisationSnapshotVm>()
            .ForMember(d => d.CodeAcces, o => o.MapFrom(s => s.CodeAcces ?? ""))
            //.ForMember(d => d.ID_Demande_Code_Acces, o => o.MapFrom(s => s.ID_Demande_Code_Acces?.ToString() ?? ""))
            .ForMember(d => d.Statut_Demande_Code_Acces, o => o.MapFrom(s => s.Statut_Demande_Code_Acces ?? ""))
            .ForMember(d => d.CodeStatutOrganisation, o => o.MapFrom(s => s.CodeStatutOrganisation ?? ""))
            .ForMember(d => d.Statut_Organisation, o => o.MapFrom(s => s.Statut_Organisation ?? ""))
            .ForMember(d => d.CodeTypeEtapeAdministrative, o => o.MapFrom(s => s.CodeTypeEtapeAdministrative ?? ""))
            .ForMember(d => d.Etape_Administrative, o => o.MapFrom(s => s.Etape_Administrative ?? ""))
            .ForMember(d => d.CodeStatutAdministratif, o => o.MapFrom(s => s.CodeStatutAdministratif ?? ""))
            .ForMember(d => d.Statut_Administratif, o => o.MapFrom(s => s.Statut_Administratif ?? ""))
            //ForMember(d => d.DossierId, o => o.MapFrom(s => s.DossierId?.ToString() ?? ""))
            .ForMember(d => d.CodeStatutDossier, o => o.MapFrom(s => s.CodeStatutDossier ?? ""))
            .ForMember(d => d.Statut_Dossier, o => o.MapFrom(s => s.Statut_Dossier ?? ""));
    }
}
