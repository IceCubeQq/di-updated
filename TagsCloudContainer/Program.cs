using Autofac;
using Autofac.Core;
using CommandLine;
using System.Drawing;
using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer;

public class Options
{
    [Option('i', "input", Required = true, HelpText = "Path to input file (.txt or .docx)")]
    public string InputPath { get; set; } = null!;

    [Option('o', "output", Required = true, HelpText = "Path to output PNG file")]
    public string OutputPath { get; set; } = null!;

    [Option('w', "width", Default = 1200, HelpText = "Image width")]
    public int Width { get; set; }

    [Option('h', "height", Default = 1000, HelpText = "Image height")]
    public int Height { get; set; }

    [Option("font", Default = "Arial", HelpText = "Font family")]
    public string FontFamily { get; set; } = "Arial";

    [Option("font-size", Default = 12f, HelpText = "Base font size")]
    public float FontSize { get; set; }

    [Option("painter", Default = "random", HelpText = "Color painter algorithm: random, gradient")]
    public string PainterType { get; set; } = "random";

    [Option("color", HelpText = "Solid color for all words (e.g., Red, Green, #FF0000)")]
    public string? Color { get; set; }
}

public static class Program
{
    public static void Main(string[] args)
    {
        Parser.Default.ParseArguments<Options>(args)
            .WithParsed(options =>
            {
                var container = ContainerConfig.Configure(options.Width, options.Height, options.PainterType, options.Color);

                using var scope = container.BeginLifetimeScope();

                var extension = Path.GetExtension(options.InputPath).TrimStart('.');
                var wordSource = scope.ResolveNamed<IWordSource>(extension);
                var painterName = !string.IsNullOrEmpty(options.Color) ? "solid" : options.PainterType;
                var imageSaver = scope.Resolve<IImageSaver>();

                var generator = scope.Resolve<TagCloudGenerator>(new ResolvedParameter(
                    (pi, ctx) => pi.ParameterType == typeof(IWordSource),
                    (pi, ctx) => wordSource),
                    new ResolvedParameter(
                        (pi, ctx) => pi.ParameterType == typeof(IPainter),
                        (pi, ctx) => ctx.ResolveNamed<IPainter>(painterName))
                );

                var font = new Font(options.FontFamily, options.FontSize);
                using var bitmap = generator.Generate(options.InputPath, options.Width, options.Height, font);

                imageSaver.Save(bitmap, options.OutputPath);

                Console.WriteLine($"Generated: {options.OutputPath}");
            });
    }
}