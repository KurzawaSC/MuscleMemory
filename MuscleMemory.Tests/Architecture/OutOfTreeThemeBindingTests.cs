using System.Xml.Linq;
using MuscleMemory.Tests.Testing;

namespace MuscleMemory.Tests.Architecture;

public sealed class OutOfTreeThemeBindingTests
{
    private const string XamlSearchPattern = "*.xaml";
    private const string BehaviorsSuffix = ".Behaviors";
    private const string ShadowElement = "Shadow";
    private const string BrushSuffix = "Brush";
    private const string PropertyElementSeparator = ".";
    private const string AppThemeBinding = "AppThemeBinding";
    private const string AttributeViolationFormat = "{0}: {1}.{2} uses {3}";
    private const string ElementViolationFormat = "{0}: {1} holds an {2} element";

    [Fact]
    public void XamlFiles_BehaviorProperties_NeverUseAppThemeBinding()
    {
        Violations.AssertNone(ThemeBindingsInside(IsBehavior));
    }

    [Fact]
    public void XamlFiles_ShadowAndBrushProperties_NeverUseAppThemeBinding()
    {
        Violations.AssertNone(ThemeBindingsInside(IsShadowOrBrush));
    }

    private static IEnumerable<string> ThemeBindingsInside(Func<XElement, bool> isOutOfTreeObject) =>
        from path in RepositoryFiles.AppSources(XamlSearchPattern)
        let file = RepositoryFiles.RelativePath(path)
        from element in XDocument.Load(path).Descendants()
        where element.AncestorsAndSelf().Any(isOutOfTreeObject)
        from violation in ThemeBindings(file, element)
        select violation;

    private static bool IsBehavior(XElement element) =>
        element.Parent is { } parent && parent.Name.LocalName.EndsWith(BehaviorsSuffix, StringComparison.Ordinal);

    private static bool IsShadowOrBrush(XElement element)
    {
        var name = element.Name.LocalName;
        return !name.Contains(PropertyElementSeparator, StringComparison.Ordinal)
            && (name == ShadowElement || name.EndsWith(BrushSuffix, StringComparison.Ordinal));
    }

    private static IEnumerable<string> ThemeBindings(string file, XElement element) =>
        element.Name.LocalName == AppThemeBinding
            ? [string.Format(ElementViolationFormat, file, element.Parent!.Name.LocalName, AppThemeBinding)]
            : element.Attributes()
                .Where(attribute => attribute.Value.Contains(AppThemeBinding, StringComparison.Ordinal))
                .Select(attribute => string.Format(AttributeViolationFormat, file, element.Name.LocalName, attribute.Name.LocalName, AppThemeBinding));
}
