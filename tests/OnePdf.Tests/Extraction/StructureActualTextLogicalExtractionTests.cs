// SPDX-License-Identifier: MIT
// Issue9: exact original pair from draft8; strings are an independent literal oracle.
using System;
using System.Linq;
using System.Security.Cryptography;
using Xunit;

namespace OnePdf.Tests.Extraction;

public class StructureActualTextLogicalExtractionTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DocumentLogicalRouteHonorsStructureReplacement(bool positive)
    {
        using PdfDocument doc = PdfDocument.Open(ExactFixture(positive));
#if ISSUE9_BASELINE
        // The existing glyph-derived document route is the before-fix comparison.
        var pages = doc.ExtractText(cancellationToken: TestContext.Current.CancellationToken).Select(p => p.Text).ToArray();
#else
        var pages = doc.ExtractLogicalText(TestContext.Current.CancellationToken);
#endif
        Assert.Single(pages);
        Assert.Equal(Expected(positive), pages[0]);
        AssertLegacyContracts(doc);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PageLogicalRouteHonorsStructureReplacement(bool positive)
    {
        using PdfDocument doc = PdfDocument.Open(ExactFixture(positive));
#if ISSUE9_BASELINE
        string text = doc.Pages[0].ExtractText(cancellationToken: TestContext.Current.CancellationToken).Text;
#else
        string text = doc.Pages[0].ExtractLogicalText(TestContext.Current.CancellationToken);
#endif
        Assert.Equal(Expected(positive), text);
        AssertLegacyContracts(doc);
    }

    private static string Expected(bool positive) =>
        positive ? "UP\n\nWater runs downhill." : "ater runs downhill.";

    private static void AssertLegacyContracts(PdfDocument doc)
    {
        Assert.Equal("ater runs downhill.", doc.Pages[0].ExtractText(cancellationToken: TestContext.Current.CancellationToken).Text);
        PdfStructureTree tree = Assert.IsType<PdfStructureTree>(doc.StructureTree);
        PdfStructureNode heading = Assert.Single(tree.Elements(), n => n.StandardType == "H1");
        PdfStructureNode paragraph = Assert.Single(tree.Elements(), n => n.StandardType == "P");
        Assert.Equal(string.Empty, heading.GetText(TestContext.Current.CancellationToken));
        Assert.Equal("ater runs downhill.", paragraph.GetText(TestContext.Current.CancellationToken));
    }

#if !ISSUE9_BASELINE
    // Ordinary in-memory edits of the exact originals exercise the new public contract's boundaries.
    public class Boundaries
    {
        [Fact]
        public void OuterReplacementIsAppliedOnce()
        {
            using PdfDocument doc = PdfDocument.Open(ExactFixture(true), new PdfOpenOptions { AllowEditing = true });
            PdfStructureNode paragraph = Assert.Single(doc.StructureTree!.Elements(), n => n.StandardType == "P");
            paragraph.ActualText = "Whole paragraph";
            Assert.Equal("UP\n\nWhole paragraph", doc.Pages[0].ExtractLogicalText(TestContext.Current.CancellationToken));
            Assert.Equal("ater runs downhill.", paragraph.GetText(TestContext.Current.CancellationToken));
        }

        [Fact]
        public void EmptyReplacementSuppressesItsDescendants()
        {
            using PdfDocument doc = PdfDocument.Open(ExactFixture(true), new PdfOpenOptions { AllowEditing = true });
            PdfStructureNode paragraph = Assert.Single(doc.StructureTree!.Elements(), n => n.StandardType == "P");
            paragraph.ActualText = string.Empty;
            Assert.Equal("UP", doc.Pages[0].ExtractLogicalText(TestContext.Current.CancellationToken));
        }

        [Fact]
        public void UntaggedControlFallsBackToExistingReadingOrder()
        {
            using PdfDocument doc = PdfDocument.Open(ExactFixture(false), new PdfOpenOptions { AllowEditing = true });
            doc.RemoveTags(cancellationToken: TestContext.Current.CancellationToken);
            Assert.Null(doc.StructureTree);
            Assert.Equal("ater runs downhill.", doc.Pages[0].ExtractLogicalText(TestContext.Current.CancellationToken));
            Assert.Equal("ater runs downhill.", Assert.Single(doc.ExtractLogicalText(TestContext.Current.CancellationToken)));
        }

        [Fact]
        public void BothLogicalRoutesHonorCancellation()
        {
            using PdfDocument doc = PdfDocument.Open(ExactFixture(true));
            using var canceled = new System.Threading.CancellationTokenSource();
            canceled.Cancel();
            Assert.Throws<OperationCanceledException>(() => doc.ExtractLogicalText(canceled.Token));
            Assert.Throws<OperationCanceledException>(() => doc.Pages[0].ExtractLogicalText(canceled.Token));
        }
    }
#endif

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
