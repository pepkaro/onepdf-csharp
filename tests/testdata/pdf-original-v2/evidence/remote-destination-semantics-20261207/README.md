# Remote destinations and file specification semantic evidence

Two original MIT fixtures, six distinct C# rows, six actual OnePDF executions in one invocation:6 passed,zero failed/skipped. Exact OnePDF1.22 source d813ec6ba9dd138f7d2a6f3b8f5a51dc9c5f4bc8; loaded DLL SHA2566b19d8ae41b6af94ee063590ee51aa8daa54838c3a66ac85a29a2d28f274b945. The two source files remain byte-identical to the saved frozen drafts.

Independent semantic evidence: PDF.js6.5.438 build0a4153349 and pypdf6.21.4 each passed six corresponding checks. These are twelve checks of the same six rows, not twelve extra coverage rows. PDF.js public getAnnotations exposes remote destinations as metadata; unsafeUrl was parsed as data and never followed. pypdf checks public arrays and decoded file-spec text. Its UF-first key choice is explicit in the script, rather than evidence of a native pypdf preference API.

The remote integer page-number rule is an ISO requirement. The legal UTF-16BE UF construction follows the file/text-string rules, while OnePDF's UF-first FileName selection is library behavior; no universal mandatory precedence rule is asserted. These boundaries are repeated in the per-fixture README files.

Focused test/harness compilation passed SDK10.0.403/.NET10.0.14 with five analyzers,warnings as errors and zero diagnostics. Only CS1701/CS1702 reference compatibility warnings suppressed. Verified core binary reused: no normal project/core analyzer/full CI clearance. Prior unrelated core analyzer findings remain separate; no full-project retry.

No rendering, expected images, viewer navigation, remote-file access, OneImage credit or upstream/canonical parity. All pages, streams, annotations and Unicode name data are authored MIT originals; no upstream/private/copied PDF or font assets. No production files changed. Other drafts and the mask/build hold remain unchanged.

source-replay.zip retains exact authored files, test harness, compiler response and semantic check scripts without third-party runtime binaries. Paths in the measured compiler response identify the original acquisition workspace; restore the pinned dependencies and update those paths for a new scratch run, or use the normal test project when its build lane is available. The full private recovery packet preserves runtime DLL/analyzer inputs separately. publication-manifest.json lists every other published file and its SHA256/Git blob identity.
