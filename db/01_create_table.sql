CREATE TABLE dbo.Organisation (
    OrganisationId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    NEQ NVARCHAR(20) NOT NULL,
    NomOrganisation NVARCHAR(200) NOT NULL,
    CodeAcces NVARCHAR(50) NULL,
    ID_Demande_Code_Acces INT NULL,
    Statut_Demande_Code_Acces NVARCHAR(100) NULL,
    CodeStatutOrganisation NVARCHAR(50) NULL,
    Statut_Organisation NVARCHAR(100) NULL,
    CodeTypeEtapeAdministrative NVARCHAR(50) NULL,
    Etape_Administrative NVARCHAR(100) NULL,
    CodeStatutAdministratif NVARCHAR(50) NULL,
    Statut_Administratif NVARCHAR(100) NULL,
    DateHeureCreation DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.Dossier (
    DossierId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    OrganisationId INT NOT NULL,
    CodeStatutDossier NVARCHAR(50) NULL,
    Statut_Dossier NVARCHAR(100) NULL,
    CONSTRAINT FK_Dossier_Organisation FOREIGN KEY (OrganisationId) REFERENCES dbo.Organisation(OrganisationId)
);

INSERT INTO dbo.Organisation
(NEQ, NomOrganisation, CodeAcces, ID_Demande_Code_Acces, Statut_Demande_Code_Acces,
 CodeStatutOrganisation, Statut_Organisation, CodeTypeEtapeAdministrative, Etape_Administrative,
 CodeStatutAdministratif, Statut_Administratif)
VALUES
(N'1234567890', N'Organisation Demo', N'ABCD', 101, N'EN_COURS',
 N'ACT', N'Active', N'ETP1', N'Validation', N'ADM1', N'Conforme');

INSERT INTO dbo.Dossier (OrganisationId, CodeStatutDossier, Statut_Dossier)
VALUES (1, N'OUV', N'Ouvert');
