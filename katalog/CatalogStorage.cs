using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace katalog;

public static class CatalogStorage
{
    private const string DefaultDataPath = "dane/pozycje.txt";

    public static string ResolveDataPath()
    {
        if (File.Exists(DefaultDataPath))
            return DefaultDataPath;

        var nestedPath = Path.Combine("katalog", "dane", "pozycje.txt");
        if (File.Exists(nestedPath))
            return nestedPath;

        return DefaultDataPath;
    }

    public static List<CatalogItem> LoadItems()
    {
        var items = new List<CatalogItem>();
        var path = ResolveDataPath();

        if (!File.Exists(path))
            return items;

        foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
        {
            var item = ParseLine(line);
            if (item != null)
                items.Add(item);
        }

        return items;
    }

    public static void AppendItem(CatalogItem item)
    {
        var path = ResolveDataPath();
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var line = $"{item.Title};{item.Year};{item.Rating}{Environment.NewLine}";
        var prefix = NeedsLeadingNewLine(path) ? Environment.NewLine : string.Empty;
        File.AppendAllText(path, prefix + line, new UTF8Encoding(false));
    }

    private static bool NeedsLeadingNewLine(string path)
    {
        if (!File.Exists(path))
            return false;

        var content = File.ReadAllText(path, Encoding.UTF8);
        return content.Length > 0 && !content.EndsWith('\n');
    }

    private static CatalogItem? ParseLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return null;

        var parts = line.Split(';');
        if (parts.Length < 3)
            return null;

        var title = parts[0].Trim();
        if (string.IsNullOrEmpty(title))
            return null;

        if (!int.TryParse(parts[1].Trim(), out var year))
            return null;

        if (!int.TryParse(parts[2].Trim(), out var rating))
            return null;

        return new CatalogItem(title, year, rating);
    }
}
