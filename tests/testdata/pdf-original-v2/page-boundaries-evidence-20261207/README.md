# Original page-boundary metadata regression

ISO32000-1:2008 §14.11.2.1 and §7.7.3.3/Table30. This test characterizes the two original MIT subjects used by the companion OneImage display batch:
- Explicit CropBox [20 12 212 108] with smaller separate Trim/Bleed/Art boxes.
- Absent CropBox with MediaBox [20 12 212 108], again with smaller print-oriented boxes.

Both must expose effective display192×96 while preserving each print box independently. The unchanged self-contained test embeds/hash-checks the same PDFs also stored under numbered14DocumentInterchange/14.11Prepress/14.11.02PageBoundaries. It introduces no helper/project or production dependency.

OnePDF1.22.0+d813ec6ba9dd138f7d2a6f3b8f5a51dc9c5f4bc8 DLL SHA2566b19d8ae41b6af94ee063590ee51aa8daa54838c3a66ac85a29a2d28f274b945:2unique semantic rows,2executions,2passed,0failed/skipped. Loaded runtime values for all five boxes, explicit-key presence and display size are in onepdf-execution-summary.json. These literal API checks are supplemental to existing box tests; they do not claim new general parser coverage, a rendering result or reading-order behavior.

The companion OneImage batch qualified18reference captures and passed4visual rows. It compares displayed page pixels with PDFium153.0.7999.0, PDF.js6.5.438 build0a4153349 and nativeMuPDF1.26.11 at72/144DPI. Reference dimensions support the192×96 viewport; this is not a claim that every reference API exposes all print-box metadata. Expected PNGs are used and published in OneImage; none are required or graded by this semantic test.

Focused test/harness compilation used SDK10.0.403/.NET10.0.14, five analyzers, warnings as errors and zero diagnostics. The pinned OnePDF core binary was reused from its verified execution-only build; unrelated core CA1305 findings and full project/CI remain unqualified. No core rebuild or production change is included.

The original PDFs, generation and numeric oracle contain no external fonts/images or upstream inputs. The standard distinguishes the display CropBox and its MediaBox default from print-oriented boxes: https://hellowac.github.io/pdf-std-zh-cn/iso32000/c14/s11/ . Existing semantics are respected; no upstream parity, historical47/48 recovery, decoder change or new canonical credit is claimed.

source-only-replay.json records exact asset regeneration and embedded-data verification with no execution repeats. generate.py reproduces the original batch when copied into an empty temporary directory. publication-manifest.json hashes all additions except itself; python verify-assets.py verifies them without dependencies. The original capture packet identity is in source-packet.json; no private storage identifier is published.
