using Autofac;
using Autofac.Core;
using TagsCloudContainer.Core.Abstractions;
using TagsCloudContainer.Core.Preprocessors;
using TagsCloudContainer.Core.Factories;
using TagsCloudContainer.Core.Painters;
using TagsCloudContainer.Core.Saver;
using TagsCloudContainer.Core.WordSources;
using TagsCloudVisualization;

namespace TagsCloudContainer.Core;

public static class CoreContainerExtensions
{
    public static void RegisterCoreDependencies(this ContainerBuilder builder, GeneratorSettings settings)
    {
        builder.RegisterType<RegexWordsSplitter>().As<IWordsSplitter>();
        builder.RegisterType<LowerCasePreprocessor>().As<IWordsPreprocessor>();
        builder.RegisterType<StopWordPreprocessor>().As<IWordsPreprocessor>();

        builder.RegisterType<TxtTextSource>().AsSelf();
        builder.RegisterType<DocTextSource>().AsSelf();
        builder.Register<ITextSource>(ctx => new FileTextSource(
            ctx.Resolve<DocTextSource>(),
            ctx.Resolve<TxtTextSource>()));

        builder.RegisterType<RandomColorPainter>().As<IPainter>();
        builder.RegisterType<GradientColorPainter>().As<IPainter>();

        builder.Register<IPainter>(_ => new SolidColorPainter(System.Drawing.Color.Black));

        builder.RegisterType<PainterFactory>().As<IPainterFactory>();

        builder.Register(_ => new CircularCloudLayouter(settings.TagCloudCenter))
            .As<ICircularCloudLayouter>();

        builder.RegisterType<PngImageSaver>().As<IImageSaver>();

        builder.RegisterType<TagCloudGenerator>().AsSelf()
            .WithParameter(new ResolvedParameter(
                (pi, _) => pi.ParameterType == typeof(IPainter),
                (_, ctx) => ctx.Resolve<IPainterFactory>().GetPainter(settings.PainterType, settings.Color)
            ));
    }
}