using CommunityToolkit.Maui.Core.Platform;
using CommunityToolkit.Maui.Core;
using static MemoMe.ToastService;
using System.ComponentModel;
using MemoMe.Models;

namespace MemoMe.Views;

public partial class TodoListPage : ContentPage, INotifyPropertyChanged
{
    public TodoListPage()
    {
        InitializeComponent();
    }
}
