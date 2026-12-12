using Autofac;
using TagsCloudContainer.Abstractions;
using TagsCloudContainer.Factories;
using TagsCloudContainer.Filters;
using TagsCloudContainer.Painters;
using TagsCloudContainer.Saver;
using TagsCloudContainer.WordSources;

namespace TagsCloudContainer.Core;

public static class CoreContainerExtensions
{
    public static void RegisterCoreDependencies(this ContainerBuilder builder)
    {
        builder.RegisterType<RegexWordsSplitter>().As<IWordsSplitter>();
        builder.RegisterType<StopWordFilter>().As<IWordFilter>();

        builder.RegisterType<RandomColorPainter>().As<IPainter>();
        builder.RegisterType<GradientColorPainter>().As<IPainter>();

        builder.RegisterType<SolidColorPainter>()
            .As<IPainter>()
            .WithParameter("color", System.Drawing.Color.Black);

        builder.RegisterType<PainterFactory>().As<IPainterFactory>();

        builder.RegisterType<PngImageSaver>().As<IImageSaver>();
        builder.RegisterType<TagCloudGenerator>().AsSelf();
    }
}