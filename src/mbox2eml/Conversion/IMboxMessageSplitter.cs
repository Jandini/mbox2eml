internal interface IMboxMessageSplitter
{
    IAsyncEnumerable<ParsedMessage> SplitAsync(
        string mboxPath,
        CancellationToken cancellationToken = default);
}
