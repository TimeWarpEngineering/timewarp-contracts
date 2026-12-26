# RR-core-05 by gpt-6.3-astra (reviewer-codex)

RR-core-05 Revise

Opportunity, constructed. `operation-attribute.cs:37–55` preserves whitespace in `Description` while normalizing `Details`, `Group`, and `Title` to null. The Design region establishes no equivalent rule for `Description`.

Architecture normalizes blank descriptions (`contracts-collector.cs:159–160`). Nuru reads the raw metadata (`operation-endpoint-extractor.constructors.cs:305–310`, `operation-endpoint-extractor.cs:94–106`). Changing the setter alone cannot reconcile these readers.

Architecture already diagnoses blank descriptions on routed requests through TWA0035 (`operation-attribute-analyzer.cs:92–96`), with a whitespace fixture in `operation-attribute-analyzer-tests.cs:160–161`. That fixture establishes analyzer coverage, without demonstrating a production caller.

Corrected claim. Blank summary handling differs across readers. Define the intended rule in Contracts, normalize Nuru’s extracted operation summary if blanks mean absence, and align the runtime setter. Add regression tests for both paths and retain the existing Architecture diagnostic.

ORACLE_RESULT: Done

Status: complete
