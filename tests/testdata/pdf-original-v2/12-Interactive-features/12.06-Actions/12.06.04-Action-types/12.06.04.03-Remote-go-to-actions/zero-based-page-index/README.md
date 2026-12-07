# Original remote-destination semantic fixture

Original MIT input and literal oracle, frozen before qualification. The separate freeze.json deliberately retains the historical unexecuted-stage record. Completed outcomes are in the two reference receipts and the shared focused execution evidence under tests/testdata/pdf-original-v2/evidence/remote-destination-semantics-20261207.

ISO32000-1:2008 §12.6.4.3/Table200 and §12.3.2.2: a remote explicit destination uses a zero-based integer target page. Local GoTo page0 is contrasted with remote GoToR page0 and remote page2. The source has only one page, so resolving or clamping the remote index to the source page tree fails the oracle. No target file is opened or action performed.

Each fixture contributes three distinct focused C# rows, all passed at exact OnePDF1.22 d813ec6ba9dd138f7d2a6f3b8f5a51dc9c5f4bc8. PDF.js6.5.438 build0a4153349 and pypdf6.21.4 each passed three corresponding semantic checks. Those repeat the same rows, not additional coverage. The test source embeds/hash-checks original.pdf; no external C# dependency is added. Full-project/core analyzer and CI status remain separate and unqualified. No rendering, actual navigation, expected PNG, OneImage, reading-order or upstream-parity claim.

The optional Node script expects exact dependencies in a sibling js/node_modules; qualification used a symlink to an isolated batch-level installation. Parse unsafeUrl only as data; never follow it. Both reference scripts expect original.pdf/oracle.json/freeze.json adjacent. Source and file hashes are listed in the shared publication-manifest.json.
