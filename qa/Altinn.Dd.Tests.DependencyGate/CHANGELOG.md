# Changelog

All notable changes to `Altinn.Dd.Tests.DependencyGate` are recorded here.

Releases are cut by pushing a `dependencygate-v<version>` tag; the release workflow takes the
package version from the tag. Add changes under `Unreleased` and replace that with the version and
date when the tag is pushed.

## [1.1.0] - 2026-12-04

- Targets `net11.0` and `net10.0`.
- Xunit.SkippableFact 1.5.85.
- Built with the recommended .NET analyser rules as errors.

## [1.0.4] - 2026-11-20

- Fixes from the CodeRabbit review of the move into oed-messaging (#35).

## [1.0.3]

- Disable MSBuild node reuse for subprocesses - a reused node held the output pipe open, so every
  run waited out the 10-minute timeout and skipped.
- Accept the SDK 11 wording for an .esproj ("is not a PackageReference project").

## [1.0.2]

- 1.0.1 was pushed but never became available on nuget.org - accepted and then lost, after which
  retries were swallowed by the skip-duplicate flag. Same code, new version, so there is something
  to publish.

## [1.0.1]

- Judge the audit on whether a JSON report came back, not on the exit code. `dotnet list` exits
  non-zero when any project is unevaluable while still reporting fully on the rest, which silently
  skipped the audit in the two repos wrapping an npm client in an .esproj.
