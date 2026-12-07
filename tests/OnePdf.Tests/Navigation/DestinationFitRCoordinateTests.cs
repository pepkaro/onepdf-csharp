// SPDX-License-Identifier: MIT
using System;
using System.Security.Cryptography;
using Xunit;

namespace OnePdf.Tests.Navigation;

// Frozen semantic draft. No viewer navigation or raster acceptance claim.
public sealed class DestinationFitRCoordinateTests
{
    private const string Pdf = "JVBERi0xLjcKJSBPcmlnaW5hbCBNSVQgRml0UiBkZXN0aW5hdGlvbiB0dXBsZXMKMSAwIG9iago8PCAvVHlwZSAvQ2F0YWxvZyAvUGFnZXMgMiAwIFIgL05hbWVzIDw8IC9EZXN0cyA3IDAgUiA+PiA+PgplbmRvYmoKMiAwIG9iago8PCAvVHlwZSAvUGFnZXMgL0tpZHMgWzMgMCBSIDQgMCBSXSAvQ291bnQgMiA+PgplbmRvYmoKMyAwIG9iago8PCAvVHlwZSAvUGFnZSAvUGFyZW50IDIgMCBSIC9NZWRpYUJveCBbMCAwIDI0MCAxNjBdIC9Dcm9wQm94IFsyMCAzMCAyMjAgMTUwXSAvUm90YXRlIDAgL1Jlc291cmNlcyA8PCA+PiAvQ29udGVudHMgNSAwIFIgL0Fubm90cyBbOCAwIFIgOSAwIFJdID4+CmVuZG9iago0IDAgb2JqCjw8IC9UeXBlIC9QYWdlIC9QYXJlbnQgMiAwIFIgL01lZGlhQm94IFstNDAgLTIwIDIyMCAxODBdIC9Dcm9wQm94IFstMjAgMCAyMDAgMTYwXSAvUm90YXRlIDkwIC9SZXNvdXJjZXMgPDwgPj4gL0NvbnRlbnRzIDYgMCBSIC9Bbm5vdHMgWzEwIDAgUiAxMSAwIFJdID4+CmVuZG9iago1IDAgb2JqCjw8IC9MZW5ndGggMjYgPj4Kc3RyZWFtCnEgMCBnIDM1IDQ3IDExMCA3MiByZSBmIFEKZW5kc3RyZWFtCmVuZG9iago2IDAgb2JqCjw8IC9MZW5ndGggMjYgPj4Kc3RyZWFtCnEgMCBnIC0xMiAxMyA5NSA5NCByZSBmIFEKZW5kc3RyZWFtCmVuZG9iago3IDAgb2JqCjw8IC9OYW1lcyBbKGEtZml0KSBbMyAwIFIgL0ZpdFIgMzUgNDcgMTQ1IDExOV0gKGItZml0KSA8PCAvRCBbNCAwIFIgL0ZpdFIgLTEyIDEzIDgzIDEwN10gPj5dID4+CmVuZG9iago4IDAgb2JqCjw8IC9UeXBlIC9Bbm5vdCAvU3VidHlwZSAvTGluayAvUCAzIDAgUiAvUmVjdCBbMjQgMzQgNDQgNDRdIC9Cb3JkZXIgWzAgMCAwXSAvRGVzdCBbMyAwIFIgL0ZpdFIgMzUgNDcgMTQ1IDExOV0gPj4KZW5kb2JqCjkgMCBvYmoKPDwgL1R5cGUgL0Fubm90IC9TdWJ0eXBlIC9MaW5rIC9QIDMgMCBSIC9SZWN0IFs0OCAzNCA2OCA0NF0gL0JvcmRlciBbMCAwIDBdIC9BIDw8IC9TIC9Hb1RvIC9EIFszIDAgUiAvRml0UiAzNSA0NyAxNDUgMTE5XSA+PiA+PgplbmRvYmoKMTAgMCBvYmoKPDwgL1R5cGUgL0Fubm90IC9TdWJ0eXBlIC9MaW5rIC9QIDQgMCBSIC9SZWN0IFstMTYgNCA0IDE0XSAvQm9yZGVyIFswIDAgMF0gL0Rlc3QgWzQgMCBSIC9GaXRSIC0xMiAxMyA4MyAxMDddID4+CmVuZG9iagoxMSAwIG9iago8PCAvVHlwZSAvQW5ub3QgL1N1YnR5cGUgL0xpbmsgL1AgNCAwIFIgL1JlY3QgWzggNCAyOCAxNF0gL0JvcmRlciBbMCAwIDBdIC9BIDw8IC9TIC9Hb1RvIC9EIFs0IDAgUiAvRml0UiAtMTIgMTMgODMgMTA3XSA+PiA+PgplbmRvYmoKeHJlZgowIDEyCjAwMDAwMDAwMDAgNjU1MzUgZiAKMDAwMDAwMDA0OCAwMDAwMCBuIAowMDAwMDAwMTIzIDAwMDAwIG4gCjAwMDAwMDAxODYgMDAwMDAgbiAKMDAwMDAwMDM0NyAwMDAwMCBuIAowMDAwMDAwNTE1IDAwMDAwIG4gCjAwMDAwMDA1OTAgMDAwMDAgbiAKMDAwMDAwMDY2NSAwMDAwMCBuIAowMDAwMDAwNzc2IDAwMDAwIG4gCjAwMDAwMDA5MDQgMDAwMDAgbiAKMDAwMDAwMTA0NyAwMDAwMCBuIAowMDAwMDAxMTc1IDAwMDAwIG4gCnRyYWlsZXIKPDwgL1NpemUgMTIgL1Jvb3QgMSAwIFIgPj4Kc3RhcnR4cmVmCjEzMTcKJSVFT0YK";

    [Theory]
    [InlineData(0, 0, 35.0, 47.0, 145.0, 119.0)]
    [InlineData(0, 1, 35.0, 47.0, 145.0, 119.0)]
    [InlineData(0, 2, 35.0, 47.0, 145.0, 119.0)]
    [InlineData(1, 0, -12.0, 13.0, 83.0, 107.0)]
    [InlineData(1, 1, -12.0, 13.0, 83.0, 107.0)]
    [InlineData(1, 2, -12.0, 13.0, 83.0, 107.0)]
    [Trait("Section", "12.3.2.2")]
    public void FitRRetainsDefaultUserSpaceCoordinateOrder(int pageIndex, int route, double left, double bottom, double right, double top)
    {
        byte[] bytes = Convert.FromBase64String(Pdf);
        Assert.Equal("3905c2ea32fa870ec9aa4a454b1d9e28ef87fa09422563580ab8c8d873b8f71c", Convert.ToHexStringLower(SHA256.HashData(bytes)));
        using PdfDocument document = PdfDocument.Open(bytes);
        PdfDestination? candidate = route switch
        {
            0 => document.GetNamedDestination(pageIndex == 0 ? "a-fit" : "b-fit"),
            1 => document.Pages[pageIndex].Links[0].Destination,
            2 => document.Pages[pageIndex].Links[1].Action?.Destination,
            _ => throw new ArgumentOutOfRangeException(nameof(route))
        };
        PdfDestination destination = Assert.IsType<PdfDestination>(candidate);
        Assert.Equal(pageIndex, destination.PageIndex);
        Assert.Equal("FitR", destination.FitType);
        Assert.Equal(left, destination.Left);
        Assert.Equal(bottom, destination.Bottom);
        Assert.Equal(right, destination.Right);
        Assert.Equal(top, destination.Top);
        Assert.Null(destination.Zoom);
        Assert.NotNull(destination.Page);
        Assert.False(destination.IsRemotePage);
        Assert.False(destination.IsStructureDestination);
    }
}
