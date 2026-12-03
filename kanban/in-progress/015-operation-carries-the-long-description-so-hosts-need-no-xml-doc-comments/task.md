# [Operation] carries the long description, so hosts need no XML doc comments

## Description

### Summary

Add one named property to `OperationAttribute` for the longer description of an operation, and
carry it on `OperationDescriptor` beside `Description`.

### Why

> Decision, Steven 2026-12-02: in C#, a comment is allowed only inside a file's Purpose,
> Design or Open Questions region. The rule is absolute. `///` XML doc comments are not an
> exception, in packed libraries or anywhere else. Text that a tool consumes (OpenAPI, CLI
> help, MCP tool lists) lives in an attribute, so there is one source of truth. Steven:
> "We don't want two sources of truth, we only want one." "yes make it absolute".
> The reader we optimize for is an agent that has the source. Purpose and Design say what a
> file is for and why it is the way it is. A comment beside a line is checked by nothing and
> can only match the code or be wrong.


Today `OperationAttribute.Description` is the one-line summary. The longer text that OpenAPI
calls the description has no place on the attribute, so timewarp-architecture's endpoint
generator reads it from `///` on the request class. That makes two sources for one operation's
text, and the generator needs a workaround to read XML docs from a referenced assembly. An
attribute value is on the type for a generator and for reflection, so HTTP, CLI and MCP hosts
all read the same string.

### What

- Add a nullable string property for the long description. Suggested name: `Details`. Null or
  whitespace means none, the same blank rule `Group` and `Title` use.
- Keep `Description` as the summary. Do not rename it.
- Copy the new value onto `OperationDescriptor` wherever `Description` and `Title` are copied.
- State in the Design region how the two map: `Description` is the summary hosts list, the new
  property is the long text (OpenAPI `description`, MCP tool description body, CLI long help).
- A multi-line value is a C# raw string literal. State how hosts treat line breaks.

## Checklist

- [ ] `OperationAttribute` has the new property with the blank rule
- [ ] `OperationDescriptor` carries it
- [ ] The Design region states the summary / long-description mapping
- [ ] Tests cover set, blank, and unset

## Session

- Created: b4084b5f-e70f-48de-a646-6fb19da165f7 (2026-12-02)

## Notes

- timewarp-architecture task 562-002 reads the new property once a version with it is released.
- TimeWarp.Nuru's generator also reads `[Operation]`. Using the new property there is that
  repo's choice and is not part of this task.
