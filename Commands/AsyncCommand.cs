using Spectre.Console.Cli;

namespace clyde.Commands;

public class AsyncExampleCommand : AsyncCommand<AsyncExampleCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        
    }

    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        await Task.Delay(1000, cancellationToken);
        return 0;
    }
}