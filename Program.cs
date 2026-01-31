using Spectre.Console.Cli;
using Microsoft.Extensions.DependencyInjection;
using clyde.Commands;
using clyde.Services;
using clyde.Services.Interfaces;


namespace clyde;

internal class Program
{
    private static int Main(string[] args)
    {
        var serviceCollection = new ServiceCollection();
        var registrar = new TypeRegistrar(serviceCollection);
        var app = new CommandApp(registrar);

        app.Configure(config =>
        {
            config.PropagateExceptions();
            config.AddCommand<InitCommand>("init")
                .WithAlias("i");
        });

        app.SetDefaultCommand<InitCommand>();
        registrar.RegisterInstance(typeof(CommandApp), app);
        registrar.RegisterLazy(typeof(ICommandInvoker), () => new CommandInvoker(app));

        return app.Run(args);
    }
}

internal sealed class TypeRegistrar(IServiceCollection services) : ITypeRegistrar
{
    public ITypeResolver Build()
    {
        return new TypeResolver(services.BuildServiceProvider());
    }

    public void Register(Type service, Type implementation)
    {
        services.AddSingleton(service, implementation);
    }

    public void RegisterInstance(Type service, object implementation)
    {
        services.AddSingleton(service, implementation);
    }

    public void RegisterLazy(Type service, Func<object> factory)
    {
        services.AddSingleton(service, _ => factory());
    }
}

internal sealed class TypeResolver(IServiceProvider provider) : ITypeResolver
{
    public object Resolve(Type? type)
    {
        return provider.GetRequiredService(type ?? throw new ArgumentNullException(nameof(type)));
    }
}
