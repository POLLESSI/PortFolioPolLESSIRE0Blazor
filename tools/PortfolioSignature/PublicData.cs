using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

internal static class PublicData
{
    internal static readonly string[] Names = [
        "certifications.json", "contacts.json", "educations.json", "experiences.json",
        "interests.json", "languages.json", "projects.json", "skills.json"
    ];

    private static byte[] PublicContact(byte[] input)
    {
        using var doc = JsonDocument.Parse(input);
        var rows = doc.RootElement.EnumerateArray()
            .Where(x => x.GetProperty("Id").GetInt32() == 1 &&
                string.Equals(x.GetProperty("Name").GetString(), "Pol Lessire", StringComparison.OrdinalIgnoreCase))
            .Select(x => new { Id = 1, Name = x.GetProperty("Name").GetString(),
                Email = x.GetProperty("Email").GetString() ?? "", Phone = "" }).ToArray();
        if (rows.Length > 1) throw new InvalidDataException("Contact dupliqué.");
        return JsonSerializer.SerializeToUtf8Bytes(rows);
    }

    // Same public bytes on Windows (CRLF) and on the Linux runner.
    internal static Dictionary<string,byte[]> Project(string directory)
    {
        var result = new Dictionary<string,byte[]>();
        var utf8 = new UTF8Encoding(false, true);
        foreach (var name in Names)
        {
            string path = Path.Combine(directory, name);
            string text = File.ReadAllText(path, utf8).Replace("\r\n", "\n");
            var bytes = utf8.GetBytes(text);
            using var json = JsonDocument.Parse(bytes);
            if (json.RootElement.ValueKind != JsonValueKind.Array)
                throw new InvalidDataException($"Tableau attendu dans {name}.");
            result[name] = name == "contacts.json" ? PublicContact(bytes) : bytes;
        }
        return result;
    }

    internal static byte[] Manifest(Dictionary<string,byte[]> files)
    {
        var text = new StringBuilder("POLLESSI/PortFolioPolLESSIRE0Blazor:pages:data:v1:SHA384\n");
        foreach (var name in Names)
            text.Append(name).Append(' ').Append(Convert.ToHexString(SHA384.HashData(files[name]))).Append('\n');
        return Encoding.UTF8.GetBytes(text.ToString());
    }

    internal static byte[] BinaryManifest(string file)
    {
        using var stream = File.OpenRead(file);
        return Encoding.UTF8.GetBytes("POLLESSI/PortFolioPolLESSIRE0Blazor:binary:v1:SHA384\n" +
            Convert.ToHexString(SHA384.HashData(stream)) + "\n");
    }

    internal static void Prepare(Dictionary<string,byte[]> files, string output)
    {
        if (Directory.Exists(output)) throw new IOException("La destination temporaire doit être nouvelle.");
        Directory.CreateDirectory(output);
        foreach (var name in Names) File.WriteAllBytes(Path.Combine(output, name), files[name]);
    }

    internal static Dictionary<string,byte[]> Published(string directory)
    {
        var allowed = Names.SelectMany(n => new[]{n,n+".br",n+".gz"}).ToHashSet(StringComparer.Ordinal);
        foreach (string entry in Directory.EnumerateFileSystemEntries(directory))
            if (!allowed.Contains(Path.GetFileName(entry)) ||
                (File.GetAttributes(entry) & (FileAttributes.Directory|FileAttributes.ReparsePoint)) != 0)
                throw new InvalidDataException("Fichier inattendu dans les données publiées.");
        var files = new Dictionary<string,byte[]>();
        foreach (string name in Names)
        {
            string path = Path.Combine(directory, name);
            var bytes = files[name] = File.ReadAllBytes(path);
            foreach (var ext in new[]{".br",".gz"})
            {
                if (!File.Exists(path+ext)) continue;
                using var compressed = File.OpenRead(path+ext);
                using Stream decoded = ext == ".br" ? new BrotliStream(compressed, CompressionMode.Decompress)
                    : new GZipStream(compressed, CompressionMode.Decompress);
                byte[] copy = new byte[bytes.Length];
                decoded.ReadExactly(copy);
                if (decoded.ReadByte() != -1 || !bytes.AsSpan().SequenceEqual(copy))
                    throw new InvalidDataException($"Copie compressée différente pour {name}{ext}.");
            }
        }
        return files;
    }
}
