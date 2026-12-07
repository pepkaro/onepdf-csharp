// SPDX-License-Identifier: MIT
using System;
using System.Security.Cryptography;
using Xunit;

namespace OnePdf.Tests.Navigation;

// ISO 32000-1 12.3.2.2: nullable destination positions and zero zoom semantics.
// This checks the documented public model, not interactive viewer state.
public sealed class DestinationNullZeroTests
{
    private const string Pdf = "JVBERi0xLjcKJSBPcmlnaW5hbCBNSVQgZGVzdGluYXRpb24gb3BlcmFuZHMKMSAwIG9iago8PCAvVHlwZSAvQ2F0YWxvZyAvUGFnZXMgMiAwIFIgL05hbWVzIDw8IC9EZXN0cyA1IDAgUiA+PiA+PgplbmRvYmoKMiAwIG9iago8PCAvVHlwZSAvUGFnZXMgL0tpZHMgWzMgMCBSXSAvQ291bnQgMSA+PgplbmRvYmoKMyAwIG9iago8PCAvVHlwZSAvUGFnZSAvUGFyZW50IDIgMCBSIC9NZWRpYUJveCBbMCAwIDIwMCAxMDBdIC9SZXNvdXJjZXMgPDwgPj4gL0NvbnRlbnRzIDQgMCBSID4+CmVuZG9iago0IDAgb2JqCjw8IC9MZW5ndGggMjEgPj4Kc3RyZWFtCjAgZyAyNCAzMiAxMiAxNiByZSBmCmVuZHN0cmVhbQplbmRvYmoKNSAwIG9iago8PCAvTmFtZXMgWyhjYXNlMDEpIFszIDAgUiAvWFlaIG51bGwgbnVsbCBudWxsXSAoY2FzZTAyKSBbMyAwIFIgL1hZWiAwIDAgMF0gKGNhc2UwMykgWzMgMCBSIC9YWVogMCBudWxsIDEuMjVdIChjYXNlMDQpIFszIDAgUiAvWFlaIG51bGwgMCAxLjI1XSAoY2FzZTA1KSBbMyAwIFIgL0ZpdEggbnVsbF0gKGNhc2UwNikgWzMgMCBSIC9GaXRIIDBdIChjYXNlMDcpIFszIDAgUiAvRml0ViBudWxsXSAoY2FzZTA4KSBbMyAwIFIgL0ZpdFYgMF1dID4+CmVuZG9iagp4cmVmCjAgNgowMDAwMDAwMDAwIDY1NTM1IGYgCjAwMDAwMDAwNDUgMDAwMDAgbiAKMDAwMDAwMDEyMCAwMDAwMCBuIAowMDAwMDAwMTc3IDAwMDAwIG4gCjAwMDAwMDAyODEgMDAwMDAgbiAKMDAwMDAwMDM1MSAwMDAwMCBuIAp0cmFpbGVyCjw8IC9TaXplIDYgL1Jvb3QgMSAwIFIgPj4Kc3RhcnR4cmVmCjYyMAolJUVPRgo=";

    [Theory]
    [InlineData("case01", "XYZ", null, null, null)]
    [InlineData("case02", "XYZ", 0.0, 0.0, null)]
    [InlineData("case03", "XYZ", 0.0, null, 1.25)]
    [InlineData("case04", "XYZ", null, 0.0, 1.25)]
    [InlineData("case05", "FitH", null, null, null)]
    [InlineData("case06", "FitH", null, 0.0, null)]
    [InlineData("case07", "FitV", null, null, null)]
    [InlineData("case08", "FitV", 0.0, null, null)]
    [Trait("Section", "12.3.2.2")]
    public void NamedDestinationRetainsNullPositionAndZeroZoomMeaning(string name, string fit, double? left, double? top, double? zoom)
    {
        byte[] bytes = Convert.FromBase64String(Pdf);
        Assert.Equal("0e6cf7d7f9ba735528bb0eecf328d37f7b9aad23fe195caa1a191c1dd603397f", Convert.ToHexStringLower(SHA256.HashData(bytes)));
        using PdfDocument document = PdfDocument.Open(bytes);
        PdfDestination destination = Assert.IsType<PdfDestination>(document.GetNamedDestination(name));
        Assert.Equal(0, destination.PageIndex);
        Assert.Equal(fit, destination.FitType);
        Assert.Equal(left, destination.Left);
        Assert.Equal(top, destination.Top);
        Assert.Equal(zoom, destination.Zoom);
        Assert.Null(destination.Bottom);
        Assert.Null(destination.Right);
        Assert.False(destination.IsRemotePage);
        Assert.False(destination.IsStructureDestination);
    }
}
