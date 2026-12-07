# Issue9: explicit replacement-aware logical text

The exact four-file apply-checked patch adds opt-in PdfDocument.ExtractLogicalText() and PdfPage.ExtractLogicalText() APIs, a self-contained regression and [compatibility documentation](../../../../../docs/logical-text.md). Existing ExtractText(), positioned glyph results and PdfStructureNode.GetText() are unchanged. This library change does not connect Skylark's separate PdfPig path or establish playback behavior.

[Issue9](https://github.com/pepkaro/onepdf-csharp/issues/9), [new regression](../../StructureActualTextLogicalExtractionTests.cs), [unchanged draft8 contract test](../../../TagEditing/StructureElementActualTextPairTests.cs), [original fixture pair](../../../TagEditing/Fixtures/InlineFigureActualText/).
The old contract test and the two PDF copies match draft8 byte-for-byte; including the test makes this branch's focused twelve-row suite self-contained without changing draft8.

## Original before/after text

| Exact original | Existing ExtractText before fix | New ExtractLogicalText |
| --- | --- | --- |
| Positive: structure Figure ActualText UP/W | ater runs downhill. | UP, blank line, Water runs downhill. |
| Control: no structural replacement | ater runs downhill. | ater runs downhill. |

The positive and control have the same visible page stream. Structure-element ActualText is distinct from BDC property replacement and descriptive Alt. The new route applies an outer replacement once, suppresses descendants including an empty replacement, joins the inline W and ater without an invented space, preserves paragraph/heading order and never substitutes unrelated Alt. It returns strings without fabricated glyph geometry.

Compatibility scope is explicit: tagged extraction reads structure-referenced content, unreferenced artifacts are not merged, and pages without referenced structure content fall back to existing reading order. Form MCIDs remain page-scoped; a cross-page replacement is emitted on its associated PageIndex. The document route is sequential because the typed structure model is not thread-safe. Cancellation is honored.

## Verified focused evidence

[Before-fix red receipt](evidence/baseline-red-receipt.json), [red events](evidence/baseline-tests.stdout), [final green receipt](evidence/candidate-final-green-receipt.json), [green events](evidence/candidate-final-tests.stdout), [exact discovery](evidence/candidate-final-discovery.json).

- Before: four rows against the original pinned DLL; both positive rows fail the frozen literal oracle and both original control rows pass. ISSUE9_BASELINE explicitly selects existing ExtractText calls, because the new APIs did not yet exist. [Frozen red source](evidence/baseline-regression-source.cs.txt).
- Final candidate: twelve unique rows / twelve actual executions passed, zero failures/skips. Four exact-pair logical rows, four ordinary in-memory boundary facts (outer/empty/fallback/cancellation), and four unchanged draft8 current-contract rows.
- An earlier eight-row candidate gate is retained [separately](evidence/initial-eight-row-receipt.json). Across the local work there were three invocations and 24 actual executions, including the 2 expected red failures. Repeated executions are not extra coverage.
- Final test compilation passed with 5 analyzer/generator assemblies, recommended analysis, warnings as errors and no diagnostics. [Compiler output](evidence/candidate-test-final-compile.stdout), [arguments](evidence/candidate-test.rsp.txt), [analyzer hashes](evidence/analyzer-pins.json).
- SDK 10.0.403, .NET10.0.14, xUnit4.0.2. Candidate DLL SHA-256 c8a42e9bea102085de0a00f1ab81f8d79eedbb48280c4da9c8d987e76f11b280; local informational version 1.22.0+d813ec6ba9dd138f7d2a6f3b8f5a51dc9c5f4bc8.issue9-local. This measured local build is not represented as the later review commit's binary.

## Full analyzer/CI status

Whole candidate strict direct compilation still reports exactly the 3 existing CA1305 findings in unchanged PdfUAChecker/PdfAChecker files; zero new-file diagnostics. [Strict core receipt](evidence/candidate-core-strict-receipt.json), [diagnostics](evidence/candidate-core-strict.stdout).
The separate executable core build omitted analyzer switches after recording that failure. The test analyzer pass is not a full product analyzer or normal-project CI pass. **Normal project/full CI and platform gates remain unresolved. Keep this PR draft.** No unchanged MSBuild blocker was retried.

## Exact preservation

[Publication manifest](manifest.json), [verified local manifest](evidence/verified-local-review-manifest.json), [exact apply-checked patch](evidence/issue9-logical-text.patch).
Patch:24,305bytes, SHA-256 c1a1c9feeaaf1fef4696777b962476553658c7207226a73b208ea38e0734db7f.
Full verified recovery packet:11,387,651bytes, SHA-256 2379b164ca5567bb8ab0d5fd8d921f6fab4bb32e5a498844a08bafe767fef933, saved to Library and read back byte-identically.
Positive PDF:2,076bytes, SHA-256 eacfbca13480d4dcc600eaa5519a6fadb3229015018cab61b6271d3c9617ab48.
Control PDF:2,043bytes, SHA-256 88d269e0aeda642c1c1ca4c84ddb2f2cc5d026c74206242fd150cb60f9bc0898.
All 304 existing pinned production/source files were checked unchanged in the isolated build; the production implementation is additive. No fixture bytes, legacy assertions, Skylark code, merge or release changed during validation.
