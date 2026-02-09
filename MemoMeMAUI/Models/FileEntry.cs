using Realms;

namespace MemoMe.Models;

public class FileEntry : RealmObject
{
    [PrimaryKey, Indexed]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string FileName { get; set; }

    [Required]
    public string FilePath { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;
}