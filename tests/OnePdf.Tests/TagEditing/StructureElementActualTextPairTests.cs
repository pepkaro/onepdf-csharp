// SPDX-License-Identifier: MIT
// Focused current-contract regression for OnePDF d813ec6ba9dd138f7d2a6f3b8f5a51dc9c5f4bc8.
// Exact original MIT PDF pair is embedded below with fixed length/SHA-256 checks.
// Test-only analyzer corrections; fixture bytes and assertion intent are unchanged.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using Xunit;

namespace OnePdf.Tests.TagEditing;

public class StructureElementActualTextPairTests
{
    private static readonly string[] DocumentChildRoles = ["H1", "P", "Figure"];
    private static readonly string[] ParagraphChildRoles = ["Figure", "Span"];
    private static readonly int[] ExpectedMcids = [0, 1, 2, 3];

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StructureReplacementMetadataIsSeparateFromBdcProperties(bool positive)
    {
        using PdfDocument doc = PdfDocument.Open(ExactFixture(positive));
        PdfStructureTree tree = Assert.IsType<PdfStructureTree>(doc.StructureTree);
        PdfStructureNode heading = InlineFigure(tree, "H1");
        PdfStructureNode initial = InlineFigure(tree, "P");
        Assert.Equal(positive ? "UP" : null, heading.ActualText);
        Assert.Equal(positive ? "W" : null, initial.ActualText);
        Assert.Null(heading.Alt);
        Assert.Null(initial.Alt);

        PdfStructureNode description = DescriptiveFigure(tree, heading, initial);
        Assert.Equal("A square beside a triangle", description.Alt);
        Assert.Null(description.GetAttribute("Layout", "Placement"));
        Assert.Equal(DocumentChildRoles,
            heading.Parent!.Parent!.Children.OfType<PdfStructureNode>().Select(n => n.Type));
        Assert.Equal(ParagraphChildRoles,
            initial.Parent!.Children.OfType<PdfStructureNode>().Select(n => n.Type));
        Assert.Equal(0, heading.PageIndex);
        Assert.Equal(0, initial.PageIndex);
        Assert.Null(description.ActualText);

        var probe = new MarkedPropertyProbe();
        doc.Pages[0].Interpret(probe, new PdfInterpretOptions
        {
            Annotations = PdfAnnotationMode.None,
            GlyphOutlines = false
        }, TestContext.Current.CancellationToken);
        Assert.Equal(4, probe.Sequences);
        Assert.Equal(ExpectedMcids, probe.Mcids);
        Assert.Equal(0, probe.ActualTextProperties);
    }

    // Characterizes this named API's documented glyph-derived contract at this pin.
    // Revisit this test if that API contract is deliberately expanded.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void GetTextCharacterizesMarkedContentRatherThanLogicalReplacement(bool positive)
    {
        using PdfDocument doc = PdfDocument.Open(ExactFixture(positive));
        PdfStructureTree tree = Assert.IsType<PdfStructureTree>(doc.StructureTree);
        PdfStructureNode heading = InlineFigure(tree, "H1");
        PdfStructureNode initial = InlineFigure(tree, "P");
        PdfStructureNode description = DescriptiveFigure(tree, heading, initial);

        // UP and W are vector paths in the described pair, not selectable glyphs.
        Assert.Equal(string.Empty, heading.Parent!.GetText(TestContext.Current.CancellationToken));
        string paragraph = initial.Parent!.GetText(TestContext.Current.CancellationToken);
        Assert.Equal("ater runs downhill.", paragraph);
        Assert.DoesNotContain(description.Alt!, paragraph, StringComparison.Ordinal);
    }

    private static PdfStructureNode InlineFigure(PdfStructureTree tree, string parentRole) =>
        Assert.Single(tree.Elements(), n =>
            n.StandardType == "Figure" && n.Parent?.StandardType == parentRole &&
            n.GetAttribute("Layout", "Placement") is PdfName { Value: "Inline" });

    private static PdfStructureNode DescriptiveFigure(
        PdfStructureTree tree, PdfStructureNode heading, PdfStructureNode initial) =>
        Assert.Single(tree.Elements(), n =>
            n.StandardType == "Figure" && !ReferenceEquals(n, heading) &&
            !ReferenceEquals(n, initial) && !string.IsNullOrWhiteSpace(n.Alt));

    private static byte[] ExactFixture(bool positive)
    {
        byte[] bytes = Convert.FromBase64String(positive ? PositivePdf : ControlPdf);
        Assert.Equal(positive ? 2076 : 2043, bytes.Length);
        string expected = positive
            ? "eacfbca13480d4dcc600eaa5519a6fadb3229015018cab61b6271d3c9617ab48"
            : "88d269e0aeda642c1c1ca4c84ddb2f2cc5d026c74206242fd150cb60f9bc0898";
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
        return bytes;
    }

    private sealed class MarkedPropertyProbe : PdfDevice
    {
        public int Sequences { get; private set; }
        public int ActualTextProperties { get; private set; }
        public List<int> Mcids { get; } = [];

        public override void BeginMarkedContent(string tag, PdfDictionary? properties)
        {
            Sequences++;
            if (properties?.Get("MCID") is PdfInteger id)
            {
                Mcids.Add((int)id.Value);
            }
            if (properties?.Get("ActualText") is not null)
            {
                ActualTextProperties++;
            }
        }
    }

    private const string PositivePdf =
        "JVBERi0xLjcKMSAwIG9iago8PCAvVHlwZSAvQ2F0YWxvZyAvUGFnZXMgMiAwIFIgL0xhbmcgKGVuLVVTKSAvTWFya0luZm8gPDwg" +
        "L01hcmtlZCB0cnVlID4+IC9TdHJ1Y3RUcmVlUm9vdCAxMyAwIFIgPj4KZW5kb2JqCjIgMCBvYmoKPDwgL1R5cGUgL1BhZ2VzIC9D" +
        "b3VudCAxIC9LaWRzIFszIDAgUl0gPj4KZW5kb2JqCjMgMCBvYmoKPDwgL1R5cGUgL1BhZ2UgL1BhcmVudCAyIDAgUiAvTWVkaWFC" +
        "b3ggWzAgMCAzMDAgMjIwXSAvU3RydWN0UGFyZW50cyAwIC9SZXNvdXJjZXMgPDwgL0ZvbnQgPDwgL0YxIDQgMCBSID4+ID4+IC9D" +
        "b250ZW50cyA1IDAgUiA+PgplbmRvYmoKNCAwIG9iago8PCAvVHlwZSAvRm9udCAvU3VidHlwZSAvVHlwZTEgL0Jhc2VGb250IC9I" +
        "ZWx2ZXRpY2EgL0VuY29kaW5nIC9XaW5BbnNpRW5jb2RpbmcgPj4KZW5kb2JqCjUgMCBvYmoKPDwgL0xlbmd0aCAzOTggPj4Kc3Ry" +
        "ZWFtCnEKMCBnCi9GaWd1cmUgPDwgL01DSUQgMCA+PiBCREMKMzYgMTY4IDQgMjIgcmUgNTIgMTY4IDQgMjIgcmUgNDAgMTY4IDEy" +
        "IDQgcmUgZgo2MiAxNjggNCAyMiByZSA2NiAxODYgMTIgNCByZSA3OCAxNzggNCAxMiByZSA2NiAxNzggMTIgNCByZSBmCkVNQwov" +
        "RmlndXJlIDw8IC9NQ0lEIDEgPj4gQkRDCjIgdyAwIEogMCBqCjM2IDEyOSBtIDQwIDExNCBsIDQ0IDEyNCBsIDQ4IDExNCBsIDUy" +
        "IDEyOSBsIFMKRU1DCi9TcGFuIDw8IC9NQ0lEIDIgPj4gQkRDCkJUIC9GMSAxNiBUZiAxIDAgMCAxIDU0IDExNCBUbSAoYXRlciBy" +
        "dW5zIGRvd25oaWxsLikgVGogRVQKRU1DCi9GaWd1cmUgPDwgL01DSUQgMyA+PiBCREMKMzggNTcgMTQgMTQgcmUgZgo1OCA1NyBt" +
        "IDcyIDU3IGwgNjUgNzEgbCBoIGYKRU1DClEKZW5kc3RyZWFtCmVuZG9iago2IDAgb2JqCjw8IC9UeXBlIC9TdHJ1Y3RFbGVtIC9T" +
        "IC9IMSAvUCAxNCAwIFIgL1BnIDMgMCBSIC9LIDcgMCBSID4+CmVuZG9iago3IDAgb2JqCjw8IC9UeXBlIC9TdHJ1Y3RFbGVtIC9T" +
        "IC9GaWd1cmUgL1AgNiAwIFIgL1BnIDMgMCBSIC9LIDAgL0EgPDwgL08gL0xheW91dCAvUGxhY2VtZW50IC9JbmxpbmUgPj4gL0Fj" +
        "dHVhbFRleHQgKFVQKSA+PgplbmRvYmoKOCAwIG9iago8PCAvVHlwZSAvU3RydWN0RWxlbSAvUyAvUCAvUCAxNCAwIFIgL1BnIDMg" +
        "MCBSIC9LIFs5IDAgUiAxMCAwIFJdID4+CmVuZG9iago5IDAgb2JqCjw8IC9UeXBlIC9TdHJ1Y3RFbGVtIC9TIC9GaWd1cmUgL1Ag" +
        "OCAwIFIgL1BnIDMgMCBSIC9LIDEgL0EgPDwgL08gL0xheW91dCAvUGxhY2VtZW50IC9JbmxpbmUgPj4gL0FjdHVhbFRleHQgKFcp" +
        "ID4+CmVuZG9iagoxMCAwIG9iago8PCAvVHlwZSAvU3RydWN0RWxlbSAvUyAvU3BhbiAvUCA4IDAgUiAvUGcgMyAwIFIgL0sgMiA+" +
        "PgplbmRvYmoKMTEgMCBvYmoKPDwgL1R5cGUgL1N0cnVjdEVsZW0gL1MgL0ZpZ3VyZSAvUCAxNCAwIFIgL1BnIDMgMCBSIC9LIDMg" +
        "L0FsdCAoQSBzcXVhcmUgYmVzaWRlIGEgdHJpYW5nbGUpID4+CmVuZG9iagoxMiAwIG9iago8PCAvTnVtcyBbMCBbNyAwIFIgOSAw" +
        "IFIgMTAgMCBSIDExIDAgUl1dID4+CmVuZG9iagoxMyAwIG9iago8PCAvVHlwZSAvU3RydWN0VHJlZVJvb3QgL0sgMTQgMCBSIC9Q" +
        "YXJlbnRUcmVlIDEyIDAgUiAvUGFyZW50VHJlZU5leHRLZXkgMSA+PgplbmRvYmoKMTQgMCBvYmoKPDwgL1R5cGUgL1N0cnVjdEVs" +
        "ZW0gL1MgL0RvY3VtZW50IC9QIDEzIDAgUiAvSyBbNiAwIFIgOCAwIFIgMTEgMCBSXSA+PgplbmRvYmoKeHJlZgowIDE1CjAwMDAw" +
        "MDAwMDAgNjU1MzUgZiAKMDAwMDAwMDAwOSAwMDAwMCBuIAowMDAwMDAwMTI0IDAwMDAwIG4gCjAwMDAwMDAxODEgMDAwMDAgbiAK" +
        "MDAwMDAwMDMyNCAwMDAwMCBuIAowMDAwMDAwNDIxIDAwMDAwIG4gCjAwMDAwMDA4NjkgMDAwMDAgbiAKMDAwMDAwMDk0NCAwMDAw" +
        "MCBuIAowMDAwMDAxMDc0IDAwMDAwIG4gCjAwMDAwMDExNTcgMDAwMDAgbiAKMDAwMDAwMTI4NiAwMDAwMCBuIAowMDAwMDAxMzU5" +
        "IDAwMDAwIG4gCjAwMDAwMDE0NjkgMDAwMDAgbiAKMDAwMDAwMTUyOSAwMDAwMCBuIAowMDAwMDAxNjIzIDAwMDAwIG4gCnRyYWls" +
        "ZXIKPDwgL1NpemUgMTUgL1Jvb3QgMSAwIFIgPj4Kc3RhcnR4cmVmCjE3MTAKJSVFT0YK";

    private const string ControlPdf =
        "JVBERi0xLjcKMSAwIG9iago8PCAvVHlwZSAvQ2F0YWxvZyAvUGFnZXMgMiAwIFIgL0xhbmcgKGVuLVVTKSAvTWFya0luZm8gPDwg" +
        "L01hcmtlZCB0cnVlID4+IC9TdHJ1Y3RUcmVlUm9vdCAxMyAwIFIgPj4KZW5kb2JqCjIgMCBvYmoKPDwgL1R5cGUgL1BhZ2VzIC9D" +
        "b3VudCAxIC9LaWRzIFszIDAgUl0gPj4KZW5kb2JqCjMgMCBvYmoKPDwgL1R5cGUgL1BhZ2UgL1BhcmVudCAyIDAgUiAvTWVkaWFC" +
        "b3ggWzAgMCAzMDAgMjIwXSAvU3RydWN0UGFyZW50cyAwIC9SZXNvdXJjZXMgPDwgL0ZvbnQgPDwgL0YxIDQgMCBSID4+ID4+IC9D" +
        "b250ZW50cyA1IDAgUiA+PgplbmRvYmoKNCAwIG9iago8PCAvVHlwZSAvRm9udCAvU3VidHlwZSAvVHlwZTEgL0Jhc2VGb250IC9I" +
        "ZWx2ZXRpY2EgL0VuY29kaW5nIC9XaW5BbnNpRW5jb2RpbmcgPj4KZW5kb2JqCjUgMCBvYmoKPDwgL0xlbmd0aCAzOTggPj4Kc3Ry" +
        "ZWFtCnEKMCBnCi9GaWd1cmUgPDwgL01DSUQgMCA+PiBCREMKMzYgMTY4IDQgMjIgcmUgNTIgMTY4IDQgMjIgcmUgNDAgMTY4IDEy" +
        "IDQgcmUgZgo2MiAxNjggNCAyMiByZSA2NiAxODYgMTIgNCByZSA3OCAxNzggNCAxMiByZSA2NiAxNzggMTIgNCByZSBmCkVNQwov" +
        "RmlndXJlIDw8IC9NQ0lEIDEgPj4gQkRDCjIgdyAwIEogMCBqCjM2IDEyOSBtIDQwIDExNCBsIDQ0IDEyNCBsIDQ4IDExNCBsIDUy" +
        "IDEyOSBsIFMKRU1DCi9TcGFuIDw8IC9NQ0lEIDIgPj4gQkRDCkJUIC9GMSAxNiBUZiAxIDAgMCAxIDU0IDExNCBUbSAoYXRlciBy" +
        "dW5zIGRvd25oaWxsLikgVGogRVQKRU1DCi9GaWd1cmUgPDwgL01DSUQgMyA+PiBCREMKMzggNTcgMTQgMTQgcmUgZgo1OCA1NyBt" +
        "IDcyIDU3IGwgNjUgNzEgbCBoIGYKRU1DClEKZW5kc3RyZWFtCmVuZG9iago2IDAgb2JqCjw8IC9UeXBlIC9TdHJ1Y3RFbGVtIC9T" +
        "IC9IMSAvUCAxNCAwIFIgL1BnIDMgMCBSIC9LIDcgMCBSID4+CmVuZG9iago3IDAgb2JqCjw8IC9UeXBlIC9TdHJ1Y3RFbGVtIC9T" +
        "IC9GaWd1cmUgL1AgNiAwIFIgL1BnIDMgMCBSIC9LIDAgL0EgPDwgL08gL0xheW91dCAvUGxhY2VtZW50IC9JbmxpbmUgPj4gPj4K" +
        "ZW5kb2JqCjggMCBvYmoKPDwgL1R5cGUgL1N0cnVjdEVsZW0gL1MgL1AgL1AgMTQgMCBSIC9QZyAzIDAgUiAvSyBbOSAwIFIgMTAg" +
        "MCBSXSA+PgplbmRvYmoKOSAwIG9iago8PCAvVHlwZSAvU3RydWN0RWxlbSAvUyAvRmlndXJlIC9QIDggMCBSIC9QZyAzIDAgUiAv" +
        "SyAxIC9BIDw8IC9PIC9MYXlvdXQgL1BsYWNlbWVudCAvSW5saW5lID4+ID4+CmVuZG9iagoxMCAwIG9iago8PCAvVHlwZSAvU3Ry" +
        "dWN0RWxlbSAvUyAvU3BhbiAvUCA4IDAgUiAvUGcgMyAwIFIgL0sgMiA+PgplbmRvYmoKMTEgMCBvYmoKPDwgL1R5cGUgL1N0cnVj" +
        "dEVsZW0gL1MgL0ZpZ3VyZSAvUCAxNCAwIFIgL1BnIDMgMCBSIC9LIDMgL0FsdCAoQSBzcXVhcmUgYmVzaWRlIGEgdHJpYW5nbGUp" +
        "ID4+CmVuZG9iagoxMiAwIG9iago8PCAvTnVtcyBbMCBbNyAwIFIgOSAwIFIgMTAgMCBSIDExIDAgUl1dID4+CmVuZG9iagoxMyAw" +
        "IG9iago8PCAvVHlwZSAvU3RydWN0VHJlZVJvb3QgL0sgMTQgMCBSIC9QYXJlbnRUcmVlIDEyIDAgUiAvUGFyZW50VHJlZU5leHRL" +
        "ZXkgMSA+PgplbmRvYmoKMTQgMCBvYmoKPDwgL1R5cGUgL1N0cnVjdEVsZW0gL1MgL0RvY3VtZW50IC9QIDEzIDAgUiAvSyBbNiAw" +
        "IFIgOCAwIFIgMTEgMCBSXSA+PgplbmRvYmoKeHJlZgowIDE1CjAwMDAwMDAwMDAgNjU1MzUgZiAKMDAwMDAwMDAwOSAwMDAwMCBu" +
        "IAowMDAwMDAwMTI0IDAwMDAwIG4gCjAwMDAwMDAxODEgMDAwMDAgbiAKMDAwMDAwMDMyNCAwMDAwMCBuIAowMDAwMDAwNDIxIDAw" +
        "MDAwIG4gCjAwMDAwMDA4NjkgMDAwMDAgbiAKMDAwMDAwMDk0NCAwMDAwMCBuIAowMDAwMDAxMDU3IDAwMDAwIG4gCjAwMDAwMDEx" +
        "NDAgMDAwMDAgbiAKMDAwMDAwMTI1MyAwMDAwMCBuIAowMDAwMDAxMzI2IDAwMDAwIG4gCjAwMDAwMDE0MzYgMDAwMDAgbiAKMDAw" +
        "MDAwMTQ5NiAwMDAwMCBuIAowMDAwMDAxNTkwIDAwMDAwIG4gCnRyYWlsZXIKPDwgL1NpemUgMTUgL1Jvb3QgMSAwIFIgPj4Kc3Rh" +
        "cnR4cmVmCjE2NzcKJSVFT0YK";
}
