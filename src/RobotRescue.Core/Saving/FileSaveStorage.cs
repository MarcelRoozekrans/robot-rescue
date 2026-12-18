namespace RobotRescue.Core.Saving;

/// <summary>Keeps the save in one file. Writes go to a temporary file first and replace the save in one step.</summary>
public sealed class FileSaveStorage(string path) : ISaveStorage
{
    public string? Read() => File.Exists(path) ? File.ReadAllText(path) : null;

    public void Write(string text)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var temporary = path + ".tmp";
        File.WriteAllText(temporary, text);
        File.Move(temporary, path, overwrite: true);
    }

    public void SetAsideUnusable()
    {
        if (File.Exists(path))
        {
            File.Move(path, path + ".broken", overwrite: true);
        }
    }
}
