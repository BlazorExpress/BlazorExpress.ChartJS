namespace BlazorExpress.ChartJS.Demo.RCL;

/// <summary>
/// User feedback about the chart components on the home page, quoted word for word from public GitHub issues,
/// pull requests and discussions of Blazor Bootstrap (where the charts started) and BlazorExpress.ChartJS.
/// Each quote links to the comment it comes from; "…" marks text left out between sentences.
/// Only outside users are quoted, never maintainers.
/// </summary>
public partial class HomeFeedback : ComponentBase
{
    #region Fields and Constants

    /// <summary>The quotes, strongest first.</summary>
    public static readonly IReadOnlyList<FeedbackItem> Items =
    [
        new("I like your project which I use in complement of MudBlazor because I prefer the ChartJs charts. … Good work and continue like this !",
            "Eagleleader", "Chart grid lines", "Blazor Bootstrap discussion #823",
            "https://github.com/vikramlearning/blazorbootstrap/discussions/823#discussioncomment-10251208"),
        new("Great work! Thanks for adding the feature! Looks perfect now!",
            "stinus", "Animation options", "Blazor Bootstrap issue #171",
            "https://github.com/vikramlearning/blazorbootstrap/issues/171#issuecomment-1789349504"),
        new("Thanks again for maintaining this great project.",
            "berndlueneburg", "Stacked bar groups", "BlazorExpress.ChartJS pull request #32",
            "https://github.com/BlazorExpress/BlazorExpress.ChartJS/pull/32"),
        new("I am basing this example off of the very nice documentation / Demos BlazorBootstrap provides … The Base Bar chart looks very nice",
            "ScriptKittiesShadow", "Bar chart", "Blazor Bootstrap discussion #1000",
            "https://github.com/vikramlearning/blazorbootstrap/discussions/1000#discussioncomment-11906529"),
        new("Just confirming this did address the issue. Thanks for the update!",
            "BobbyShoe", "Combo bar and line chart", "BlazorExpress.ChartJS issue #27",
            "https://github.com/BlazorExpress/BlazorExpress.ChartJS/issues/27#issuecomment-4336299524"),
        new("Thanks for adding this feature.",
            "LukasHKlg", "Data labels", "Blazor Bootstrap issue #317",
            "https://github.com/vikramlearning/blazorbootstrap/issues/317#issuecomment-1725410884"),
    ];

    #endregion

    #region Nested Types

    /// <summary>One quote: the words as written, the author's GitHub login, what it is about, where it was said, and the link to it.</summary>
    public sealed record FeedbackItem(string Quote, string Author, string Topic, string Source, string Url);

    #endregion
}
