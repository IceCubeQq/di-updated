using Autofac;
using System.Drawing;
using TagsCloudContainer.Abstractions;
using TagsCloudContainer.Filters;
using TagsCloudContainer.Painters;
using TagsCloudContainer.Saver;
using TagsCloudContainer.WordSources;
using TagsCloudVisualization;

namespace TagsCloudContainer;

public static class ContainerConfig
{
    public static IContainer Configure(int width, int height, string painterType, string? color)
    {
        var builder = new ContainerBuilder();

        builder.RegisterType<TxtWordSource>().Named<IWordSource>("txt").As<IWordSource>();
        builder.RegisterType<DocxWordSource>().Named<IWordSource>("docx");

        builder.RegisterType<StopWordFilter>().As<IWordFilter>();

        builder.RegisterType<RandomColorPainter>().Named<IPainter>("random");
        builder.RegisterType<GradientColorPainter>().Named<IPainter>("gradient");

        if (!string.IsNullOrEmpty(color))
        {
            var parsedColor = Color.FromName(color);
            builder.RegisterType<SolidColorPainter>()
                .Named<IPainter>("solid")
                .WithParameter("color", parsedColor);
        }

        builder.RegisterType<CircularCloudLayouter>()
            .As<ICircularCloudLayouter>()
            .WithParameter("center", new Point(width / 2, height / 2));

        builder.RegisterType<PngImageSaver>().As<IImageSaver>();
        builder.RegisterType<TagCloudGenerator>().AsSelf();

        return builder.Build();
    }
}