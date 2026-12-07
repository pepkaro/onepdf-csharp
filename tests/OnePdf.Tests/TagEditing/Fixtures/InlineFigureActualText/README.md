# Inline Figure ActualText: current API contract

This original MIT positive/control pair paints the same vector heading UP, vector initial W followed by selectable “ater runs downhill.”, and a separate Figure with descriptive Alt. The positive alone adds structure-element ActualText UP and W on the inline Figures under H1 and P. Neither fixture adds ActualText to BDC marked-content property dictionaries. The two browsable PDFs are byte-identical to the originals embedded in the [executable test](../../StructureElementActualTextPairTests.cs).

## Four current-contract rows

Two theories each run with positive true and false. These characterize OnePDF at source pin d813ec6ba9dd138f7d2a6f3b8f5a51dc9c5f4bc8, not every extraction API.

| Named assertion | Positive | Control |
| --- | --- | --- |
| StructureReplacementMetadataIsSeparateFromBdcProperties | Structure Figure ActualText UP/W; four MCIDs and no BDC ActualText | Structure ActualText absent; same MCIDs and no BDC ActualText |
| GetTextCharacterizesMarkedContentRatherThanLogicalReplacement | H1 GetText is empty; P GetText is “ater runs downhill.” | Same glyph-derived GetText result |

The metadata assertion also checks inline Layout placement, exact structure child order, page index and isolation of descriptive Alt. The named GetText assertion checks its current glyph-derived behavior: vector paths are not selectable glyphs, and descriptive Alt is not injected into the paragraph.

**This is not a logical narration implementation.** The future logical replacement/narration oracle is unchanged, not included as an executable test, and was not enabled or run. No reading-order equivalence, pixel-rendering qualification or general PDF/UA conformance is claimed.

## Focused validation

[Four-row results](evidence/execution-receipt.json), [expanded discovery](evidence/discovery.json), [machine events](evidence/current-contract.stdout), [compile/analyzer receipt](evidence/analyzer-compile-receipt.json).

One invocation: four unique rows / four total executions, four passed, zero failures/skips/not-run. SDK 10.0.403, runtime .NET 10.0.14, xUnit runner 4.0.2. Loaded OnePDF version 1.22.0+d813ec6ba9dd138f7d2a6f3b8f5a51dc9c5f4bc8; DLL SHA-256 6b19d8ae41b6af94ee063590ee51aa8daa54838c3a66ac85a29a2d28f274b945.

The corrected test and focused harness compiled with five analyzer/generator DLLs: recommended .NET analysis, xUnit analysis and source generators; warnings as errors; no diagnostics. CA1861 was corrected with reusable expected arrays, xUnit1051 with test cancellation tokens, and xUnit2031 with Assert.Single predicate overloads. Those findings are not suppressed. Only normal CS1701/1702 framework-reference compatibility suppressions remain. [One-file correction](evidence/analyzer-fixes.patch).

**This is a focused TEST analyzer pass.** The core DLL was reused unchanged from its earlier direct execution build. Three prior core CA1305 findings remain separate and unmodified; [prior core diagnostics](evidence/prior-core-analysis.stdout) were not rerun. Normal project/full CI and platform qualification remain pending. Keep this review draft. No production change.

## Identity and recovery

[Manifest](manifest.json), [source/fixture change receipt](evidence/source-change-receipt.json), [MIT notice](LICENSE-MIT.txt).

Corrected test SHA-256: fffe9c606c2a3a4ff8ec14365e4ff49b44e271405011b9962ca070319e91ef8c.

- [Positive PDF](inline-figure-positive.pdf): 2,076 bytes, SHA-256 eacfbca13480d4dcc600eaa5519a6fadb3229015018cab61b6271d3c9617ab48.
- [Control PDF](inline-figure-control.pdf): 2,043 bytes, SHA-256 88d269e0aeda642c1c1ca4c84ddb2f2cc5d026c74206242fd150cb60f9bc0898.

Both embedded Base64 literal blocks and decoded PDFs were verified unchanged after the analyzer corrections. The test is self-contained; browsable copies add no file-path dependency or package.

Full replay archive: 5,875,286 bytes, SHA-256 99c9d3abbe6ed67441151124319c138b517b24db55944ac34538098a1a7b5f25; Library readback was byte-identical. This packet is independent of OneImage PR95/96 and has no rendering/parity credit.
