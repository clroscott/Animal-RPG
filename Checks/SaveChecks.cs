using System.Text.Json.Nodes;
using AnimalRPG.Core;

internal static class SaveChecks
{
    public static void Run(LineageSave valid)
    {
        var original = valid.ToJson();
        Invalid("{", "Truncated JSON");
        Invalid("{\"Version\":1,\"Ancestors\":[],\"Current\":{},\"CustomizationBaseline\":null}", "Missing character fields must not fabricate defaults");
        foreach (var field in new[] { "Id", "ParentId", "Name", "Generation", "AppearanceSeed", "Hue", "Affinities", "Features", "Skills" })
            Mutate(original, root => root["Current"]!.AsObject().Remove(field), "Required character field: " + field);
        Mutate(original, root => root["Ancestors"] = null, "Null ancestor list");
        Mutate(original, root => root["Ancestors"]![0] = null, "Null ancestor");
        Mutate(original, root => root["Current"]!["Id"] = Guid.Empty.ToString(), "Empty identity");
        Mutate(original, root => root["Current"]!["Id"] = valid.Ancestors[0].Id.ToString(), "Duplicate identity");
        Mutate(original, root => root["Current"]!["ParentId"] = Guid.NewGuid().ToString(), "Broken parent link");
        Mutate(original, root => root["Current"]!["Generation"] = 99, "Generation gap");
        Mutate(original, root => root["Current"]!["AppearanceSeed"] = -1, "Invalid appearance seed");
        Mutate(original, root => root["Current"]!["Skills"]![" "] = 5, "Empty skill identifier");
        Mutate(original, root => root["CustomizationBaseline"] = null, "Missing heir baseline");
        Mutate(original, root => root["CustomizationBaseline"]!["ParentId"] = Guid.NewGuid().ToString(), "Mismatched baseline parent");
        var baselineValue = valid.CustomizationBaseline!.Features[0];
        Mutate(original, root => root["Current"]!["Features"]![0] = baselineValue < 50 ? baselineValue + 30 : baselineValue - 30, "Out-of-range heir customization");
        var baselineHue = valid.CustomizationBaseline.Hue;
        Mutate(original, root => root["Current"]!["Hue"] = baselineHue < .5f ? baselineHue + .3f : baselineHue - .3f, "Out-of-range heir colour");

        // Exercise actual local file operations, including replacement and recovery.
        // This unique directory belongs only to this test; player saves are untouched.
        var directory = Path.Combine(Path.GetTempPath(), "AnimalRPG-checks-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var path = Path.Combine(directory, "lineage.json");
            var store = new LineageFileStore(path);
            store.Save(valid);
            Check(store.Load().Save.ToJson() == original, "Initial file round trip");
            var next = LineageSave.FromJson(original);
            next.Current.Name = "Next name";
            store.Save(next);
            Check(store.Load().Save.Current.Name == "Next name", "Replacement file round trip");
            Check(LineageSave.FromJson(File.ReadAllText(store.BackupPath)).ToJson() == original, "Previous save preserved as backup");
            var preserved = File.ReadAllText(path);
            next.Current.Id = Guid.Empty;
            Throws<InvalidDataException>(() => store.Save(next), "Invalid new save rejected");
            Check(File.ReadAllText(path) == preserved, "Invalid save cannot truncate the existing save");

            File.WriteAllText(path, "{");
            var recovered = store.Load();
            Check(recovered.RecoveredFromBackup && recovered.Save.ToJson() == original, "Corrupt primary recovers the prior valid save");
            var backup = File.ReadAllText(store.BackupPath);
            store.Save(recovered.Save);
            Check(File.ReadAllText(store.BackupPath) == backup, "Saving after recovery does not replace the good backup with corruption");
            File.Delete(path);
            Check(store.Load().RecoveredFromBackup, "Missing primary recovers backup");

            const string future = "{\"Version\":999}";
            File.WriteAllText(path, future);
            Throws<NotSupportedException>(() => store.Load(), "A newer format must not silently fall back to old data");
            Throws<NotSupportedException>(() => store.Save(valid), "A newer format must not be overwritten");
            Check(File.ReadAllText(path) == future && File.ReadAllText(store.BackupPath) == backup, "Future main and previous backup remain unchanged");
            Check(!Directory.EnumerateFiles(directory, "*.tmp").Any(), "Failed replacement cleans its temporary file");

            File.WriteAllText(path, "{");
            File.WriteAllText(store.BackupPath, "{");
            Throws<InvalidDataException>(() => store.Load(), "Both invalid copies report failure");
            var oversized = Path.Combine(directory, "oversized.json");
            using (var stream = File.Create(oversized)) stream.SetLength(LineageFileStore.MaxFileBytes + 1);
            Throws<InvalidDataException>(() => new LineageFileStore(oversized).Load(), "Oversized file rejected before reading its contents");
        }
        finally
        {
            foreach (var file in Directory.EnumerateFiles(directory)) File.Delete(file);
            Directory.Delete(directory); // Non-recursive; this test creates no subdirectories.
        }
    }

    private static void Mutate(string json, Action<JsonObject> edit, string name)
    {
        var root = JsonNode.Parse(json)!.AsObject(); edit(root); Invalid(root.ToJsonString(), name);
    }
    private static void Invalid(string json, string name) => Throws<InvalidDataException>(() => LineageSave.FromJson(json), name);
    private static void Check(bool pass, string name) { if (!pass) throw new Exception("FAIL: " + name); }
    private static void Throws<T>(Action action, string name) where T : Exception
    {
        try { action(); } catch (T) { return; }
        throw new Exception("FAIL: " + name);
    }
}
