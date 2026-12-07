// SPDX-License-Identifier: MIT
using System;
using System.Security.Cryptography;
using Xunit;

namespace OnePdf.Tests.Navigation;

// Frozen original semantic draft; does not perform an action or open a target file.
public sealed class RemoteGoToPageNumberTests
{
    private const string Pdf = "JVBERi0xLjcKJSBPcmlnaW5hbCBNSVQgSVNPLUdPVE9SLVpFUk8tQkFTRUQtUEFHRS0wMQoxIDAgb2JqCjw8IC9UeXBlIC9DYXRhbG9nIC9QYWdlcyAyIDAgUiA+PgplbmRvYmoKMiAwIG9iago8PCAvVHlwZSAvUGFnZXMgL0tpZHMgWzMgMCBSXSAvQ291bnQgMSA+PgplbmRvYmoKMyAwIG9iago8PCAvVHlwZSAvUGFnZSAvUGFyZW50IDIgMCBSIC9NZWRpYUJveCBbMCAwIDE2MCAxMDBdIC9SZXNvdXJjZXMgPDwgPj4gL0NvbnRlbnRzIDQgMCBSIC9Bbm5vdHMgWzUgMCBSIDYgMCBSIDcgMCBSXSA+PgplbmRvYmoKNCAwIG9iago8PCAvTGVuZ3RoIDI1ID4+CnN0cmVhbQpxIDAgZyAxMiAxMiAxMiAxMiByZSBmIFEKZW5kc3RyZWFtCmVuZG9iago1IDAgb2JqCjw8IC9UeXBlIC9Bbm5vdCAvU3VidHlwZSAvTGluayAvUCAzIDAgUiAvUmVjdCBbMTIgNDggNDIgNjhdIC9Cb3JkZXIgWzAgMCAwXSAvQSA8PCAvUyAvR29UbyAvRCBbMyAwIFIgL0ZpdF0gPj4gPj4KZW5kb2JqCjYgMCBvYmoKPDwgL1R5cGUgL0Fubm90IC9TdWJ0eXBlIC9MaW5rIC9QIDMgMCBSIC9SZWN0IFs1NCA0OCA4NCA2OF0gL0JvcmRlciBbMCAwIDBdIC9BIDw8IC9TIC9Hb1RvUiAvRiAoVEFSR0VULnBkZikgL0QgWzAgL0ZpdF0gPj4gPj4KZW5kb2JqCjcgMCBvYmoKPDwgL1R5cGUgL0Fubm90IC9TdWJ0eXBlIC9MaW5rIC9QIDMgMCBSIC9SZWN0IFs5NiA0OCAxMjYgNjhdIC9Cb3JkZXIgWzAgMCAwXSAvQSA8PCAvUyAvR29Ub1IgL0YgKFRBUkdFVC5wZGYpIC9EIFsyIC9YWVogMzUgNDcgMS4yNV0gPj4gPj4KZW5kb2JqCnhyZWYKMCA4CjAwMDAwMDAwMDAgNjU1MzUgZiAKMDAwMDAwMDA1MyAwMDAwMCBuIAowMDAwMDAwMTAyIDAwMDAwIG4gCjAwMDAwMDAxNTkgMDAwMDAgbiAKMDAwMDAwMDI5MSAwMDAwMCBuIAowMDAwMDAwMzY1IDAwMDAwIG4gCjAwMDAwMDA0OTMgMDAwMDAgbiAKMDAwMDAwMDYzNCAwMDAwMCBuIAp0cmFpbGVyCjw8IC9TaXplIDggL1Jvb3QgMSAwIFIgPj4Kc3RhcnR4cmVmCjc4NwolJUVPRgo=";

    [Theory]
    [InlineData(0, "GoTo", false, 0, "Fit", null, null, null)]
    [InlineData(1, "GoToR", true, 0, "Fit", null, null, null)]
    [InlineData(2, "GoToR", true, 2, "XYZ", 35.0, 47.0, 1.25)]
    [Trait("Section", "12.6.4.3")]
    public void RemotePageNumbersRetainZeroBasedIdentity(int linkIndex, string kind, bool remote, int pageIndex, string fit, double? left, double? top, double? zoom)
    {
        byte[] bytes = Convert.FromBase64String(Pdf);
        Assert.Equal("4976947d902a0002146f6780eeec47940566d8ef5c183de7ecee58be241785b3", Convert.ToHexStringLower(SHA256.HashData(bytes)));
        using PdfDocument document = PdfDocument.Open(bytes);
        Assert.Single(document.Pages);
        Assert.Equal(3, document.Pages[0].Links.Count);
        PdfAction action = Assert.IsType<PdfAction>(document.Pages[0].Links[linkIndex].Action);
        Assert.Equal(kind, action.ActionType);
        Assert.Equal(remote ? "TARGET.pdf" : null, action.FileName);
        PdfDestination destination = Assert.IsType<PdfDestination>(action.Destination);
        Assert.Equal(remote, destination.IsRemotePage);
        Assert.Equal(pageIndex, destination.PageIndex);
        Assert.Equal(fit, destination.FitType);
        Assert.Equal(left, destination.Left);
        Assert.Equal(top, destination.Top);
        Assert.Equal(zoom, destination.Zoom);
        Assert.Null(destination.Bottom);
        Assert.Null(destination.Right);
        Assert.False(destination.IsStructureDestination);
        if (remote) Assert.Null(destination.Page);
        else Assert.NotNull(destination.Page);
    }
}
