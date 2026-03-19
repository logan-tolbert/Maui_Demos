using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core;

namespace MauiDemos.ViewModels;

public partial class PopupViewModel(IPopupService popupService) : BaseViewModel
{
    protected dynamic popupService = popupService;

    private string? _name;
    public string? Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    protected async Task OnCancel()
    {
        await popupService.ClosePopupAsync(Shell.Current);
    }

    protected async Task<IPopupResult<T>?> OnCancel<T>(T? result)
    {
        return await popupService.ClosePopupAsync(Shell.Current, result) as IPopupResult<T>;
    }
}
