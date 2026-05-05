using System.Runtime.CompilerServices;
using System.Text;

internal sealed class MboxMessageSplitter : IMboxMessageSplitter
{
    public async IAsyncEnumerable<ParsedMessage> SplitAsync(
        string mboxPath,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var stream = File.OpenRead(mboxPath);
        using var reader = new StreamReader(stream);

        var builder = new StringBuilder();
        var sequence = 0;
        var hasCurrentMessage = false;

        while (!reader.EndOfStream)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var line = await reader.ReadLineAsync(cancellationToken);
            if (line == null)
            {
                break;
            }

            if (line.StartsWith("From ", StringComparison.Ordinal) && hasCurrentMessage)
            {
                sequence++;
                yield return BuildParsedMessage(sequence, builder.ToString());
                builder.Clear();
                hasCurrentMessage = false;
            }

            if (line.StartsWith("From ", StringComparison.Ordinal) && !hasCurrentMessage)
            {
                continue;
            }

            if (builder.Length > 0)
            {
                builder.AppendLine();
            }

            builder.Append(line);
            hasCurrentMessage = true;
        }

        if (builder.Length > 0)
        {
            sequence++;
            yield return BuildParsedMessage(sequence, builder.ToString());
        }
    }

    private static ParsedMessage BuildParsedMessage(int sequence, string rawMessage)
    {
        var labels = ExtractGmailLabels(rawMessage);
        return new ParsedMessage(sequence, rawMessage, labels);
    }

    private static IReadOnlyList<string> ExtractGmailLabels(string rawMessage)
    {
        using var stringReader = new StringReader(rawMessage);

        string line;
        string currentHeaderName = null;
        var currentHeaderValue = new StringBuilder();
        var labels = new List<string>();

        while ((line = stringReader.ReadLine()) != null)
        {
            if (line.Length == 0)
            {
                CommitHeader(currentHeaderName, currentHeaderValue.ToString(), labels);
                break;
            }

            if ((line.StartsWith(' ') || line.StartsWith('\t')) && currentHeaderName is not null)
            {
                currentHeaderValue.Append(' ');
                currentHeaderValue.Append(line.Trim());
                continue;
            }

            CommitHeader(currentHeaderName, currentHeaderValue.ToString(), labels);
            currentHeaderValue.Clear();

            var separatorIndex = line.IndexOf(':');
            if (separatorIndex <= 0)
            {
                currentHeaderName = null;
                continue;
            }

            currentHeaderName = line[..separatorIndex].Trim();
            currentHeaderValue.Append(line[(separatorIndex + 1)..].Trim());
        }

        if (labels.Count == 0 && currentHeaderName is not null)
        {
            CommitHeader(currentHeaderName, currentHeaderValue.ToString(), labels);
        }

        return labels
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static void CommitHeader(string headerName, string headerValue, ICollection<string> labels)
    {
        if (!string.Equals(headerName, "X-Gmail-Labels", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var parsedLabels = headerValue
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(static value => !string.IsNullOrWhiteSpace(value));

        foreach (var label in parsedLabels)
        {
            labels.Add(label);
        }
    }
}
