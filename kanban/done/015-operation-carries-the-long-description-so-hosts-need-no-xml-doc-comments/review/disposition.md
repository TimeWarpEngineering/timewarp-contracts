# Disposition — task 015

**Date:** 2026-12-03
**Outcome:** accepted-exceptions
**Rounds:** 1
**Final open count:** 0

## Summary

`OperationAttribute.Details` and `OperationDescriptor.Details` do what the task asked. A blank value becomes null by the same rule `Group` and `Title` use. The Design regions and both readmes state the summary / long-text mapping and how hosts treat line breaks. Tests cover set, raw-string, blank, and omitted values, plus catalog JSON. The recorded gates cover the change. There are no bugs and no suggestions. One nit is wontfix.

## Exception log (if accepted-exceptions)

| ID | Severity | Rationale | Decided by |
|----|----------|-----------|------------|
| M1 | nit | The new `Details` members keep `///` summaries to match every other member in both files. The task's What list does not ask for XML docs to be removed, so that belongs to the repo-wide removal. | review oracle (orchestrator) |

## Escalations

- None.
