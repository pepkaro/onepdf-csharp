namespace OnePdf;

public sealed partial class PdfDocument
{
    /// <summary>
    /// Extracts one logical text string per page. Tagged content follows structure-tree order and an element's
    /// <c>/ActualText</c> replaces its descendants once; descriptive <c>/Alt</c> is never substituted.
    /// Paragraphs and headings are separated by a blank line. Inline replacement strings are joined without an invented space.
    /// A page with no referenced structure content falls back to <see cref="ExtractText"/> reading order.
    /// </summary>
    /// <remarks>
    /// This opt-in semantic route returns strings, not glyph boxes. On tagged pages it reads content referenced by the structure
    /// tree; unreferenced material is not merged into that tree. Form-content MCIDs are currently matched at page scope.
    /// A replacement spanning pages is emitted on the element's <see cref="PdfStructureNode.PageIndex"/> only.
    /// Existing <see cref="ExtractText"/> and <see cref="PdfStructureNode.GetText"/> behavior is unchanged.
    /// Calls run sequentially because the structure-tree model is not thread-safe.
    /// </remarks>
    /// <param name="cancellationToken">Cancels extraction.</param>
    /// <returns>One entry per page, in page order.</returns>
    public IReadOnlyList<string> ExtractLogicalText(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var pages = new string[Pages.Count];
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i] = Pages[i].ExtractLogicalText(cancellationToken);
        }

        return pages;
    }
}

public sealed partial class PdfPage
{
    /// <summary>
    /// Extracts this page's logical text with structure-element <c>/ActualText</c> replacement.
    /// See <see cref="PdfDocument.ExtractLogicalText"/> for ordering, whitespace and fallback behavior.
    /// </summary>
    /// <param name="cancellationToken">Cancels extraction.</param>
    public string ExtractLogicalText(CancellationToken cancellationToken = default) =>
        Text.LogicalTextExtractor.Extract(this, cancellationToken);
}
