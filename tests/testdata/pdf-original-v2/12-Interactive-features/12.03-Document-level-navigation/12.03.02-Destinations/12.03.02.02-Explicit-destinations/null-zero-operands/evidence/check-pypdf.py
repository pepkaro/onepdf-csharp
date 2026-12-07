# SPDX-License-Identifier: MIT
from pathlib import Path
import json,hashlib,importlib.metadata
from pypdf import PdfReader
from pypdf.generic import NullObject
p=Path(__file__).resolve().parent
freeze=json.loads((p/'freeze.json').read_text());assert hashlib.sha256((p/'original.pdf').read_bytes()).hexdigest()==freeze['pdfSha256']
reader=PdfReader(p/'original.pdf',strict=True);assert len(reader.pages)==1
oracle=json.loads((p/'oracle.json').read_text());rows=[]
def value(v):return None if v is None or isinstance(v,NullObject) else float(v)
for expected in oracle['expected']:
 d=reader.named_destinations[expected['name']];assert reader.get_destination_page_number(d)==0
 actual={'name':expected['name'],'fit':str(d['/Type'])[1:],'left':value(d.get('/Left')),'top':value(d.get('/Top')),'rawZoom':value(d.get('/Zoom'))}
 exp={'name':expected['name'],'fit':expected['fit'],'left':expected['left'],'top':expected['top'],'rawZoom':expected['rawOperands'][2] if expected['fit']=='XYZ' else None}
 assert actual==exp,(actual,exp);rows.append(actual)
r={'api':'pypdf PdfReader.named_destinations / get_destination_page_number','version':importlib.metadata.version('pypdf'),'pdfSha256':freeze['pdfSha256'],'passed':len(rows),'rows':rows,'scope':'Independent raw semantic API check; pypdf preserves raw zoom zero, while the OnePDF contract normalizes it. No pixel or viewer-state equivalence.'}
(p/'pypdf-receipt.json').write_text(json.dumps(r,indent=2)+'\n');print(json.dumps(r,indent=2))
