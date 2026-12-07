# Replacement-aware logical text

Issue9 adds an explicit semantic route: PdfDocument.ExtractLogicalText() returns one string per page, and PdfPage.ExtractLogicalText() returns one string. Existing ExtractText() results, glyph/word geometry, ContentOrder/Layout modes and PdfStructureNode.GetText() are unchanged.

Tagged content is read in structure child order. An element's ActualText replaces all its descendants once; an outer replacement wins over a nested one. Descriptive Alt is metadata and is never substituted. A replacement associated with several pages is emitted only on the element's PageIndex (its own/inherited/first associated page).

Paragraphs and headings are separated by a blank line. Inline replacements are appended literally, without an invented space; surrounding explicit whitespace is kept, and geometry still infers gaps between ordinary glyph runs. Explicit Layout Placement Inline is honored for Figures. Other Figure/Formula/Form elements form separate blocks. Replacement-only content has no fabricated glyph box.

This route reads structure-referenced content on tagged pages. It does not merge unreferenced artifacts into that tree. Pages with no referenced structure content fall back to normal reading-order extraction. Form MCIDs are currently matched at page scope, as in the existing node text helper; separate Form stream identity is outside this change. The document method runs sequentially because the structure model is not thread-safe. Cancellation is honored.

The exact original MIT pair from draft8 defines the focused acceptance:
- Positive: UP, then a blank line, then Water runs downhill.
- Control: ater runs downhill.
- The unrelated Figure Alt must not be inserted.
- Existing node GetText still returns an empty vector heading and ater runs downhill. for the paragraph.
- Existing document/page ExtractText remains glyph-derived for these inputs.

The red comparison compiles the identical literal-oracle regression with ISSUE9_BASELINE, which calls the original existing page/document ExtractText routes against the original DLL. That before-fix lane is explicitly an adapter to the old API, since the new methods did not exist there. The candidate build calls the new logical methods. No original PDF bytes are changed.

Skylark currently uses a separate PdfPig extraction pipeline in the inspected app branches. This library capability does not wire it into Skylark or establish playback behavior. Normal project CI/core analyzer status is reported separately from the focused run.
