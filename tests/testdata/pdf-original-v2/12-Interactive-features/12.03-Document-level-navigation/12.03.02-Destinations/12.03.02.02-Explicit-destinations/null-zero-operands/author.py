# SPDX-License-Identifier: MIT
from pathlib import Path
import json,hashlib,base64
p=Path(__file__).resolve().parent
cases=[
 ('case01','XYZ',[None,None,None],None,None,None),
 ('case02','XYZ',[0,0,0],0,0,None),
 ('case03','XYZ',[0,None,1.25],0,None,1.25),
 ('case04','XYZ',[None,0,1.25],None,0,1.25),
 ('case05','FitH',[None],None,None,None),
 ('case06','FitH',[0],None,0,None),
 ('case07','FitV',[None],None,None,None),
 ('case08','FitV',[0],0,None,None)]
# Literal semantics are fixed before asking any implementation for output.
rows=[{'name':name,'pageIndex':0,'fit':fit,'rawOperands':raw,'left':left,'top':top,'zoom':zoom} for name,fit,raw,left,top,zoom in cases]
oracle={'id':'ISO-DESTINATION-NULL-ZERO-01','license':'MIT','frozenBeforeProduct':True,'clause':'ISO 32000-1:2008 12.3.2.2 Table 151','contract':'Null coordinates retain an existing viewer coordinate; numeric zero is a real coordinate. Zero zoom has the same meaning as null zoom. This packet tests the public parsed representation, not actual viewer movement.','onePdfContract':'PdfDocument.GetNamedDestination returns nullable Left/Top and normalizes numeric zero Zoom to null.','expected':rows,'renderCaptures':0,'renderParityClaim':False,'upstreamMapping':None}
(p/'oracle.json').write_text(json.dumps(oracle,indent=2)+'\n')
content=b'0 g 24 32 12 16 re f\n'
def num(v):return 'null' if v is None else str(v)
names=' '.join('('+name+') [3 0 R /'+fit+' '+' '.join(map(num,raw))+']' for name,fit,raw,*_ in cases)
objects=[b'<< /Type /Catalog /Pages 2 0 R /Names << /Dests 5 0 R >> >>',b'<< /Type /Pages /Kids [3 0 R] /Count 1 >>',b'<< /Type /Page /Parent 2 0 R /MediaBox [0 0 200 100] /Resources << >> /Contents 4 0 R >>',b'<< /Length '+str(len(content)).encode()+b' >>\nstream\n'+content+b'endstream',('<< /Names ['+names+'] >>').encode()]
pdf=bytearray(b'%PDF-1.7\n% Original MIT destination operands\n');offsets=[0]
for i,o in enumerate(objects,1):offsets.append(len(pdf));pdf+=f'{i} 0 obj\n'.encode()+o+b'\nendobj\n'
xref=len(pdf);pdf+=f'xref\n0 {len(objects)+1}\n0000000000 65535 f \n'.encode()
for off in offsets[1:]:pdf+=f'{off:010d} 00000 n \n'.encode()
pdf+=f'trailer\n<< /Size {len(objects)+1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n'.encode();(p/'original.pdf').write_bytes(pdf)
models={}
for model in ['null-to-zero-position','zero-to-null-position','keep-zero-zoom']:
 wrong=[]
 for row in rows:
  d=dict(row)
  if model=='null-to-zero-position':
   for field in (['left','top'] if row['fit']=='XYZ' else ['top'] if row['fit']=='FitH' else ['left']):
    if d[field] is None:d[field]=0
  elif model=='zero-to-null-position':
   for field in ['left','top']:
    if d[field]==0:d[field]=None
  elif row['fit']=='XYZ' and row['rawOperands'][2]==0:d['zoom']=0
  if any(d[k]!=row[k] for k in ['left','top','zoom']):wrong.append(row['name'])
 models[model]={'failedNames':wrong,'failedRows':len(wrong)}
assert [models[x]['failedRows'] for x in models]==[5,5,1]
(p/'negative-controls.json').write_text(json.dumps(models,indent=2)+'\n')
sha=hashlib.sha256(pdf).hexdigest()
source='''// SPDX-License-Identifier: MIT
using System;
using System.Security.Cryptography;
using Xunit;

namespace OnePdf.Tests.Navigation;

// ISO 32000-1 12.3.2.2: nullable destination positions and zero zoom semantics.
// This checks the documented public model, not interactive viewer state.
public sealed class DestinationNullZeroTests
{
    private const string Pdf = "BASE64";

    [Theory]
'''
for name,fit,raw,left,top,zoom in cases:
 def cs(x):return 'null' if x is None else str(float(x))
 source+=f'    [InlineData("{name}", "{fit}", {cs(left)}, {cs(top)}, {cs(zoom)})]\n'
source+='''    [Trait("Section", "12.3.2.2")]
    public void NamedDestinationRetainsNullPositionAndZeroZoomMeaning(string name, string fit, double? left, double? top, double? zoom)
    {
        byte[] bytes = Convert.FromBase64String(Pdf);
        Assert.Equal("EXPECTED_HASH", Convert.ToHexStringLower(SHA256.HashData(bytes)));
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
'''
source=source.replace('BASE64',base64.b64encode(pdf).decode()).replace('EXPECTED_HASH',sha)
(p/'DestinationNullZeroTests.cs').write_text(source)
manifest={'id':oracle['id'],'license':'MIT','pdfBytes':len(pdf),'pdfSha256':sha,'oracleSha256':hashlib.sha256((p/'oracle.json').read_bytes()).hexdigest(),'sourceSha256':hashlib.sha256((p/'DestinationNullZeroTests.cs').read_bytes()).hexdigest(),'xrefOffsets':offsets[1:],'startxref':xref,'expectedUniqueRows':8,'stage':'Frozen original and oracle, no product or reference result yet','authorship':'Wholly original page, vector marker, named destination arrays, and literal nullable-value oracle; no upstream/private/borrowed PDF or font assets.'}
(p/'freeze.json').write_text(json.dumps(manifest,indent=2)+'\n');print(json.dumps(manifest,indent=2))
