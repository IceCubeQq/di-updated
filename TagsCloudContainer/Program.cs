using Autofac;
using Autofac.Core;
using CommandLine;
using System.Drawing;
using TagsCloudContainer.Core;
using TagsCloudContainer.Abstractions;
using TagsCloudContainer.Painters;
using TagsCloudContainer.WordSources;
using TagsCloudVisualization;

namespace TagsCloudContainer;

public static class Program
{
    public static void Main(string[] args)
    {
        Parser.Default.ParseArguments<Options>(args)
            .WithParsed(RunApp);
    }

    private static void RunApp(Options options)
    {
        var builder = new ContainerBuilder();
        builder.RegisterCoreDependencies();
        var container = builder.Build();

        using var scope = container.BeginLifetimeScope();

        GenerateAndSaveCloud(options, scope);
    }

    private static void GenerateAndSaveCloud(Options options, ILifetimeScope scope)
    {
        var painterFactory = scope.Resolve<IPainterFactory>();
        var selectedPainter = painterFactory.GetPainter(options.PainterType, options.Color);

        var imageSaver = scope.Resolve<IImageSaver>();

        var fullInputPath = options.GetFullInputPath();
        var fullOutputPath = options.GetFullOutputPath();

        var generator = scope.Resolve<TagCloudGenerator>(
            new ResolvedParameter(
                (pi, ctx) => pi.ParameterType == typeof(ITextSource),
                (pi, ctx) => new FileTextSource(fullInputPath)),
            new ResolvedParameter(
                (pi, ctx) => pi.ParameterType == typeof(IPainter),
                (pi, ctx) => selectedPainter),
            new ResolvedParameter(
                (pi, ctx) => pi.ParameterType == typeof(ICircularCloudLayouter),
                (pi, ctx) => new CircularCloudLayouter(new Point(options.Width / 2, options.Height / 2)))
        );

        var font = new Font(options.FontFamily, options.FontSize);
        using var bitmap = generator.Generate(options.Width, options.Height, font);

        imageSaver.Save(bitmap, fullOutputPath);

        Console.WriteLine($"Generated: {fullOutputPath}");
    }
}