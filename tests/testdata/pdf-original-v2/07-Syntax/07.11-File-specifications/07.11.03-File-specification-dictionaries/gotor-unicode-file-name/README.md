# Original remote-destination semantic fixture

Original MIT input and literal oracle, frozen before qualification. The separate freeze.json deliberately retains the historical unexecuted-stage record. Completed outcomes are in the two reference receipts and the shared focused execution evidence under tests/testdata/pdf-original-v2/evidence/remote-destination-semantics-20261207.

ISO32000-1:2008 §7.11.3/Table44 permits file-specification dictionaries and §7.9.2.2 defines Unicode text encoding. The original uses a normal UTF-16BE UF with F fallback, alongside simple-string and F-only controls. The observed OnePDF PdfAction.FileName UF-first selection is a library contract, corroborated by PDF.js; it is not asserted as universal mandatory ISO precedence. pypdf independently decodes the raw text; its check explicitly selects UF and does not establish a native pypdf preference policy.

Each fixture contributes three distinct focused C# rows, all passed at exact OnePDF1.22 d813ec6ba9dd138f7d2a6f3b8f5a51dc9c5f4bc8. PDF.js6.5.438 build0a4153349 and pypdf6.21.4 each passed three corresponding semantic checks. Those repeat the same rows, not additional coverage. The test source embeds/hash-checks original.pdf; no external C# dependency is added. Full-project/core analyzer and CI status remain separate and unqualified. No rendering, actual navigation, expected PNG, OneImage, reading-order or upstream-parity claim.

The optional Node script expects exact dependencies in a sibling js/node_modules; qualification used a symlink to an isolated batch-level installation. Parse unsafeUrl only as data; never follow it. Both reference scripts expect original.pdf/oracle.json/freeze.json adjacent. Source and file hashes are listed in the shared publication-manifest.json.
