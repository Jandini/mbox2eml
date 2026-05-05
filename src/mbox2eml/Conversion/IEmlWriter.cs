internal interface IEmlWriter
{
    Task WriteAsync(
        ParsedMessage message,
        string outputDirectory,
        bool recreateFoldersFromGmailLabels,
        CancellationToken cancellationToken = default);
}
