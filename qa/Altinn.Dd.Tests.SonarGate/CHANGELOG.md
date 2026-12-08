# Changelog

All notable changes to `Altinn.Dd.Tests.SonarGate` are recorded here.

Releases are cut by pushing a `sonargate-v<version>` tag; the release workflow takes the package
version from the tag. Add changes under `Unreleased` and replace that with the version and date
when the tag is pushed.

## [2.4.1] - 2026-12-08

- SonarGate waits for its own analysis by the compute task id in the scanner's `report-task.txt`.
  Since 2.3.0 a restored database made it return on the previous run's finished task, so every
  run recorded the previous gate result and metrics, and stopped SonarQube before its own report
  was processed.

## [2.4.0] - 2026-12-04

- Targets `net11.0` and `net10.0`.
- Azure.Identity 1.21.0, Azure.Storage.Blobs 12.30.2, Testcontainers 4.17.0,
  Xunit.SkippableFact 1.5.85.
- Blob listing uses `GetBlobsOptions`; the listed prefixes and traits are unchanged.
- Built with the recommended .NET analyser rules as errors.

## [2.3.1] - 2026-11-20

- SonarGate's SonarQube client no longer keeps cookies.

## [2.3.0] - 2026-11-20

- The SonarQube database is kept between SonarGate runs.
- The quality gate fails on new bugs and vulnerabilities only.
- All SonarQube database backups are stored under one top-level folder.

## [2.2.0]

- `SonarTestExclusions` option.

## [2.1.3]

- Each SonarGate summary is kept to its own project's runs.

## [2.1.2]

- Fixes from the CodeRabbit review of the move into oed-messaging (#35).

## [2.1.1]

- First release from oed-messaging, after the move from dd-qa (#34).

## [2.1.0]

- `history/` reads are scoped to this gate's own snapshots, so a sibling gate writing into the same
  folder cannot break summary regeneration. Consumers must take this before adding
  `Altinn.Dd.Tests.DependencyGate`.
