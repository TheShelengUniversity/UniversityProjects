using System.Collections.Specialized;
using System.Diagnostics;
using System.Timers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MemoMe.Models;
using MemoMe.Views;
using Realms;
using Timer = System.Timers.Timer;

namespace MemoMe.ViewModels;

public partial class TodoListViewModel : ObservableObject
{
    [ObservableProperty]
    public partial List<ToDoItem> ToDoItemsList { get; private set; }
    
    private IRealmCollection<ToDoItem> ToDoItemsRealmCollection;
    
    public TodoListViewModel() 
    {
        ToDoItemsRealmCollection = MauiProgram.RealmInstance.All<ToDoItem>().AsRealmCollection();
        ToDoItemsList = MauiProgram.RealmInstance.All<ToDoItem>()
            .OrderBy(item => item.IsDone)
            .ThenBy(item => item.CompleteBy)
            .ToList();
        
        ToDoItemsRealmCollection.CollectionChanged += (sender, args) =>
        {
            ToDoItemsList = MauiProgram.RealmInstance.All<ToDoItem>()
                .OrderBy(item => item.IsDone)
                .ThenBy(item => item.CompleteBy)
                .ToList();
        };
    }
    
    [RelayCommand]
    private async Task EditItem(ToDoItem item)
    {
        await Shell.Current.GoToAsync(nameof(EditTodoItemPage), new ShellNavigationQueryParameters
        {
            { "ToDoItemOriginal", item }
        });
    }
    
    [RelayCommand]
    private async Task UnselectAllItems()
    {
        foreach (var Item in ToDoItemsList)
        {
            Item.IsSelected = false;
        }
    }
    
    [RelayCommand]
    private async Task DoneSelectedItems()
    {
        foreach (var Item in ToDoItemsList.Where(Item => Item.IsSelected))
        {
            Item.IsSelected = false;
            await MauiProgram.RealmInstance.WriteAsync(() => Item.IsDone = true);
        }

        UnselectAllItems();
    }
    
    [RelayCommand]
    private async Task DeleteSelectedItems()
    {
        await MauiProgram.RealmInstance.WriteAsync(() =>
        {
            foreach (var Item in ToDoItemsList.Where(Item => Item.IsSelected))
            {
                MauiProgram.RealmInstance.Remove(Item);
            }
        });
    }
    
    [RelayCommand]
    private async Task CreateNewItem()
    {
        await Shell.Current.GoToAsync(nameof(EditTodoItemPage), new ShellNavigationQueryParameters
        {
            { "CreateNewItem", true }
        });
    }
    
    private Timer _searchByNameTimer;
    
    [RelayCommand]
    private async Task SearchByName(string searchQuery)
    {
        _searchByNameTimer?.Stop();
        _searchByNameTimer?.Dispose();
        
        _searchByNameTimer = new Timer(1000); 
        _searchByNameTimer.AutoReset = false;
        _searchByNameTimer.Elapsed += async (object source, ElapsedEventArgs e) =>
        {
            try
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    ToDoItemsList = MauiProgram.RealmInstance.All<ToDoItem>()
                        .Where(item => item.Name.Contains(searchQuery))
                        .OrderBy(item => item.IsDone)
                        .ThenBy(item => item.CompleteBy)
                        .ToList();
                });
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                _searchByNameTimer?.Dispose();
                _searchByNameTimer = null;
            }
        };
        
        _searchByNameTimer.Start();
    }
}