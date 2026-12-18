using System.Text;

namespace AnimalRPG.Core;

public sealed record LoadedLineage(LineageSave Save, bool RecoveredFromBackup);

// Local storage only. Replacing a same-directory temporary file keeps the
// previous save intact until the complete, validated replacement is ready.
public sealed class LineageFileStore(string path, LineageRules? rules = null)
{
    public const long MaxFileBytes = 8 * 1024 * 1024;
    private readonly string _path = Path.GetFullPath(path);
    private readonly LineageRules _rules = rules ?? new LineageRules();
    public string BackupPath => _path + ".bak";
    public bool Exists => File.Exists(_path) || File.Exists(BackupPath);

    public void Save(LineageSave save)
    {
        var json = save.ToJson();
        LineageSave.FromJson(json, _rules);
        var bytes = Encoding.UTF8.GetBytes(json);
        if (bytes.Length > MaxFileBytes) throw new InvalidDataException("Lineage save is too large.");
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var temp = _path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes);
                stream.Flush(flushToDisk: true);
            }
            var preserveMain = false;
            if (File.Exists(_path))
            {
                try { Read(_path); preserveMain = true; }
                catch (InvalidDataException) { /* Preserve the existing backup if the main file is corrupt. */ }
            }
            if (preserveMain) File.Replace(temp, _path, BackupPath);
            else File.Move(temp, _path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    public LoadedLineage Load()
    {
        try { return new LoadedLineage(Read(_path), false); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            // NotSupportedException is intentionally not recoverable here.
            // A future format must be opened with a compatible application.
            try { return new LoadedLineage(Read(BackupPath), true); }
            catch (Exception backupError) when (backupError is IOException or UnauthorizedAccessException or InvalidDataException)
            { throw new InvalidDataException("Neither the lineage save nor its backup could be loaded.", new AggregateException(e, backupError)); }
        }
    }

    private LineageSave Read(string filename)
    {
        using var stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length > MaxFileBytes) throw new InvalidDataException("Lineage save is too large.");
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return LineageSave.FromJson(reader.ReadToEnd(), _rules);
    }
}
