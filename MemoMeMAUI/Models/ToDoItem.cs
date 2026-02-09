using Realms;

namespace MemoMe.Models;

public enum ToDoItemPriorityLevel
{
    Low,
    Medium,
    High,
    Critical
}

public class ToDoItem : RealmObject
{
    [PrimaryKey, Indexed]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, Indexed] 
    public string Name { get; set; } = "Name";

    public string Notes { get; set; } = "Description";

    public IList<FileEntry> Attachments { get; } = [];
    
    public bool IsDone { get; set; } = false;   

    public DateTimeOffset CompleteBy { get; set; }  = DateTimeOffset.Now;
    
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

    public int Priority { get; set; } = (int)ToDoItemPriorityLevel.Medium;
    
    private bool _isSelected;
    
    [Ignored]
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                RaisePropertyChanged(nameof(IsSelected));
            }
        }
    }

    public bool IsOverdue => CompleteBy < DateTimeOffset.Now && !IsDone;
    
    protected override void OnPropertyChanged(string propertyName)
    {
        base.OnPropertyChanged(propertyName);
        
        if (propertyName == nameof(IsDone))
        {
            RaisePropertyChanged(nameof(IsOverdue));
        }
    }
}
