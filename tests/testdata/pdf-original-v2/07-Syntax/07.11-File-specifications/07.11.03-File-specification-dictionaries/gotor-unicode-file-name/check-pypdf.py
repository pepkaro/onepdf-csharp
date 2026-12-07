# SPDX-License-Identifier: MIT
# Unexecuted independent semantic check recipe; run in each original fixture folder.
from pathlib import Path
import json, hashlib, importlib.metadata
import pypdf
assert importlib.metadata.version("pypdf") == "6.21.4"
p=Path(__file__).resolve().parent
oracle=json.loads((p/"oracle.json").read_text())
freeze=json.loads((p/"freeze.json").read_text())
data=(p/"original.pdf").read_bytes()
assert hashlib.sha256(data).hexdigest()==freeze["pdfSha256"]
reader=pypdf.PdfReader(p/"original.pdf", strict=True)
rows=[]
for expected in oracle["expected"]:
    a=reader.pages[0]["/Annots"][expected["linkIndex"]].get_object()["/A"]
    if oracle["id"]=="ISO-GOTOR-ZERO-BASED-PAGE-01":
        d=a["/D"]; remote=str(a["/S"])=="/GoToR"
        if remote:
            assert isinstance(d[0],pypdf.generic.NumberObject)
            index=int(d[0])
        else:
            index=next(i for i,page in enumerate(reader.pages) if page.indirect_reference==d[0])
        actual={"action":str(a["/S"]).removeprefix("/"),"remote":remote,"pageIndex":index,"fit":str(d[1]).removeprefix("/")}
        want={k:expected[k] for k in actual}
        assert actual==want,(actual,want)
        if expected["fit"]=="XYZ":
            assert [float(x) for x in d[2:]]==[expected[x] for x in ["left","top","zoom"]]
    else:
        fs=a["/F"]
        if isinstance(fs,pypdf.generic.DictionaryObject):
            actual=str(fs["/UF"] if "/UF" in fs else fs["/F"])
        else: actual=str(fs)
        assert actual==expected["fileName"],(actual,expected)
    rows.append({"linkIndex":expected["linkIndex"],"actual":actual})
receipt={"scope":"Independent pypdf semantic interpretation only; no action performed.","version":importlib.metadata.version("pypdf"),"id":oracle["id"],"pdfSha256":hashlib.sha256(data).hexdigest(),"passed":len(rows),"rows":rows}
(p/"pypdf-receipt.json").write_text(json.dumps(receipt,ensure_ascii=False,indent=2)+"\n")
print(json.dumps(receipt,ensure_ascii=False,indent=2))
