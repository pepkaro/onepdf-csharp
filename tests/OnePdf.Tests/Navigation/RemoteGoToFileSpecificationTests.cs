// SPDX-License-Identifier: MIT
using System;
using System.Security.Cryptography;
using Xunit;

namespace OnePdf.Tests.Navigation;

// Frozen original semantic draft; does not perform an action or open a target file.
public sealed class RemoteGoToFileSpecificationTests
{
    private const string Pdf = "JVBERi0xLjcKJSBPcmlnaW5hbCBNSVQgSVNPLUdPVE9SLUZJTEVTUEVDLVVOSUNPREUtMDEKMSAwIG9iago8PCAvVHlwZSAvQ2F0YWxvZyAvUGFnZXMgMiAwIFIgPj4KZW5kb2JqCjIgMCBvYmoKPDwgL1R5cGUgL1BhZ2VzIC9LaWRzIFszIDAgUl0gL0NvdW50IDEgPj4KZW5kb2JqCjMgMCBvYmoKPDwgL1R5cGUgL1BhZ2UgL1BhcmVudCAyIDAgUiAvTWVkaWFCb3ggWzAgMCAxNjAgMTAwXSAvUmVzb3VyY2VzIDw8ID4+IC9Db250ZW50cyA0IDAgUiAvQW5ub3RzIFs1IDAgUiA2IDAgUiA3IDAgUl0gPj4KZW5kb2JqCjQgMCBvYmoKPDwgL0xlbmd0aCAyNSA+PgpzdHJlYW0KcSAwIGcgMTIgMTIgMTIgMTIgcmUgZiBRCmVuZHN0cmVhbQplbmRvYmoKNSAwIG9iago8PCAvVHlwZSAvQW5ub3QgL1N1YnR5cGUgL0xpbmsgL1AgMyAwIFIgL1JlY3QgWzEyIDQ4IDQyIDY4XSAvQm9yZGVyIFswIDAgMF0gL0EgPDwgL1MgL0dvVG9SIC9GIChTSU1QTEUucGRmKSAvRCBbMCAvRml0XSA+PiA+PgplbmRvYmoKNiAwIG9iago8PCAvVHlwZSAvQW5ub3QgL1N1YnR5cGUgL0xpbmsgL1AgMyAwIFIgL1JlY3QgWzU0IDQ4IDg0IDY4XSAvQm9yZGVyIFswIDAgMF0gL0EgPDwgL1MgL0dvVG9SIC9GIDw8IC9UeXBlIC9GaWxlc3BlYyAvRiAoTEVHQUNZLnBkZikgPj4gL0QgWzAgL0ZpdF0gPj4gPj4KZW5kb2JqCjcgMCBvYmoKPDwgL1R5cGUgL0Fubm90IC9TdWJ0eXBlIC9MaW5rIC9QIDMgMCBSIC9SZWN0IFs5NiA0OCAxMjYgNjhdIC9Cb3JkZXIgWzAgMCAwXSAvQSA8PCAvUyAvR29Ub1IgL0YgOCAwIFIgL0QgWzAgL0ZpdF0gPj4gPj4KZW5kb2JqCjggMCBvYmoKPDwgL1R5cGUgL0ZpbGVzcGVjIC9GIChGQUxMQkFDSy5wZGYpIC9VRiA8RkVGRjAwNTIwMEU5MDA3MzAwNzUwMDZEMDBFOTAwMkUwMDcwMDA2NDAwNjY+ID4+CmVuZG9iagp4cmVmCjAgOQowMDAwMDAwMDAwIDY1NTM1IGYgCjAwMDAwMDAwNTQgMDAwMDAgbiAKMDAwMDAwMDEwMyAwMDAwMCBuIAowMDAwMDAwMTYwIDAwMDAwIG4gCjAwMDAwMDAyOTIgMDAwMDAgbiAKMDAwMDAwMDM2NiAwMDAwMCBuIAowMDAwMDAwNTA3IDAwMDAwIG4gCjAwMDAwMDA2NzMgMDAwMDAgbiAKMDAwMDAwMDgwOCAwMDAwMCBuIAp0cmFpbGVyCjw8IC9TaXplIDkgL1Jvb3QgMSAwIFIgPj4Kc3RhcnR4cmVmCjkxNAolJUVPRgo=";

    [Theory]
    [InlineData(0, "SIMPLE.pdf")]
    [InlineData(1, "LEGACY.pdf")]
    [InlineData(2, "R\u00e9sum\u00e9.pdf")]
    [Trait("Section", "7.11.3")]
    public void ActionFileNamePreservesSupportedFileSpecificationText(int linkIndex, string expected)
    {
        byte[] bytes = Convert.FromBase64String(Pdf);
        Assert.Equal("f2be9d269c5b368ea52ba15ec8ddbc3ee9a1af22543202acb724e882d96c8e85", Convert.ToHexStringLower(SHA256.HashData(bytes)));
        using PdfDocument document = PdfDocument.Open(bytes);
        Assert.Single(document.Pages);
        Assert.Equal(3, document.Pages[0].Links.Count);
        PdfAction action = Assert.IsType<PdfAction>(document.Pages[0].Links[linkIndex].Action);
        Assert.Equal("GoToR", action.ActionType);
        Assert.Equal(expected, action.FileName);
        PdfDestination destination = Assert.IsType<PdfDestination>(action.Destination);
        Assert.True(destination.IsRemotePage);
        Assert.Equal(0, destination.PageIndex);
        Assert.Equal("Fit", destination.FitType);
        Assert.Null(destination.Page);
        Assert.Null(destination.Left);
        Assert.Null(destination.Top);
        Assert.Null(destination.Zoom);
    }
}
