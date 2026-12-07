// SPDX-License-Identifier: MIT
// Semantic characterization of the same original pair; no pixel or new parser coverage claim.
using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using OnePdf;
using Xunit;
namespace OnePdf.Tests.PageGeometry;
public sealed class PrintBoxDisplayMetadataTests
{
    private const string ExplicitPdf="H4sIAAAAAAACA22SX0vDMBTF3/MpzssetUmaZBVk4F8QFWXuTXyINquR2owkgvrpvenKFGYhpf3de3LPaTO7P788EIdzNsNd9J0fbI/bqxU2tnMHz+FjaG30LqH1adPbL7yEIcfQJybAEZ7f2PExqtXXxqE6s9n2oUN1T9oESQ1LLBbMDW1plHuCbV91RlMyBKpr3yY81kX39EdY/yss9+hIuJ1T3brW29PwiUdOQCoOIfkT7R7DZsSyEEhagjdUWEX/PhbmBrWB0AZNEZz2zrVjwSjIBqLhaIrgJOYRH3EoBUHLFLx0KXzEF0pCBheLkmfIZCxBbZ0tQ7bZ0fNvJPUn0o0buvyKI1nqKUdn3xlHx2i0LEEgDKLDmhUjUpZXyjCSWqJRpWvXYhpQnCJVE+EcWo7bTCKyME2ZzHxGt6aJmvHdBaN1rbHGjuk5tpVhxwQ3+8zUe6yeq1+Wo/W9i2PyB//toMsHCuX/T8clZRvz6EkLzWazi7tL9gOaAbtMpgIAAA==";
    private const string DefaultPdf="H4sIAAAAAAACA22SX0vDMBTF3/MpzssetUnaZB3IwH8DUVGmb8OHaLMa6ZqRRHB+em+6MoVZSGnOvSfnd9tOHq8WJ+J0yiZ4CK51velwf/OMrWntyav/7BsTnI1oXNx2Zoc336fgu8gEOPzrBzs7Q/G821oUlyaZzrcoHskbIalhifmc2b7JjfLIsO8rLiklQaC4dU3Eqsy+lz/G8l9jvgdLxn1OcW8bZy78F1aSQ0hIWoLXL+QJbjMUphqlhlAaNSf9orO2GQq6gqwhao46G85DGuQZR1VB0NJZXtroP8MbIRPJfJ7B+0QEEdUeYemTSZaef9mrP+x3tm/TO2Yy12MK1mwYR8sompAlJWkEizXLIFLmLc0wKKVEXeWuQ4uuQeNkazUqnEPJ4ZjRRAhjygjzFeyaEhXjhwtaqVJhjYOmpthX+oMmuD7WdHmklUr8aikY19kwTP7kvi1UfkE+f+jxv4jJhDQwVTPJJpPrhwX7AeM3s/qPAgAA";
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PrintBoxesRemainSeparateFromEffectiveDisplayBox(bool explicitCrop)
    {
        byte[] bytes=Expand(explicitCrop?ExplicitPdf:DefaultPdf,explicitCrop?"52a6cfcf0e5fc1b874bcd4a3230ada986a193c4e7df43660cda04a495dda1ddc":"4974ce5ee0d295eac45a04e89b2460c01066716bb248c7b13e049f96fe534022");
        using PdfDocument doc=PdfDocument.Open(bytes);
        Assert.Single(doc.Pages);PdfPage page=doc.Pages[0];
        Assert.Equal(explicitCrop?new PdfRectangle(0,0,240,120):new PdfRectangle(20,12,212,108),page.MediaBox);
        Assert.Equal(new PdfRectangle(20,12,212,108),page.CropBox);
        Assert.Equal(new PdfRectangle(76,36,156,80),page.TrimBox);
        Assert.Equal(new PdfRectangle(64,28,180,88),page.BleedBox);
        Assert.Equal(new PdfRectangle(90,44,144,68),page.ArtBox);
        Assert.Equal(explicitCrop,page.Dictionary.ContainsKey("CropBox"));
        PdfPageSize size=page.GetDisplaySize();Assert.Equal(192,size.Width);Assert.Equal(96,size.Height);
        TestContext.Current.TestOutputHelper!.WriteLine($"SEMANTIC explicit={explicitCrop} MediaBox={page.MediaBox} CropBox={page.CropBox} TrimBox={page.TrimBox} BleedBox={page.BleedBox} ArtBox={page.ArtBox} display={size.Width}x{size.Height}");
    }
    private static byte[] Expand(string data,string expected)
    {
        using var input=new MemoryStream(Convert.FromBase64String(data));using var gzip=new GZipStream(input,CompressionMode.Decompress);using var output=new MemoryStream();gzip.CopyTo(output);
        byte[] bytes=output.ToArray();Assert.Equal(expected,Convert.ToHexStringLower(SHA256.HashData(bytes)));return bytes;
    }
}
