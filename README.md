# SuiviNeqWpfCrud (WPF + SQL direto + AutoMapper + Testável)

## Rodar
1. Abra `SuiviNeqWpfCrud.sln` no VS 2022
2. Ajuste a string de conexão em `src/SuiviNeqWpfCrud.Wpf/App.xaml.cs`
3. (Opcional) Crie as tabelas de exemplo: `db/01_create_table.sql`
4. Build + Run

## Estrutura
- `Wpf`: Tela "Suivi NEQ" (buscar por NEQ, mostrar campos label/valor read-only)
- `Infrastructure`: Repository com SQL direto (Dapper)
- `Application`: Services + Interfaces (testável)
- `Domain`: DTO/VM + AutoMapper Profile
- `Tests`: Teste do mapping + teste do service com mock do repository

> Ajuste o SQL do repository conforme teu schema real.
