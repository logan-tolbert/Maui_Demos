using CommunityToolkit.Maui;
using System.Windows.Input;

namespace MauiDemos.ViewModels;

public partial class KeypadViewModel : PopupViewModel
{
    #region Internal Properties
    string _entry = "0";
    public string Entry
    {

        get => _entry;
        set
        {
            if (SetProperty(ref _entry, value))
            {
                // Ensure command CanExecute states update when Entry changes externally
                RefreshCanExecutes();
            }
        }
    }
    #endregion

    #region Commands
    public ICommand ClearCommand { private set; get; }

    public ICommand BackspaceCommand { private set; get; }

    public ICommand DigitCommand { private set; get; }

    public ICommand CloseCommand { private set; get; }

    #endregion

    #region Initialization
    public KeypadViewModel(IPopupService popupService) : base(popupService)
    {
       
        Name = nameof(KeypadViewModel);

        ClearCommand = new Command(
            execute: () =>
            {
                Entry = "0";
            });

        BackspaceCommand = new Command(
            execute: () =>
            {
                // Guard against empty entry and handle single-character entries
                if (string.IsNullOrEmpty(Entry) || Entry == "0")
                    return;

                if (Entry.Length == 1)
                {
                    Entry = "0";
                }
                else
                {
                    Entry = Entry.Substring(0, Entry.Length - 1);
                }
            },
            canExecute: () =>
            {
                // Only enable backspace when there's something to remove (not "0" and not empty)
                return !string.IsNullOrEmpty(Entry) && Entry != "0";
            });

        DigitCommand = new Command<string>(
            execute: (string arg) =>
            {
                Entry += arg;
                if (Entry.StartsWith("0") && !Entry.StartsWith("0."))
                {
                    Entry = Entry.Substring(1);
                }
            },
            canExecute: (string arg) =>
            {
                return !(arg == "." && Entry.Contains('.'));
            });

        CloseCommand = new Command(
            execute:async () =>
            {
                await OnCancel(Entry);
            });
    }

    #endregion

    #region Helpers

    void RefreshCanExecutes()
    {
        ((Command)BackspaceCommand).ChangeCanExecute();
        ((Command)DigitCommand).ChangeCanExecute();
    }

    #endregion
}

