# Changelog

All notable changes to `Altinn.Dd.Correspondence` are recorded here.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the package uses
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). Releases are cut by pushing a
`correspondence-v<version>` tag.

When preparing a release, add changes under the version being prepared, marked `Unreleased`, and
replace that with the release date when the tag is pushed. Group entries under **Breaking**,
**Added**, **Changed**, **Fixed** and **Removed**, leaving out empty groups. Breaking entries say
what a caller has to change; longer migration notes belong in the README, linked from here.

## [3.0.0] - Unreleased

See [Breaking changes in 3.0.0](README.md#breaking-changes-in-300) for migration examples.

### Since 3.0.0-rc.7

- Targets `net11.0` and `net10.0`. `net9.0` and `net8.0` are dropped because they are out of support;
  a caller on .NET 8 or 9 has to move to .NET 10 or later.

### Since 3.0.0-rc.3

- `DdCorrespondenceDetails.ReplyOptions` and `Models.ReplyOption`: links Altinn shows as buttons on
  the correspondence's dialog. See [Reply options](README.md#reply-options-buttons-on-the-dialog).

### Since 3.0.0-rc

For callers already on `3.0.0-rc`:

- `IDdCorrespondenceService.Purge` and `Features.Purge.Request`: purge a correspondence as its sender
  before it is published. A class that implements the interface itself has to add it.

### Since 3.0.0-beta.2

For callers already on a 3.0.0 pre-release, these entries are new since `3.0.0-beta.2`:

- `CorrespondenceResult<T>` gains `ErrorCode` and `StatusCode` for API rejections.
- `Result<T>` is renamed `CorrespondenceResult<T>` and moves from `Altinn.Dd.Correspondence` to
  `Altinn.Dd.Correspondence.Models`, so it cannot clash with a `Result<T>` from another library.
- `CorrespondencesRoleType` and `EmailContentType` move back from
  `Altinn.Dd.Correspondence.HttpClients` to `Altinn.Dd.Correspondence.Models`, where 2.2.0 had
  them. The generated client is no longer edited by hand.
- `DdCorrespondenceDetails.AllowForwarding` is removed.
- `HttpClient.Timeout` is infinite.
- `Search` sends `From` and `To` in UTC.

### Breaking

- `SendCorrespondence`, `Search` and `Get` now return a single generic
  `Altinn.Dd.Correspondence.Models.CorrespondenceResult<T>`, replacing `Models.CorrespondenceResult`,
  `Features.Search.Result` and `Features.Get.Result`:
  - `SendCorrespondence` returns `CorrespondenceResult<ReceiptExternal>`
  - `Search` returns `CorrespondenceResult<IEnumerable<Guid>>`
  - `Get` returns `CorrespondenceResult<CorrespondenceOverview>`

  `IsSuccess`, `IsFailure`, `Error`, `Success`, `Failure` and `Match` are unchanged.
  `CorrespondenceResult.Receipt` is now `CorrespondenceResult<T>.Value`. The old Search and Get
  results were records; the new type is a sealed class, so value equality and `with` are gone.
- `Features.Get.EmailContentType` is removed. `EmailContentType` and `ReminderEmailContentType` on
  `InitializeCorrespondenceNotification` now use `Models.EmailContentType`, the type
  `NotificationDetails` already used. Members and values are unchanged.
- The HTTP client now uses the standard resilience pipeline from
  `Microsoft.Extensions.Http.Resilience`, which adds limits 2.2.0 did not have: a 30s timeout per
  attempt, a 100s total timeout, a circuit breaker and a limit of 1000 concurrent requests. A single
  call to Altinn that takes longer than 30s now fails where 2.2.0 waited.
- `CorrespondenceServiceException` is now thrown when the resilience pipeline rejects a request
  (timeout, open circuit or concurrency limit). These cases throw rather than return a failure
  result. Before 3.0.0 nothing threw this exception.
- `DdCorrespondenceDetails.AllowForwarding` is removed. It never had an effect in Altinn 3: the
  Correspondence API has no forwarding flag, so the value was never sent. Delete the assignment.
- `IDdCorrespondenceService` has two new members, `GetDialogId` and `Purge`. A class that implements
  the interface itself has to add them.
- The `Polly`, `Microsoft.Extensions.Http.Polly` and `System.ComponentModel.Annotations`
  dependencies are removed (see Removed). Code that used them through this package has to reference
  them directly.

### Added

- `CorrespondenceResult<T>.ErrorCode` and `CorrespondenceResult<T>.StatusCode`: a failure from an API
  rejection now carries Altinn's numeric error code (from the problem document's `errorCode`) and the
  HTTP status, alongside the message in `Error`. `GetDialogId` passes them on.
- XML documentation for the whole public API.
- README sections on error handling (which HTTP statuses return a failure result and which throw)
  and on the resilience defaults, including how to change them.
- Sending to an existing Dialogporten dialog: `DdCorrespondenceDetails.DialogId` and
  `DdCorrespondenceDetails.TransmissionType`, with the new `Models.TransmissionType` enum. See
  [Sending to an existing dialog](README.md#sending-to-an-existing-dialog).
- `IDdCorrespondenceService.GetDialogId` and `CorrespondenceOverview.DialogId`, to read the dialog a
  correspondence belongs to.
- `ReferenceType.DialogportenTransmissionType`. Reading a correspondence that carries this
  reference type used to fail to deserialize.
- `IDdCorrespondenceService.Purge`, to purge a correspondence as its sender before it is published.
  See [Purge](README.md#purgerequest--correspondenceresultguid).
- `DdCorrespondenceDetails.ReplyOptions`, with the new `Models.ReplyOption`: up to three links Altinn
  shows as buttons on the correspondence's dialog. The library refuses more than three, and reply
  options together with a `DialogId`, before sending. See
  [Reply options](README.md#reply-options-buttons-on-the-dialog).

### Changed

- Retries keep the same policy (3 retries on 408, 429, 5xx and transport failures, exponential
  backoff from 2s) and now add jitter. Responses from retried attempts are disposed instead of
  leaking their connection.
- `Microsoft.Extensions.DependencyInjection` and `Microsoft.Extensions.Http` are pinned to 10.0.12
  instead of the `10.0.*` wildcard.

### Fixed

- `HttpClient.Timeout` is now infinite. Its 100s default matched the pipeline's total timeout and
  fired first, so a slow call surfaced as `TaskCanceledException` instead of
  `CorrespondenceServiceException` (3.0.0-beta and beta.2).
- `Search` sends `From` and `To` in UTC. They were written without their offset, so a local time
  shifted the search window by the caller's UTC offset.

### Removed

- The `Polly`, `Microsoft.Extensions.Http.Polly` and `System.ComponentModel.Annotations` package
  dependencies.

## [2.2.0] - 2026-08-27

The entries below were reconstructed from the release tags after the fact, so they are brief.

### Changed

- Updated `Altinn.ApiClients.Maskinporten` to 10.1.0 and `Polly` to 8.7.0. The
  `Microsoft.Extensions.*` references float on `10.0.*`.
- NuGet lockfiles are committed, so transitive advisories are visible.

## [2.1.x] - 2026-02-17 (pre-release)

Covers `2.1.1-alpha` and `2.1.2-alpha`.

### Added

- `IDdCorrespondenceService.Search`, which finds correspondence ids by resource, role, status,
  date range, senders reference or idempotency key.
- `IDdCorrespondenceService.Get`, which returns a `CorrespondenceOverview` for one correspondence.
- The `altinn:correspondence.read` scope, which `Search` and `Get` need.

## [2.0.x] - 2026-01-26 (pre-release)

Covers `2.0.0-alpha` to `2.0.10-alpha`.

### Breaking

- `IDdMessagingService.SendMessage(DdMessageDetails)` is replaced by
  `IDdCorrespondenceService.SendCorrespondence(DdCorrespondenceDetails)`. It returns a
  `CorrespondenceResult` instead of throwing on API rejections.
- Registration is now `AddDdCorrespondenceService`, configured through `DdCorrespondenceOptions`
  (Maskinporten settings, resource id and `ApiEnvironment`). It replaces
  `AddDdMessagingService<TClientDefinition>` and the `Settings` / `IDdNotificationSettings` model.
- `ReceiptExternal` is simplified to the created correspondences and attachment ids, the
  idempotency key and the senders reference, and it now carries the `CorrespondenceId`.

### Added

- Targets .NET 8, 9 and 10.
- Maskinporten authentication with an X.509 certificate as an alternative to a JWK.
- An `AddDdCorrespondenceService` overload that takes options in code instead of a configuration
  section path.
- Validation of the options at startup.

### Changed

- The Maskinporten token is exchanged for an Altinn token, and only the Altinn token is sent to
  the API.

## [1.0.1] - 2025-11-13

### Breaking

- Registration moved from `IHostBuilder.AddDdCorrespondence(settings, accessTokenProvider)` to
  `IServiceCollection.AddDdMessagingService<TClientDefinition>(maskinportenSection,
  correspondenceSection)`. The library now handles Maskinporten authentication itself, so
  `IAccessTokenProvider` and `BearerTokenHandler` are removed.
- Targets .NET 8 only. .NET 9 support was dropped.

### Changed

- Retries are limited to 408, 429, 5xx and transport failures. Other unsuccessful responses are no
  longer retried.

## [1.0.0] - 2025-10-29

- First release: sends correspondence through the Altinn 3 Correspondence API behind the
  `IDdMessagingService` interface carried over from `Altinn.Oed.Messaging`.

[3.0.0]: https://github.com/Altinn/oed-messaging/compare/correspondence-v2.2.0...HEAD
[2.2.0]: https://github.com/Altinn/oed-messaging/compare/correspondence-v2.1.2-alpha...correspondence-v2.2.0
[2.1.x]: https://github.com/Altinn/oed-messaging/compare/correspondence-v2.0.10-alpha...correspondence-v2.1.2-alpha
[2.0.x]: https://github.com/Altinn/oed-messaging/compare/correspondence-v1.0.1...correspondence-v2.0.10-alpha
[1.0.1]: https://github.com/Altinn/oed-messaging/compare/correspondence-v1.0.0...correspondence-v1.0.1
[1.0.0]: https://github.com/Altinn/oed-messaging/releases/tag/correspondence-v1.0.0
