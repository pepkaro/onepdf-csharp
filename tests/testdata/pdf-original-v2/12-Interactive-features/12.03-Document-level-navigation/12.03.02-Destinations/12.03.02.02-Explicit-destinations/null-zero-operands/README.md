# Destination operands: null coordinates and numeric zero

Original MIT semantic use case for ISO 32000 §12.3.2.2. A valid one-page PDF defines eight named destinations with ordinary explicit destination arrays. XYZ cases distinguish null coordinates from numeric zero, a zero zoom from positive zoom, and mixed null/numeric positions. FitH/FitV pairs distinguish a retained axis coordinate from coordinate zero. This exercises the documented PdfDocument.GetNamedDestination model; it does not execute a viewer's navigation behavior.

The standalone test is `tests/OnePdf.Tests/Navigation/DestinationNullZeroTests.cs`. It embeds and SHA-256-checks the exact 803-byte original, then asserts page index, fit type and nullable Left/Top/Zoom fields for all eight cases. It uses public APIs and requires no new helper or project registration. The literal expected values were frozen before qualification. Wrong models that coalesce null positions to zero, discard numeric zero positions, or preserve zero zoom as a numeric Zoom fail 5, 5 and 1 rows respectively.

## Measured results

Eight distinct OnePDF rows passed in eight executions on exact OnePDF 1.22 at d813ec6ba9dd138f7d2a6f3b8f5a51dc9c5f4bc8. The test/harness compile passed five analyzers with warnings as errors and zero diagnostics (only existing CS1701/1702 compatibility warnings suppressed). SDK 10.0.403 and .NET 10.0.14 were used. The core binary was reused unchanged: no full-project or core analyzer pass is claimed.

Independent public APIs in pypdf 6.21.4 and PDF.js 6.5.438 build 0a4153349 each passed eight raw semantic checks. These preserve raw zoom zero; OnePDF's documented model represents its unchanged-zoom meaning as null. No representation mismatch is being reported as a defect or a reference disagreement. Neither external library is a C# test dependency.

There are no expected PNGs, raster comparisons, OneImage checks, actual viewer navigation, narration, reading-order or three-renderer parity claims. No upstream fixture bytes or exact upstream equivalence is used. This publication does not count as a new execution or new raster/canonical coverage. The separate OneImage build/merge hold is unaffected.

## Evidence and identity

`provenance.json`, `oracle.json`, `negative-controls.json` and the evidence directory retain the input, runtime, analyzer, discovery and per-row receipts. The original pre-execution freeze record stays unchanged; completed results are recorded separately. `evidence/source-replay.zip` contains the exact authored source, original, frozen data, public check scripts and measured receipts without bundling runtime binaries. The full private recovery packet retains verified runtime inputs separately.

Fixture SHA-256: 0e6cf7d7f9ba735528bb0eecf328d37f7b9aad23fe195caa1a191c1dd603397f. Test SHA-256: 80726e6902df039ea4b0493dc44e5bbe16f9ed2114a6f7de91bca582914a67a5. Oracle SHA-256: b1c049cfd40db6af7a599f6aa7a54c41b030afe0978e80a298e14d444cb0a830. See publication-manifest.json for every published member.
