using Microsoft.Extensions.Logging;

internal sealed class MailboxConverter(
    IMboxMessageSplitter splitter,
    IEmlWriter emlWriter,
    ProgramOptions options,
    ILogger<MailboxConverter> logger) : IMailboxConverter
{
    public async Task<int> ConvertAsync(ConvertMailboxRequest request, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(request.OutputDirectory);
        var interval = Math.Max(1, options.ProgressLogInterval);

        logger.LogInformation(
            "Starting conversion. Input: {Input}. Output: {Output}. Gmail folders: {GmailFolders}.",
            request.InputMboxPath,
            request.OutputDirectory,
            request.RecreateFoldersFromGmailLabels);

        var converted = 0;
        await foreach (var message in splitter.SplitAsync(request.InputMboxPath, cancellationToken))
        {
            await emlWriter.WriteAsync(
                message,
                request.OutputDirectory,
                request.RecreateFoldersFromGmailLabels,
                cancellationToken);

            converted++;

            if (converted == 1 || converted % interval == 0)
            {
                logger.LogInformation("Progress: converted {Count} messages...", converted);
            }
        }

        logger.LogInformation("Completed conversion. Converted {Count} messages from {Input} into {Output}.",
            converted,
            request.InputMboxPath,
            request.OutputDirectory);

        return converted;
    }
}
