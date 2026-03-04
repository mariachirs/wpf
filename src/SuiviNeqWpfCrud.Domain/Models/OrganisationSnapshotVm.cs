namespace SuiviNeqWpfCrud.Domain.Models;

public sealed class OrganisationSnapshotVm
{
    public int OrganisationId { get; set; }
    public string NEQ { get; set; } = "";
    public string NomOrganisation { get; set; } = "";

    public string CodeAcces { get; set; } = "";
    public string ID_Demande_Code_Acces { get; set; } = "";
    public string Statut_Demande_Code_Acces { get; set; } = "";

    public string CodeStatutOrganisation { get; set; } = "";
    public string Statut_Organisation { get; set; } = "";

    public string CodeTypeEtapeAdministrative { get; set; } = "";
    public string Etape_Administrative { get; set; } = "";

    public string CodeStatutAdministratif { get; set; } = "";
    public string Statut_Administratif { get; set; } = "";

    public string DossierId { get; set; } = "";
    public string CodeStatutDossier { get; set; } = "";
    public string Statut_Dossier { get; set; } = "";
}
