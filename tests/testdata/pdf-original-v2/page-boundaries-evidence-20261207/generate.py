# SPDX-License-Identifier: MIT
# Original page geometry and numeric probes; no external assets.
from pathlib import Path
import json,hashlib
ROOT=Path(__file__).resolve().parent
BATCH="ISO-PAGE-BOUNDARIES-DISPLAY-20261207"
SHAPES=[[8,8,24,16],[160,10,16,12],[12,72,20,16],[148,64,28,24],[80,40,24,12]]
VISIBLE=[20,12,212,108]
TRIM=[76,36,156,80];BLEED=[64,28,180,88];ART=[90,44,144,68]
def sha(b):return hashlib.sha256(b).hexdigest()
def content(dx,dy):
 return ("0 g\n"+"\n".join(f"{x+dx} {y+dy} {w} {h} re f" for x,y,w,h in SHAPES)+"\n").encode()
def pdf(media,crop,printboxes,dx,dy):
 c=content(dx,dy);box=lambda a:"["+" ".join(map(str,a))+"]"
 extra=("" if crop is None else " /CropBox "+box(crop))+(" /TrimBox "+box(TRIM)+" /BleedBox "+box(BLEED)+" /ArtBox "+box(ART) if printboxes else "")
 objects=[b"<< /Type /Catalog /Pages 2 0 R >>",b"<< /Type /Pages /Count 1 /Kids [3 0 R] >>",f"<< /Type /Page /Parent 2 0 R /MediaBox {box(media)}{extra} /Resources << >> /Contents 4 0 R /Rotate 0 >>".encode(),b"<< /Length "+str(len(c)).encode()+b" >>\nstream\n"+c+b"endstream"]
 out=bytearray(b"%PDF-1.7\n% Original MIT page-boundaries display controls\n");off=[]
 for i,obj in enumerate(objects,1):off.append(len(out));out.extend(f"{i} 0 obj\n".encode()+obj+b"\nendobj\n")
 pos=len(out);out.extend(b"xref\n0 5\n0000000000 65535 f \n")
 for n in off:out.extend(f"{n:010d} 00000 n \n".encode())
 out.extend(f"trailer\n<< /Size 5 /Root 1 0 R >>\nstartxref\n{pos}\n%%EOF\n".encode())
 for i,n in enumerate(off,1):assert out[n:].startswith(f"{i} 0 obj\n".encode())
 return bytes(out)
def shade(x,y,model):
 if model=="shift-origin":x-=20;y-=12
 hit=any(l<=x<l+w and b<=y<b+h for l,b,w,h in SHAPES)
 if model=="clip-to-trim":hit=hit and 56<=x<136 and 24<=y<68
 if model=="omit-content":hit=False
 return 0 if hit else 255
def main():
 (ROOT/"inputs").mkdir(exist_ok=True)
 cases=[("explicit-crop-print-boxes",[0,0,240,120],VISIBLE,True,20,12),("default-crop-print-boxes",VISIBLE,None,True,20,12),("flat-display-control",[0,0,192,96],None,False,0,0)]
 regions=[[f"ink-{i}",x+2,y+2,w-4,h-4,0] for i,(x,y,w,h) in enumerate(SHAPES)]
 regions += [["paper-bottom-center",40,4,96,16,255],["paper-left-middle",4,32,48,32,255],["paper-right-middle",120,28,68,28,255],["paper-top-center",48,72,80,20,255],["paper-corner",4,4,2,2,255],["paper-right-gutter",180,4,8,88,255],["paper-bottom-gutter",4,4,184,2,255],["paper-top-gutter",4,92,184,2,255]]
 visits=sum(w*h for _,x,y,w,h,g in regions)
 wrong={}
 for model in ["flat","clip-to-trim","shift-origin","omit-content"]:
  n=sum(shade(x+.5,y+.5,model)!=g for _,l,b,w,h,g in regions for y in range(b,b+h) for x in range(l,l+w));wrong[model]=n
 assert wrong["flat"]==0 and wrong["clip-to-trim"]==1008 and wrong["omit-content"]==1168 and wrong["shift-origin"]>0
 oracle={"batch":BATCH,"license":"MIT","page":[192,96],"dpis":[72,144],"shapes":SHAPES,"regions":regions,"visits72":visits,"wrongCounts72":wrong,"logicalBoxes":{"visible":VISIBLE,"trim":TRIM,"bleed":BLEED,"art":ART},"scope":"Two page-boundary display obligations, one normalized flat control. OnePDF semantic metadata checks are supplemental to existing box tests; no upstream/parity credit.","clauses":["7.7.3.3/Table30","14.11.2.1"]}
 ob=(json.dumps(oracle,sort_keys=True,separators=(",",":"))+"\n").encode();(ROOT/"inputs/oracle.json").write_bytes(ob)
 fixtures=[]
 for id,media,crop,pr,dx,dy in cases:
  data=pdf(media,crop,pr,dx,dy);file="inputs/"+id+".pdf";(ROOT/file).write_bytes(data)
  fixtures.append({"id":id,"file":file,"sha256":sha(data),"bytes":len(data),"width":192,"height":96,"dpis":[72,144],"media":media,"crop":crop,"printBoxes":pr})
 freeze={"batch":BATCH,"stage":"Frozen before reference capture","license":"MIT","authorship":"Independent original geometry, numeric oracle and PDF generation; no external input or font","generatorSha256":sha(Path(__file__).read_bytes()),"oracle":{"bytes":len(ob),"sha256":sha(ob)},"fixtures":fixtures,"regions":len(regions),"visits72":visits,"negativeWrong72":wrong,"newSemanticCoverageCredit":0,"newCanonicalUpstreamCredit":0}
 (ROOT/"freeze.json").write_text(json.dumps(freeze,indent=2)+"\n");print(json.dumps(freeze))
if __name__=="__main__":main()
