internal sealed record ConvertMailboxRequest(
    string InputMboxPath,
    string OutputDirectory,
    bool RecreateFoldersFromGmailLabels);
