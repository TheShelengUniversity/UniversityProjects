using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MemoMe.Models;
using MemoMe.ViewModels;

namespace MemoMe.Views;

public partial class EditTodoItemPage : ContentPage
{
    public EditTodoItemPage(EditTodoItemViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}