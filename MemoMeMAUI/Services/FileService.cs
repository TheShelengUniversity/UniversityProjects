using FileSystem = Microsoft.Maui.Storage.FileSystem;

namespace MemoMe.Services;

using System.IO.Compression;

public interface IFileService
{
    string GetBaseDirectory();
    Task<string> SaveFileToAppDirectory(FileResult file);
    Task<Stream> GetFileStream(string relativePath);
    Task<bool> DeleteFile(string relativePath);
}

public class FileService : IFileService
{
    public readonly string _baseDirectory;
    
    public FileService()
    {
        _baseDirectory = Path.Combine(FileSystem.AppDataDirectory, "Files");
        
        if (!Directory.Exists(_baseDirectory))
        {
            Directory.CreateDirectory(_baseDirectory);
        }
    }

    public string GetBaseDirectory()
    {
        return _baseDirectory;
    }
    
    public async Task<string> SaveFileToAppDirectory(FileResult file)
    {
        try
        {
            // Create a unique file name
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(_baseDirectory, fileName);
            
            // Copy the file
            await using var stream = await file.OpenReadAsync();
            await using var newStream = File.Create(filePath);
            await stream.CopyToAsync(newStream);
            
            // Return the relative path
            return fileName;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return null;
        }
    }
    
    public async Task<Stream> GetFileStream(string relativePath)
    {
        var fullPath = Path.Combine(_baseDirectory, relativePath);
        return await Task.FromResult(File.OpenRead(fullPath));
    }
    
    public async Task<bool> DeleteFile(string relativePath)
    {
        try
        {
            var fullPath = Path.Combine(_baseDirectory, relativePath);
            File.Delete(fullPath);
            return await Task.FromResult(true);
        }
        catch
        {
            return await Task.FromResult(false);
        }
    }
    
    
}