using System.CommandLine;

internal sealed class Main(RootCommand rootCommand)
{
    public Task<int> RunAsync(string[] args, CancellationToken cancellationToken = default)
    {
        var parseResult = rootCommand.Parse(args);
        return parseResult.InvokeAsync();
    }
}
