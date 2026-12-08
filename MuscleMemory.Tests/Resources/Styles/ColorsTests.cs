using System.Xml.Linq;
using MuscleMemory.Extensions;
using MuscleMemory.Tests.Testing;

namespace MuscleMemory.Tests.Resources.Styles;

public sealed class ColorsTests
{
    private const double MinimumTextContrast = 4.5;
    private const double MinimumNonTextContrast = 3.0;
    private const double LuminanceOffset = 0.05;
    private const string LightSuffix = "Light";
    private const string DarkSuffix = "Dark";
    private const string MutedText = "InkMuted";
    private const string Primary = "Primary";
    private const string PrimaryPressed = "PrimaryPressed";
    private const string PrimaryText = "PrimaryText";
    private const string OnPrimary = "OnPrimary";
    private const string Background = "Background";
    private const string Surface = "Surface";
    private const string Fill = "Fill";
    private const string InsetFill = "InsetFill";
    private const string FieldFill = "FieldFill";
    private const string PrimaryTint = "PrimaryTint";
    private const string LineStrong = "LineStrong";
    private const string KeyAttribute = "Key";
    private const string ResourcesFolder = "Resources";
    private const string StylesFolder = "Styles";
    private const string ColorsFileName = "Colors.xaml";
    private const string PlatformsFolder = "Platforms";
    private const string AndroidFolder = "Android";
    private const string AndroidColorsFileName = "colors.xml";
    private const string AndroidNameAttribute = "name";
    private const string AppProjectFileName = "MuscleMemory.csproj";
    private const string SplashScreenItem = "MauiSplashScreen";
    private const string ColorAttribute = "Color";

    private static readonly XNamespace XamlNamespace = "http://schemas.microsoft.com/winfx/2009/xaml";

    private static readonly Lazy<IReadOnlyDictionary<string, Color>> Roles = new(LoadRoles);

    private static readonly string[] Themes = [LightSuffix, DarkSuffix];

    private static readonly string[] AndroidPrimaryColors = ["colorPrimary", "colorPrimaryDark", "colorAccent", "splash_background"];

    private static readonly Dictionary<string, string> AndroidValuesFolders = new()
    {
        [LightSuffix] = "values",
        [DarkSuffix] = "values-night",
    };

    private static readonly RenderedPair[] RenderedPairs =
    [
        new("PrimaryButton and EmptyStateButton label", OnPrimary, Primary, MinimumTextContrast),
        new("PrimaryButton pressed label", OnPrimary, PrimaryPressed, MinimumTextContrast),
        new("ResumeWorkoutBanner label", OnPrimary, Primary, MinimumTextContrast),
        new("FilterChip selected label", OnPrimary, Primary, MinimumTextContrast),
        new("SegmentChip selected label", OnPrimary, Primary, MinimumTextContrast),
        new("Workout summary best-set bar label", OnPrimary, Primary, MinimumTextContrast),
        new("FloatingActionButton plus icon", OnPrimary, Primary, MinimumNonTextContrast),
        new("Tab bar selected label", PrimaryText, Surface, MinimumTextContrast),
        new("Tab bar selected icon", PrimaryText, Surface, MinimumNonTextContrast),
        new("SoftPrimaryButton label", PrimaryText, PrimaryTint, MinimumTextContrast),
        new("CompactSoftButton label", PrimaryText, PrimaryTint, MinimumTextContrast),
        new("AccentOutlineButton label", PrimaryText, Background, MinimumTextContrast),
        new("DangerOutlineButton label", PrimaryText, Background, MinimumTextContrast),
        new("Workout editor header text button", PrimaryText, Background, MinimumTextContrast),
        new("Exercise configuration sheet text button", PrimaryText, Surface, MinimumTextContrast),
        new("Workout history add-set caption button", PrimaryText, Surface, MinimumTextContrast),
        new("ActionRow destructive label", PrimaryText, Surface, MinimumTextContrast),
        new("Accent Chip label", PrimaryText, PrimaryTint, MinimumTextContrast),
        new("InputStepper focused glyphs", PrimaryText, PrimaryTint, MinimumNonTextContrast),
        new("SheetItemHeader initials", PrimaryText, PrimaryTint, MinimumTextContrast),
        new("ExercisePickerSheet plus badge", PrimaryText, PrimaryTint, MinimumNonTextContrast),
        new("InputStepper error caption", PrimaryText, Surface, MinimumTextContrast),
        new("TextField error caption on a page", PrimaryText, Background, MinimumTextContrast),
        new("TextField error caption in a sheet", PrimaryText, Surface, MinimumTextContrast),
        new("Exercise configuration inset values", PrimaryText, InsetFill, MinimumTextContrast),
        new("Active workout last-session results", PrimaryText, Surface, MinimumTextContrast),
        new("Workout summary overline", PrimaryText, Background, MinimumTextContrast),
        new("Workout history volume value", PrimaryText, Surface, MinimumTextContrast),
        new("InputStepper focus border", Primary, Surface, MinimumNonTextContrast),
        new("TextField focus border against the field", Primary, FieldFill, MinimumNonTextContrast),
        new("TextField focus border against the page", Primary, Background, MinimumNonTextContrast),
        new("Selected card border against the card", Primary, Surface, MinimumNonTextContrast),
        new("Selected card border against the page", Primary, Background, MinimumNonTextContrast),
        new("FilterChip selected fill on a page", Primary, Background, MinimumNonTextContrast),
        new("FilterChip selected fill in the exercise picker", Primary, Surface, MinimumNonTextContrast),
        new("SegmentChip selected fill", Primary, InsetFill, MinimumNonTextContrast),
        new("LevelBar filled segment on a page", Primary, Background, MinimumNonTextContrast),
        new("LevelBar filled segment in an inset panel", Primary, InsetFill, MinimumNonTextContrast),
        new("LevelBar filled segment against an unfilled one", Primary, LineStrong, MinimumNonTextContrast),
        new("Progress chart line and points", Primary, Surface, MinimumNonTextContrast),
        new("Workout summary best-set bar against its track", Primary, Fill, MinimumNonTextContrast),
        new("Primary fill against the page", Primary, Background, MinimumNonTextContrast),
        new("Primary pressed fill against the page", PrimaryPressed, Background, MinimumNonTextContrast),
    ];

    public static TheoryData<string, string> MutedTextSurfaces => new()
    {
        { Background, LightSuffix },
        { Surface, LightSuffix },
        { Fill, LightSuffix },
        { InsetFill, LightSuffix },
        { PrimaryTint, LightSuffix },
        { Background, DarkSuffix },
        { Surface, DarkSuffix },
        { Fill, DarkSuffix },
        { InsetFill, DarkSuffix },
        { PrimaryTint, DarkSuffix },
    };

    public static TheoryData<string, string, string, string, double> RenderedPairsInBothThemes
    {
        get
        {
            var data = new TheoryData<string, string, string, string, double>();
            foreach (var theme in Themes)
            {
                foreach (var pair in RenderedPairs)
                {
                    data.Add(pair.Element, pair.Foreground, pair.Background, theme, pair.Minimum);
                }
            }

            return data;
        }
    }

    public static TheoryData<string, string> AndroidPrimaryColorsInBothThemes
    {
        get
        {
            var data = new TheoryData<string, string>();
            foreach (var theme in Themes)
            {
                foreach (var name in AndroidPrimaryColors)
                {
                    data.Add(name, theme);
                }
            }

            return data;
        }
    }

    [Theory]
    [MemberData(nameof(MutedTextSurfaces))]
    public void InkMuted_OnEverySurfaceBehindMutedText_ReachesTextContrast(string surface, string theme)
    {
        var ratio = ContrastRatio(Roles.Value[MutedText + theme], Roles.Value[surface + theme]);

        Assert.True(ratio >= MinimumTextContrast, $"{MutedText}{theme} on {surface}{theme} is {ratio:0.00}:1.");
    }

    [Theory]
    [MemberData(nameof(RenderedPairsInBothThemes))]
    public void RenderedPair_InEachTheme_ReachesItsWcagMinimum(string element, string foreground, string background, string theme, double minimum)
    {
        var ratio = ContrastRatio(Roles.Value[foreground + theme], Roles.Value[background + theme]);

        Assert.True(ratio >= minimum, $"{element}: {foreground}{theme} on {background}{theme} is {ratio:0.00}:1, below {minimum}:1.");
    }

    [Theory]
    [MemberData(nameof(AndroidPrimaryColorsInBothThemes))]
    public void AndroidPrimaryColor_InEachTheme_MatchesPrimary(string name, string theme)
    {
        Assert.Equal(Roles.Value[Primary + theme], LoadAndroidColors(theme)[name]);
    }

    [Fact]
    public void SplashScreenImage_Color_IsTransparent()
    {
        var color = XDocument.Load(RepositoryFiles.PathOf(RepositoryFiles.AppProjectFolder, AppProjectFileName))
            .Descendants(SplashScreenItem)
            .Single()
            .Attribute(ColorAttribute)!.Value;

        Assert.Equal(Colors.Transparent, Color.Parse(color));
    }

    private static double ContrastRatio(Color foreground, Color background)
    {
        var lighter = Math.Max(foreground.RelativeLuminance(), background.RelativeLuminance());
        var darker = Math.Min(foreground.RelativeLuminance(), background.RelativeLuminance());
        return (lighter + LuminanceOffset) / (darker + LuminanceOffset);
    }

    private static Dictionary<string, Color> LoadRoles() =>
        XDocument.Load(RepositoryFiles.PathOf(RepositoryFiles.AppProjectFolder, ResourcesFolder, StylesFolder, ColorsFileName))
            .Root!.Elements()
            .ToDictionary(element => (string)element.Attribute(XamlNamespace + KeyAttribute)!, element => Color.FromArgb(element.Value));

    private static Dictionary<string, Color> LoadAndroidColors(string theme) =>
        XDocument.Load(RepositoryFiles.PathOf(RepositoryFiles.AppProjectFolder, PlatformsFolder, AndroidFolder, ResourcesFolder, AndroidValuesFolders[theme], AndroidColorsFileName))
            .Root!.Elements()
            .ToDictionary(element => (string)element.Attribute(AndroidNameAttribute)!, element => Color.FromArgb(element.Value));

    private sealed record RenderedPair(string Element, string Foreground, string Background, double Minimum);
}
