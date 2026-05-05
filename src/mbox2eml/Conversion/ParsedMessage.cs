internal sealed record ParsedMessage(
    int SequenceNumber,
    string RawContent,
    IReadOnlyList<string> GmailLabels);
