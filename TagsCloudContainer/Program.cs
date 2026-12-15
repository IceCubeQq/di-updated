using Autofac;
using Autofac.Core;
using CommandLine;
using System.Drawing;
using TagsCloudContainer.Core;
using TagsCloudContainer.Core.Abstractions;

namespace TagsCloudContainer;

public static class Program
{
    private static void RunApp(Options options)
    {
        var fullInputPath = options.GetFullInputPath();
        var fullOutputPath = options.GetFullOutputPath();

        var settings = new GeneratorSettings
        {
            TextSource = fullInputPath,
            PainterType = options.PainterType,
            Color = options.Color,
            TagCloudCenter = new Point(options.Width / 2, options.Height / 2)
        };

        var builder = new ContainerBuilder();
        builder.RegisterCoreDependencies(settings);
        var container = builder.Build();

        using var scope = container.BeginLifetimeScope();

        var generator = scope.Resolve<TagCloudGenerator>();
        var imageSaver = scope.Resolve<IImageSaver>();

        var font = new Font(options.FontFamily, options.FontSize);
        using var bitmap = generator.Generate(fullInputPath, options.Width, options.Height, font);

        imageSaver.Save(bitmap, fullOutputPath);

        Console.WriteLine($"Generated: {fullOutputPath}");
    }

    public static void Main(string[] args)
    {
        Parser.Default.ParseArguments<Options>(args)
            .WithParsed(RunApp);
    }

    
}