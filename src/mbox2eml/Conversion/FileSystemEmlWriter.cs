using System.Text;

internal sealed class FileSystemEmlWriter(ProgramOptions options) : IEmlWriter
{
    private readonly ProgramOptions _options = options;

    public async Task WriteAsync(
        ParsedMessage message,
        string outputDirectory,
        bool recreateFoldersFromGmailLabels,
        CancellationToken cancellationToken = default)
    {
        var fileName = $"{message.SequenceNumber.ToString().PadLeft(_options.FileNamePadding, '0')}.eml";
        var labelFolders = ResolveOutputFolders(outputDirectory, message.GmailLabels, recreateFoldersFromGmailLabels);

        foreach (var folder in labelFolders)
        {
            Directory.CreateDirectory(folder);
            var path = Path.Combine(folder, fileName);
            await File.WriteAllTextAsync(path, message.RawContent, Encoding.UTF8, cancellationToken);
        }
    }

    private static IReadOnlyList<string> ResolveOutputFolders(
        string outputDirectory,
        IReadOnlyList<string> labels,
        bool recreateFoldersFromGmailLabels)
    {
        if (!recreateFoldersFromGmailLabels || labels.Count == 0)
        {
            return [outputDirectory];
        }

        return labels
            .Select(SanitizeLabelPath)
            .Where(static path => !string.IsNullOrWhiteSpace(path))
            .Select(labelPath => Path.Combine(outputDirectory, labelPath))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static string SanitizeLabelPath(string rawLabel)
    {
        var parts = rawLabel
            .Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(static segment =>
            {
                var invalidCharacters = Path.GetInvalidFileNameChars();
                var cleaned = new string(segment
                    .Select(character => invalidCharacters.Contains(character) ? '_' : character)
                    .ToArray());

                return cleaned.Trim();
            })
            .Where(static value => !string.IsNullOrWhiteSpace(value))
            .ToArray();

        if (parts.Length == 0)
        {
            return string.Empty;
        }

        return Path.Combine(parts);
    }
}
