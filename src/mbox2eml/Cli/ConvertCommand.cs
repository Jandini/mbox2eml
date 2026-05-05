using System.CommandLine;
using Microsoft.Extensions.DependencyInjection;

internal static class ConvertCommand
{
    internal static RootCommand Create(IServiceProvider services)
    {
        var inputOption = new Option<FileInfo>("--input")
        {
            Description = "Path to a single source mbox file.",
            Required = true
        };
        inputOption.Aliases.Add("-i");

        var outputOption = new Option<DirectoryInfo>("--output")
        {
            Description = "Destination folder where EML files are created.",
            Required = true
        };
        outputOption.Aliases.Add("-o");

        var gmailFoldersOption = new Option<bool>("--gmail-folders")
        {
            Description = "Recreate folder structure from X-Gmail-Labels headers.",
            DefaultValueFactory = _ => true
        };
        gmailFoldersOption.Aliases.Add("-g");
        gmailFoldersOption.Aliases.Add("--recreate-label-folders");

        var command = new RootCommand("Convert an mbox mailbox into EML files.");
        command.Options.Add(inputOption);
        command.Options.Add(outputOption);
        command.Options.Add(gmailFoldersOption);

        command.SetAction(async parseResult =>
        {
            var input = parseResult.GetValue(inputOption);
            var output = parseResult.GetValue(outputOption);
            var recreateLabelFolders = parseResult.GetValue(gmailFoldersOption);
            var converter = services.GetRequiredService<IMailboxConverter>();

            if (input is null || output is null)
            {
                throw new InvalidOperationException("Command options were not resolved.");
            }

            if (!input.Exists)
            {
                throw new FileNotFoundException($"Input mbox does not exist: {input.FullName}", input.FullName);
            }

            var request = new ConvertMailboxRequest(input.FullName, output.FullName, recreateLabelFolders);
            await converter.ConvertAsync(request, CancellationToken.None);
            return 0;
        });

        return command;
    }
}
