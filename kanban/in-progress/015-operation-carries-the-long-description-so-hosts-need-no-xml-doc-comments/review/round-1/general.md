# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** branch `task/015-operation-carries-the-long-description-so-hosts` vs `master`: `operation-attribute.cs`, `operation-descriptor.cs`, both readmes, `source/Directory.Build.props`, `Directory.Packages.props`, the two new test files, and the two catalog test helpers that now copy `Details`.

## Summary

The change adds `OperationAttribute.Details`, a nullable string. Its setter applies the same `IsNullOrWhiteSpace` → null rule that `Group` and `Title` use. `OperationDescriptor` gets a matching `Details { get; init; }`. The Design regions and both readmes say `Description` is the summary hosts list and `Details` is the long text (OpenAPI `description`, the MCP tool description body, CLI long help). They also say a multi-line value is a raw string literal whose line breaks hosts keep. `Description` is not renamed.

This library has no source path that copies `Description` onto `OperationDescriptor`, because hosts fill the catalog. The only copy sites are the test helpers, and all three now copy `Details`. Tests cover a set value, a raw string with a line break, omitted, blank (empty, spaces, tabs, a lone newline), and catalog JSON that keeps `details` beside `description` and omits it when null.

The version goes up to `2.0.0-beta.36`. The `Directory.Packages.props` bumps came from `ganda repo audit --fix`, which is policy. The recorded gates cover the change: build, the `Details_Given_`, `Group_Given_`, and `ToolHints_Given_` class runs, check-version, and the audit re-run. Risk is low.

The implementer's restatement matches the task, so there is no misread.

## Issues

### Issue 1 — Severity: nit
- File: source/timewarp-contracts/operation-attribute.cs:50
- Description: The task's own decision says a C# comment belongs only in a Purpose, Design, or Open Questions region, and that `///` is not an exception. The new `Details` member on `OperationAttribute` and on `OperationDescriptor` (operation-descriptor.cs:33) still has a `///` summary block that repeats the Design-region text. That gives the same statement two sources.
- Suggestion: When the repo-wide `///` removal lands, drop these blocks with the rest. This task's What list does not ask for that, and every other public member in both files uses `///`. Removing only these two would leave each file inconsistent, and it could hit CS1591 if the shared build tasks turn on documentation generation.
- Status: open
