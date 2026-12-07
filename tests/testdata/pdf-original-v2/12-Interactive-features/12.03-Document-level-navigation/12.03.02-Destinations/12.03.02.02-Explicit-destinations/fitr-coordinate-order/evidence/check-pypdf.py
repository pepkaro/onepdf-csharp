# SPDX-License-Identifier: MIT
from pathlib import Path
import json,hashlib,importlib.metadata
import pypdf
p=Path(__file__).resolve().parent
assert importlib.metadata.version('pypdf')=='6.21.4'
freeze=json.loads((p/'freeze.json').read_text());data=(p/'original.pdf').read_bytes();assert hashlib.sha256(data).hexdigest()==freeze['pdfSha256']
r=pypdf.PdfReader(p/'original.pdf',strict=True);oracle=json.loads((p/'oracle.json').read_text());rows=[]
for expected in oracle['expected']:
 page=expected['pageIndex'];route=expected['route']
 if route=='named':
  d=r.named_destinations[expected['name']];actual={'pageIndex':r.get_destination_page_number(d),'fit':str(d.typ).removeprefix('/'),'tuple':[float(d.left),float(d.bottom),float(d.right),float(d.top)]};api='PdfReader.named_destinations / Destination coordinate properties'
 else:
  annot=r.pages[page]['/Annots'][0 if route=='direct-link' else 1].get_object();arr=annot['/Dest'] if route=='direct-link' else annot['/A']['/D'];target=next(i for i,q in enumerate(r.pages) if q.indirect_reference==arr[0]);actual={'pageIndex':target,'fit':str(arr[1]).removeprefix('/'),'tuple':[float(n) for n in arr[2:]]};api='Public annotation destination array via PdfReader'
 want={'pageIndex':page,'fit':'FitR','tuple':[expected[x] for x in ['left','bottom','right','top']]};assert actual==want,(expected,actual);rows.append({'route':route,'api':api,'actual':actual})
root=Path(pypdf.__file__).parent
receipt={'scope':'Independent semantic API/array checks only; no rendering or viewer navigation.','pypdf':importlib.metadata.version('pypdf'),'pdfSha256':hashlib.sha256(data).hexdigest(),'passed':len(rows),'rows':rows,'runtimeFiles':[{'file':str(x.relative_to(root)),'sha256':hashlib.sha256(x.read_bytes()).hexdigest()} for x in [root/'_reader.py',root/'generic/_data_structures.py']]}
(p/'pypdf-receipt.json').write_text(json.dumps(receipt,indent=2)+'\n');print(json.dumps(receipt,indent=2))
