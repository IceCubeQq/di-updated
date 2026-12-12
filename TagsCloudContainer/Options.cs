using CommandLine;

namespace TagsCloudContainer
{
    public class Options
    {
        private static readonly string projectDirectory = FindProjectDirectory();
        private static readonly string solutionDirectory = Directory.GetParent(projectDirectory)?.FullName ?? projectDirectory;
        public static readonly string documentsDir = Path.Combine(solutionDirectory, "Examples", "Documents");
        public static readonly string imagesDir = Path.Combine(solutionDirectory, "Examples", "Images");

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
        [Option("format", HelpText = "Force format: txt or prose")]
        public string? Format { get; set; }

        private static string FindProjectDirectory()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                if (directory.GetFiles("*.csproj").Any())
                    return directory.FullName;
                directory = directory.Parent;
            }
            throw new DirectoryNotFoundException("Project directory not found");
        }

        public string GetFullInputPath()
        {
            if (Path.IsPathRooted(InputPath) || File.Exists(InputPath))
                return InputPath;

            var fallbackPath = Path.Combine(documentsDir, InputPath);
            if (File.Exists(fallbackPath))
                return fallbackPath;

            throw new FileNotFoundException($"Input file '{InputPath}' not found in current directory or in '{documentsDir}'");
        }

        public string GetFullOutputPath()
        {
            if (Path.IsPathRooted(OutputPath))
                return OutputPath;

            Directory.CreateDirectory(imagesDir);
            return Path.Combine(imagesDir, OutputPath);
        }
    }
}
