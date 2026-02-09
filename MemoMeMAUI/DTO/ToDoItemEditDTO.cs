using System.Collections.ObjectModel;
using MemoMe.Models;

namespace MemoMe.DTO;

public class ToDoItemEditDTO
{
    public string Name { get; set; }

    public string Notes { get; set; }

    public ObservableCollection<FileEntry> Attachments { get; }
    
    public bool IsDone { get; set; }

    public DateTime CompleteBy { get; set; }

    public int Priority { get; set; }

    public ToDoItemEditDTO(ToDoItem item)
    {
        Name = item.Name;
        Notes = item.Notes;
        Attachments = new ObservableCollection<FileEntry>(item.Attachments);
        IsDone = item.IsDone;
        CompleteBy = item.CompleteBy.DateTime;
        Priority = item.Priority;
    }
}