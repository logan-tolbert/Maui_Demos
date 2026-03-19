using CommunityToolkit.Maui.Views;
using MauiDemos.ViewModels;

namespace MauiDemos.Popups;

public partial class KeypadModal : Popup
{
    public KeypadModal(KeypadViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}