using System.Text;

namespace OnePdf.Text;

/// <summary>String-only structure traversal; it does not fabricate geometry for replacement-only content.</summary>
internal static class LogicalTextExtractor
{
    internal static string Extract(PdfPage page, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        PdfStructureTree? tree = page.Document.StructureTree;
        if (tree is null || tree.Children.Count == 0)
        {
            return page.ExtractText(cancellationToken: ct).Text;
        }

        return new Reader(page, tree, ct).Read();
    }

    private sealed class Run
    {
        internal StringBuilder Text { get; } = new();
        internal PdfTextGlyph First;
        internal PdfTextGlyph Last;
        internal bool HasGlyph;
    }

    private sealed class Reader
    {
        private readonly PdfPage _page;
        private readonly PdfStructureTree _tree;
        private readonly CancellationToken _ct;
        private readonly Dictionary<int, Run> _runs = [];
        private readonly List<string> _blocks = [];
        private readonly StringBuilder _current = new();
        private PdfTextGlyph? _last;
        private bool _replacement;
        private bool _referenced;

        internal Reader(PdfPage page, PdfStructureTree tree, CancellationToken ct)
        {
            _page = page;
            _tree = tree;
            _ct = ct;
        }

        internal string Read()
        {
            ReadRuns();
            var stack = new Stack<(PdfStructureItem Item, bool Exit)>();
            Push(_tree.Children);
            while (stack.Count > 0)
            {
                _ct.ThrowIfCancellationRequested();
                (PdfStructureItem item, bool exit) = stack.Pop();
                if (exit)
                {
                    Flush();
                    continue;
                }

                if (item is PdfStructureNode node)
                {
                    bool block = IsBlock(node);
                    if (block)
                    {
                        Flush();
                    }

                    // The outer replacement wins, including an explicitly empty replacement.
                    // Its descendants must not be emitted a second time on this or another page.
                    if (node.ActualText is { } replacement)
                    {
                        if (node.PageIndex == _page.Index)
                        {
                            _referenced = true;
                            _current.Append(replacement);
                            _last = null;
                            _replacement = true;
                        }

                        if (block)
                        {
                            Flush();
                        }

                        continue;
                    }

                    if (block)
                    {
                        stack.Push((node, true));
                    }

                    Push(node.Children);
                }
                else if (item is PdfMarkedContentReference content && content.PageIndex == _page.Index)
                {
                    _referenced = true;
                    if (_runs.TryGetValue(content.Mcid, out Run? run))
                    {
                        Append(run);
                    }
                }
            }

            Flush();
            return _referenced ? string.Join("\n\n", _blocks) : _page.ExtractText(cancellationToken: _ct).Text;

            void Push(IReadOnlyList<PdfStructureItem> children)
            {
                for (int i = children.Count - 1; i >= 0; i--)
                {
                    stack.Push((children[i], false));
                }
            }
        }

        private void ReadRuns()
        {
            PdfPageText page = _page.ExtractText(new PdfTextOptions { UseStructureTree = false, RetainGlyphs = true }, _ct);
            foreach (PdfTextGlyph glyph in page.Glyphs)
            {
                _ct.ThrowIfCancellationRequested();
                if (glyph.MarkedContentId < 0 || glyph.Text.Length == 0)
                {
                    continue;
                }

                if (!_runs.TryGetValue(glyph.MarkedContentId, out Run? run))
                {
                    _runs[glyph.MarkedContentId] = run = new Run();
                }

                if (run.HasGlyph && NeedsSpace(run.Last, glyph) && NoWhitespace(run.Text, glyph.Text))
                {
                    run.Text.Append(' ');
                }

                run.Text.Append(glyph.Text);
                if (!run.HasGlyph)
                {
                    run.First = glyph;
                    run.HasGlyph = true;
                }

                run.Last = glyph;
            }
        }

        private void Append(Run run)
        {
            if (run.Text.Length == 0)
            {
                return;
            }

            string text = run.Text.ToString();
            if (!_replacement && _last is { } last && NeedsSpace(last, run.First) && NoWhitespace(_current, text))
            {
                _current.Append(' ');
            }

            _current.Append(text);
            _last = run.Last;
            _replacement = false;
        }

        private void Flush()
        {
            if (_current.Length > 0)
            {
                string text = _current.ToString();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    _blocks.Add(text);
                }

                _current.Clear();
            }

            _last = null;
            _replacement = false;
        }

        private static bool NoWhitespace(StringBuilder previous, string next) =>
            previous.Length > 0 && !char.IsWhiteSpace(previous[^1]) && next.Length > 0 && !char.IsWhiteSpace(next[0]);

        private static bool NeedsSpace(PdfTextGlyph previous, PdfTextGlyph next)
        {
            double size = Math.Max(previous.Size, 1e-3);
            bool line = !next.IsVertical && Math.Abs(next.Bounds.Bottom - previous.Bounds.Bottom) > size * 0.5;
            return line || next.Bounds.Left - previous.Bounds.Right > size * 0.15;
        }

        private static bool IsBlock(PdfStructureNode node) => node.StandardType switch
        {
            "P" or "H" or "H1" or "H2" or "H3" or "H4" or "H5" or "H6" or "LI" or "LBody" or
            "Caption" or "TOCI" or "TH" or "TD" => true,
            "Figure" or "Formula" or "Form" =>
                node.GetAttribute("Layout", "Placement") is not PdfName { Value: "Inline" },
            _ => false,
        };
    }
}
