using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core;
using MauiDemos.ViewModels;

namespace MauiDemos
{
    public partial class MainPage : ContentPage
    {
        readonly IPopupService _popupService;
        public MainPage(IPopupService popupService)
        {
            InitializeComponent();
            _popupService = popupService;
        }

        private async void OnButtonClicked(object sender, EventArgs e)
        {
            IPopupResult popupResult = await _popupService.ShowPopupAsync<KeypadViewModel>(Shell.Current);

            var result = (popupResult as IPopupResult<string>)?.Result;

            CounterBtn.Text = !string.IsNullOrEmpty(result) || result == "0" ? result : "Click me";
            
        }
    }
}
