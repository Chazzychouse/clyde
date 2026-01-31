using Spectre.Console;
using Spectre.Console.Cli;

namespace clyde.Commands;

public class InitCommand : Command<InitCommand.Settings>
{
    public sealed class Settings : CommandSettings
    {
        
    }

    public override int Execute(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        AnsiConsole.MarkupLine($"[grey]Initializing...[/]");
        return 0;
    }
}
