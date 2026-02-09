using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MemoMe.Models;
using MemoMe.Views;

namespace MemoMe.ViewModels;

public partial class SettingsViewModel : ObservableObject 
{
    [ObservableProperty]
    public partial bool IsDarkMode { get; set; } = Application.Current!.RequestedTheme == AppTheme.Dark;
    
    partial void OnIsDarkModeChanged(bool value)
    {
        Application.Current!.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
    }
    
    [ObservableProperty]
    public partial bool IsBioAuthEnabled { get; set; } = Preferences.Get("BiometricsEnabled", false);

    partial void OnIsBioAuthEnabledChanged(bool value)
    {
        Preferences.Set("BiometricsEnabled", value);
    }
    
    [RelayCommand]
    private async Task GoToWelcomeAsync()
    {
        await Shell.Current.GoToAsync(nameof(WelcomePage));
    }

    [RelayCommand]
    private async Task GenerateDataAsync()
    {
        Random random = new();

        List<ToDoItem> ToDoItemList = [];
        
        for (var i = 0; i < 10; i++)
        {
            ToDoItemList.Add(new ToDoItem
            {
                Name = "Name #" + random.Next(),
                Notes = "Note #" + random.Next(),
                IsDone = random.NextDouble() > 0.5,
                CompleteBy = DateTime.Now + TimeSpan.FromDays(random.Next(-1, 3)),
                Priority = random.Next(Enum.GetNames<ToDoItemPriorityLevel>().Length)
            });
        }

        await MauiProgram.RealmInstance.WriteAsync(() => MauiProgram.RealmInstance.Add(ToDoItemList));
    }

    [RelayCommand]
    private async Task ResetDataAsync()
    {
        await MauiProgram.RealmInstance.WriteAsync(() => MauiProgram.RealmInstance.RemoveAll());
    }
}
