using System.Xml.Linq;
using MuscleMemory.Tests.Testing;

namespace MuscleMemory.Tests.Architecture;

public sealed class BehaviorThemeBindingTests
{
    private const string XamlSearchPattern = "*.xaml";
    private const string BehaviorsSuffix = ".Behaviors";
    private const string AppThemeBinding = "AppThemeBinding";
    private const string AttributeViolationFormat = "{0}: {1}.{2} uses {3}";
    private const string ElementViolationFormat = "{0}: {1} holds an {2} element";

    [Fact]
    public void XamlFiles_BehaviorProperties_NeverUseAppThemeBinding()
    {
        var violations =
            from path in RepositoryFiles.AppSources(XamlSearchPattern)
            let file = RepositoryFiles.RelativePath(path)
            from behaviors in XDocument.Load(path).Descendants().Where(IsBehaviorsCollection)
            from behavior in behaviors.Elements()
            from violation in ThemeBindings(file, behavior)
            select violation;

        Violations.AssertNone(violations);
    }

    private static bool IsBehaviorsCollection(XElement element) =>
        element.Name.LocalName.EndsWith(BehaviorsSuffix, StringComparison.Ordinal);

    private static IEnumerable<string> ThemeBindings(string file, XElement behavior) =>
        behavior.DescendantsAndSelf().SelectMany(element => element.Attributes()
                .Where(attribute => attribute.Value.Contains(AppThemeBinding, StringComparison.Ordinal))
                .Select(attribute => string.Format(AttributeViolationFormat, file, element.Name.LocalName, attribute.Name.LocalName, AppThemeBinding)))
            .Concat(behavior.Descendants()
                .Where(element => element.Name.LocalName == AppThemeBinding)
                .Select(_ => string.Format(ElementViolationFormat, file, behavior.Name.LocalName, AppThemeBinding)));
}
