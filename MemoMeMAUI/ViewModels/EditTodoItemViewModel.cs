using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MemoMe.DTO;
using MemoMe.Models;
using MemoMe.Services;
using Realms;
using FileSystem = Microsoft.Maui.Storage.FileSystem;

namespace MemoMe.ViewModels;

[QueryProperty(nameof(CreateNewItem), "CreateNewItem")]
[QueryProperty(nameof(ToDoItemOriginal), "ToDoItemOriginal")]
public partial class EditTodoItemViewModel : ObservableObject
{
    private readonly IFileService _fileService;

    [ObservableProperty] 
    public partial bool CreateNewItem { get; set; } = false;
    
    [ObservableProperty] 
    public partial ToDoItem? ToDoItemOriginal { get; set; }

    partial void OnToDoItemOriginalChanged(ToDoItem value)
    {
        CurrentToDoItemPriority = ToDoItemPriorityLevels[value.Priority];
    }

    [ObservableProperty] public partial ToDoItemEditDTO ToDoItemEditable { get; set; }

    [ObservableProperty]
    public partial List<string> ToDoItemPriorityLevels { get; private set; } =
        [..Enum.GetNames<ToDoItemPriorityLevel>()];

    [ObservableProperty] public partial string CurrentToDoItemPriority { get; set; }


    public EditTodoItemViewModel(IFileService fileService)
    {
        _fileService = fileService;
    }

    [RelayCommand]
    private async Task InitializeDTO()
    {
        if (CreateNewItem)
        {
            ToDoItemOriginal = new ToDoItem();
        }
        
        ToDoItemEditable = new ToDoItemEditDTO(ToDoItemOriginal);
    }

    [RelayCommand]
    private async Task DeleteItem()
    {
        if (!CreateNewItem)
        {
            await MauiProgram.RealmInstance.WriteAsync(() =>
            {
                MauiProgram.RealmInstance.Remove(ToDoItemOriginal);
            });
        }

        Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task SaveItem()
    {
        await MauiProgram.RealmInstance.WriteAsync(() =>
        {
            ToDoItemOriginal.Name = ToDoItemEditable.Name;
            ToDoItemOriginal.Notes = ToDoItemEditable.Notes;
            ToDoItemOriginal.IsDone = ToDoItemEditable.IsDone;
            ToDoItemOriginal.CompleteBy = ToDoItemEditable.CompleteBy.AddDays(1);
            ToDoItemOriginal.Priority = ToDoItemEditable.Priority;

            ToDoItemOriginal.Attachments.Clear();
            foreach (var Attachment in ToDoItemEditable.Attachments)
            {
                ToDoItemOriginal.Attachments.Add(Attachment);
            }

            if (CreateNewItem)
            {
                MauiProgram.RealmInstance.Add(ToDoItemOriginal);
            }
        });


        Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task MakePhotoAndAdd()
    {
        try
        { 
            var status = await Permissions.RequestAsync<Permissions.Photos>();
            if (status != PermissionStatus.Granted) return;

            string action = "Выбрать из галереи";

            FileResult photo = await MediaPicker.CapturePhotoAsync();

            if (photo == null) return;

            var stream = await photo.OpenReadAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task AddFile()
    {
        try
        {
            var file = await FilePicker.Default.PickAsync();
            if (file == null) return;

            // Save the file and get the path
            var savedFilePath = await _fileService.SaveFileToAppDirectory(file);

            if (string.IsNullOrEmpty(savedFilePath))
                throw new Exception("Failed to save file");

            // Save to DB
            var newFile = await MauiProgram.RealmInstance.WriteAsync(() => MauiProgram.RealmInstance.Add(new FileEntry()
            {
                FileName = file.FileName,
                FilePath = savedFilePath
            }));

            ToDoItemEditable.Attachments.Add(newFile);

            OnPropertyChanged();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task OpenFile(FileEntry fileEntry)
    {
        try
        {
            string filePath = Path.Combine(_fileService.GetBaseDirectory(), fileEntry.FilePath);
            var file = new ReadOnlyFile(filePath);
            await Launcher.OpenAsync(new OpenFileRequest { File = file });
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }
    
    [RelayCommand]
    private async Task DeleteFile(FileEntry fileEntry)
    {
        if (await _fileService.DeleteFile(fileEntry.FilePath))
        {
            ToDoItemEditable.Attachments.Remove(fileEntry);
        }
    }

    [RelayCommand]
    private async Task ClearViewModelData()
    {
        foreach (var DTOAttachment in ToDoItemEditable.Attachments)
        {
            if (!ToDoItemOriginal.Attachments.Contains(DTOAttachment))
            {
                _fileService.DeleteFile(DTOAttachment.FilePath);
            }
        }
        
        CreateNewItem = false;
    }
}