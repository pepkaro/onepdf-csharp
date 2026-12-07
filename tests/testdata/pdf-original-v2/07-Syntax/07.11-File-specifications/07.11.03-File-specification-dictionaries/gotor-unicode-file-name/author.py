# SPDX-License-Identifier: MIT
# Original fixture recipe; execute only on an approved runner.
from pathlib import Path
import hashlib
objects = [
  "<< /Type /Catalog /Pages 2 0 R >>",
  "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
  "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 160 100] /Resources << >> /Contents 4 0 R /Annots [5 0 R 6 0 R 7 0 R] >>",
  "<< /Length 25 >>\nstream\nq 0 g 12 12 12 12 re f Q\nendstream",
  "<< /Type /Annot /Subtype /Link /P 3 0 R /Rect [12 48 42 68] /Border [0 0 0] /A << /S /GoToR /F (SIMPLE.pdf) /D [0 /Fit] >> >>",
  "<< /Type /Annot /Subtype /Link /P 3 0 R /Rect [54 48 84 68] /Border [0 0 0] /A << /S /GoToR /F << /Type /Filespec /F (LEGACY.pdf) >> /D [0 /Fit] >> >>",
  "<< /Type /Annot /Subtype /Link /P 3 0 R /Rect [96 48 126 68] /Border [0 0 0] /A << /S /GoToR /F 8 0 R /D [0 /Fit] >> >>",
  "<< /Type /Filespec /F (FALLBACK.pdf) /UF <FEFF005200E900730075006D00E9002E007000640066> >>"
]
pdf = bytearray(b"%PDF-1.7\n% Original MIT ISO-GOTOR-FILESPEC-UNICODE-01\n")
offsets = []
for n, obj in enumerate(objects, 1):
    offsets.append(len(pdf))
    pdf += f"{n} 0 obj\n".encode("ascii") + obj.encode("ascii") + b"\nendobj\n"
startxref = len(pdf)
pdf += f"xref\n0 {len(objects)+1}\n0000000000 65535 f \n".encode("ascii")
for offset in offsets:
    pdf += f"{offset:010d} 00000 n \n".encode("ascii")
pdf += f"trailer\n<< /Size {len(objects)+1} /Root 1 0 R >>\nstartxref\n{startxref}\n%%EOF\n".encode("ascii")
assert len(pdf) == 1157
assert hashlib.sha256(pdf).hexdigest() == "f2be9d269c5b368ea52ba15ec8ddbc3ee9a1af22543202acb724e882d96c8e85"
Path("original.pdf").write_bytes(pdf)
