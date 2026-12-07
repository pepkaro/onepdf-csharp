# SPDX-License-Identifier: MIT
from pathlib import Path
import hashlib,json
p=Path(__file__).resolve();root=p.parents[4]
m=json.loads((p.parent/"publication-manifest.json").read_text())
for x in m["files"]:
 b=(root/x["path"]).read_bytes()
 assert len(b)==x["bytes"] and hashlib.sha256(b).hexdigest()==x["sha256"],x["path"]
print(f"Verified {len(m['files'])} files; manifest excludes itself.")
