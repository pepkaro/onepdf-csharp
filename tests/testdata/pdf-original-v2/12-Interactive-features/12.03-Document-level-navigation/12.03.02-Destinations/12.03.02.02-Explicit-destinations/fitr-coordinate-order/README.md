# FitR destination coordinate order

Original MIT semantic regression for ISO32000-1:2008 §12.3.2.2 Table151. `/FitR` operands map to Left, Bottom, Right, Top in default user space. A two-page authored document supplies six cases: named destination, direct Link destination and GoTo action, each on an unrotated page and a rotated page with nonzero CropBox origins. The second tuple includes a legal negative coordinate. The name tree uses both an array and a D-dictionary value. Page content is original flat vector geometry, with no fonts, codecs, borrowed or private PDF assets.

The exact literal tuples are `(35,47,145,119)` for page0 and `(-12,13,83,107)` for page1. Each field is distinct. The regression rejects swapped Bottom/Top, swapped Right/Top and accidental CropBox-origin subtraction on6/6 rows; a display-space rotation mistake fails3/6. These are independent analytic controls, not additional product executions.

## Verified result

- **OnePDF1.22:**6 distinct rows,6 actual executions,6 passed,zero failed/skipped. Exact source pin d813ec6ba9dd138f7d2a6f3b8f5a51dc9c5f4bc8; actually loaded core DLL SHA2566b19d8ae41b6af94ee063590ee51aa8daa54838c3a66ac85a29a2d28f274b945.
- **Independent semantic references:**pypdf6.21.4 passed6 checks (named Destination properties and public annotation arrays); PDF.js6.5.438 build0a4153349 passed6 checks through getDestination/getAnnotations/getPageIndex. These twelve checks validate the same six cases and are not twelve additional coverage rows. Their public API routes, outputs, package/source hashes and scripts are included. Canvas1.1.1 /Node24.22.3 were used to load the pinned PDF.js route. No raster rendered.
- **Focused analyzer compile:**SDK10.0.403/.NET10.0.14,5 analyzers,warnings as errors,zero diagnostics. Only CS1701/CS1702 assembly-reference compatibility warnings suppressed. Exact OnePDF core binary reused. Full-project/core analyzers and normal CI remain unqualified; previous unrelated core CA1305 findings are not cleared or retried here.

No OneImage, expected PNG, interactive viewer fitting/zoom, narration, raster parity or whole-suite equivalence claim. No production change. Existing mask/build holds and all other drafts remain unchanged.

## Provenance and recovery

[`DestinationFitRCoordinateTests.cs`](../../../../../../../OnePdf.Tests/Navigation/DestinationFitRCoordinateTests.cs) embeds and SHA-checks the original PDF. No new test helper, external library or project/package dependency is needed in the normal C# test project. Run with `--filter FullyQualifiedName~DestinationFitRCoordinateTests` when the project build lane is available.

The fixture, oracle, author recipe and test SHA values were frozen in the saved preflight before execution and remain unchanged. `freeze.json` deliberately retains that historical unexecuted-stage text; completed outcomes are in `evidence/execution-receipt.json`. The exact original was independently recreated with author.py and checked byte-for-byte against the C# embedded payload. All11 xref offsets,startxref and stream lengths were checked. `evidence/source-audit.json` records exact inspected sources and limits on the novelty statement. Draft12 covers nullable XYZ/FitH/FitV operands, not FitR tuples.

The optional Python/Node scripts are review tooling, not C# dependencies. Their actual acquisition paths are recorded; run them from a scratch directory with original.pdf/oracle.json/freeze.json adjacent and exact dependencies under js/node_modules as shown in source-replay.zip. No runtime binaries are published. The portable compile-focused.py in that ZIP consumes hash-pinned runtime/analyzer inputs and an installed SDK, without downloading anything. The exact compiler response/command and analyzer hashes used here are recorded separately. Normal project compilation remains the integration check.

PDF SHA256:3905c2ea32fa870ec9aa4a454b1d9e28ef87fa09422563580ab8c8d873b8f71c.
Test SHA256:7bc99ae5eaf1fda603242344248dcc570aac1c7c376c8bc2bae0cf102314f3d9.
Oracle SHA256:bd9e3e8405ff1eabb67aedc5394af306a7978c2d0ddb48624cc42711adc91c57.

`SHA256SUMS.json` covers all other case files and records the executable test's hash. Original MIT authorship; no exact upstream/canonical credit or new renderer count.
