using CommandLine;

namespace TagsCloudContainer
{
    public class Options
    {
        [Option('i', "input", Required = true, HelpText = "Path to input file (.txt or .docx)")]
        public string InputPath { get; set; } = null!;

        [Option('o', "output", Default = "Examples/Images/cloud.png", HelpText = "Path to output PNG file")]
        public string OutputPath { get; set; } = "Examples/Images/cloud.png";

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


        public string GetFullInputPath()
        {
            if (Path.IsPathRooted(InputPath))
                return InputPath;

            return Path.GetFullPath(InputPath);
        }

        public string GetFullOutputPath()
        {
            if (Path.IsPathRooted(OutputPath))
                return OutputPath;

            var fullPath = Path.GetFullPath(OutputPath);

            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            return fullPath;
        }
    }
}
