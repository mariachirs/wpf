using SuiviNeqWpfCrud.Application.Interfaces;
using SuiviNeqWpfCrud.Domain.Models;

namespace SuiviNeqWpfCrud.Wpf.ViewModels;

public sealed class SuiviNeqViewModel : NotifyBase
{
    private readonly IOrganisationSnapshotService _service;

    private string _neq = "";
    public string Neq
    {
        get => _neq;
        set
        {
            if (Set(ref _neq, value))
                SearchCommand.RaiseCanExecuteChanged();
        }
    }

    private OrganisationSnapshotVm? _result;
    public OrganisationSnapshotVm? Result
    {
        get => _result;
        private set => Set(ref _result, value);
    }

    private string _status = "Prêt.";
    public string Status
    {
        get => _status;
        private set => Set(ref _status, value);
    }

    public AsyncRelayCommand SearchCommand { get; }

    public SuiviNeqViewModel(IOrganisationSnapshotService service)
    {
        _service = service;
        SearchCommand = new AsyncRelayCommand(SearchAsync, () => !string.IsNullOrWhiteSpace(Neq));
    }

    private async Task SearchAsync()
    {
        Status = "Recherche...";
        Result = null;

        try
        {
            var vm = await _service.GetByNeqAsync(Neq, CancellationToken.None);
            Result = vm;
            Status = vm is null ? "Aucun résultat." : "OK";
        }
        catch (Exception ex)
        {
            Status = "Erreur: " + ex.Message;
        }
    }
}
