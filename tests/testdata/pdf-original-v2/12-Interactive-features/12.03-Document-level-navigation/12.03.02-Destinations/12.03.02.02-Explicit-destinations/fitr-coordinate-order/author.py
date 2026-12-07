# SPDX-License-Identifier: MIT
# Original MIT fixture authoring recipe. Not executed in the current unavailable runner.
from pathlib import Path
import hashlib
objects = [
  "<< /Type /Catalog /Pages 2 0 R /Names << /Dests 7 0 R >> >>",
  "<< /Type /Pages /Kids [3 0 R 4 0 R] /Count 2 >>",
  "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 240 160] /CropBox [20 30 220 150] /Rotate 0 /Resources << >> /Contents 5 0 R /Annots [8 0 R 9 0 R] >>",
  "<< /Type /Page /Parent 2 0 R /MediaBox [-40 -20 220 180] /CropBox [-20 0 200 160] /Rotate 90 /Resources << >> /Contents 6 0 R /Annots [10 0 R 11 0 R] >>",
  "<< /Length 26 >>\nstream\nq 0 g 35 47 110 72 re f Q\nendstream",
  "<< /Length 26 >>\nstream\nq 0 g -12 13 95 94 re f Q\nendstream",
  "<< /Names [(a-fit) [3 0 R /FitR 35 47 145 119] (b-fit) << /D [4 0 R /FitR -12 13 83 107] >>] >>",
  "<< /Type /Annot /Subtype /Link /P 3 0 R /Rect [24 34 44 44] /Border [0 0 0] /Dest [3 0 R /FitR 35 47 145 119] >>",
  "<< /Type /Annot /Subtype /Link /P 3 0 R /Rect [48 34 68 44] /Border [0 0 0] /A << /S /GoTo /D [3 0 R /FitR 35 47 145 119] >> >>",
  "<< /Type /Annot /Subtype /Link /P 4 0 R /Rect [-16 4 4 14] /Border [0 0 0] /Dest [4 0 R /FitR -12 13 83 107] >>",
  "<< /Type /Annot /Subtype /Link /P 4 0 R /Rect [8 4 28 14] /Border [0 0 0] /A << /S /GoTo /D [4 0 R /FitR -12 13 83 107] >> >>"
]
pdf = bytearray(b"%PDF-1.7\n% Original MIT FitR destination tuples\n")
offsets = []
for number, obj in enumerate(objects, 1):
    offsets.append(len(pdf))
    pdf += f"{number} 0 obj\n".encode("ascii") + obj.encode("ascii") + b"\nendobj\n"
startxref = len(pdf)
pdf += f"xref\n0 {len(objects)+1}\n0000000000 65535 f \n".encode("ascii")
for offset in offsets:
    pdf += f"{offset:010d} 00000 n \n".encode("ascii")
pdf += f"trailer\n<< /Size {len(objects)+1} /Root 1 0 R >>\nstartxref\n{startxref}\n%%EOF\n".encode("ascii")
assert len(pdf) == 1623
assert hashlib.sha256(pdf).hexdigest() == "3905c2ea32fa870ec9aa4a454b1d9e28ef87fa09422563580ab8c8d873b8f71c"
for number, offset in enumerate(offsets, 1):
    assert pdf[offset:].startswith(f"{number} 0 obj\n".encode("ascii"))
assert pdf[startxref:].startswith(b"xref\n")
Path("original.pdf").write_bytes(pdf)
print(len(pdf), hashlib.sha256(pdf).hexdigest())
