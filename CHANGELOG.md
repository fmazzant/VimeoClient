# Changelog

All notable changes to the `Mafesoft.VimeoClient` packages (`Mafesoft.VimeoClient` and, since 3.4.2,
`Mafesoft.VimeoClient.Extensions.DependencyInjection`) are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and the versions have the form `3.4.X.Y`: `3.4` is the Vimeo API version, `X` the major version of the library
(breaking changes) and `Y` the minor and patch releases (see "Package version" in the README).

## [3.4.4.3] - 2026-12-30

No changes to the library code or to the dependencies of the packages: same features as 3.4.4.2.

### Changed

- Dependabot update ([#84](https://github.com/fmazzant/VimeoClient/pull/84)) not applied to the packages:
  Microsoft.Extensions stays at 10.0.15, the version `Mafesoft.RestClient` 3.2.2 brings.

## [3.4.4.2] - 2026-12-20

No changes to the library code: same features as 3.4.4.1.

### Changed

- `Mafesoft.RestClient` 3.2.2 (was 3.2.1). Microsoft.Extensions stays at 10.0.15, the version it brings.

## [3.4.4.1] - 2026-12-12

No changes to the public API.

### Fixed

- Upload: the tus upload stopped at the first network blip. After a failed chunk the offset received by Vimeo was read
  at once, and if that read failed too the upload stopped without using the retries. Now the upload waits after each
  failure (1 s, then 2 s, 4 s ..., at most 30 s) and a failed read of the offset counts towards
  `VimeoVideos.UploadChunkRetries` like a failed chunk; `ResumeUploadAsync` retries its first read too.
  ([#77](https://github.com/fmazzant/VimeoClient/issues/77))
- Upload: a chunk accepted by the server with an `Upload-Offset` that does not advance was sent again at once, without
  end. It is now a failure: the upload reads the offset from Vimeo and retries, and stops after
  `UploadChunkRetries` attempts with an exception that says the upload did not advance.
  ([#78](https://github.com/fmazzant/VimeoClient/issues/78))

## [3.4.4] - 2026-12-05

### Added

- Typed errors: `VimeoException`, with `StatusCode` and the Vimeo error of the response (`ErrorMessage`,
  `DeveloperMessage`, `ErrorCode`, `Link`). `result.GetVimeoError()` reads the Vimeo error (null if not a Vimeo error),
  `result.EnsureVimeoSuccess()` and `task.EnsureVimeoSuccessAsync()` throw a `VimeoException` for an HTTP error status,
  or the exception of the result without a response. The methods still report the errors in the result: the exception
  is opt-in. ([#22](https://github.com/fmazzant/VimeoClient/issues/22))
- `VimeoProperties.SkipCertificateValidation`: skips the validation of the server certificate, use it only in
  development (default `false`). ([#19](https://github.com/fmazzant/VimeoClient/issues/19))

### Changed

- Without an access token the result has a `VimeoMissingAccessTokenException` (an `ArgumentNullException`,
  `ParamName` `AccessToken`) instead of an `ArgumentNullException` with the message as parameter name.
  ([#22](https://github.com/fmazzant/VimeoClient/issues/22))
- `VimeoProperties.ValidCertificates` holds the SHA-1 thumbprints of the certificate (`GetCertHashString()`): the
  comparison ignores the case and the `:`, space and `-` separators, so the fingerprint printed by OpenSSL or by the
  browser can be pasted as it is. README: Certificates section with the OpenSSL command and the renewal caveat.
  ([#19](https://github.com/fmazzant/VimeoClient/issues/19))

- Version scheme `3.4.X.Y`: `3.4` stays the Vimeo API version, `X` is the major version of the library and `Y` the
  minor and patch releases. The next breaking release is 3.4.5 (not 4.0.0).

### Deprecated

- `VimeoProperties.Debug`: use `SkipCertificateValidation`, which it sets.
  ([#19](https://github.com/fmazzant/VimeoClient/issues/19))

## [3.4.3] - 2026-12-03

No changes to the library code: same features as 3.4.2.

### Changed

- `Mafesoft.RestClient` 3.2.1 (was 3.2.0), which brings Microsoft.Extensions 10.0.15.
- `Mafesoft.VimeoClient.Extensions.DependencyInjection`: `Microsoft.Extensions.DependencyInjection.Abstractions` and
  `Microsoft.Extensions.Configuration.Binder` 10.0.15 (were 10.0.14).

## [3.4.2] - 2026-11-18

### Added

- Rate limits and retry: `VimeoProperties.MaxRetries` (default 0, no retry as before), `RetryDelay` (1 s) and
  `RetryNonIdempotentMethods` (false). With `MaxRetries > 0` the requests are retried on 429, 408, 500, 502, 503, 504,
  network errors and timeouts, with exponential backoff and jitter, honoring `Retry-After` (up to 30 s); POST and
  PATCH only with `RetryNonIdempotentMethods`. `result.RetryCount` reports the attempts. `result.GetRateLimit()`
  returns a `VimeoRateLimit` (`X-RateLimit-Limit`, `-Remaining`, `-Reset`), or null without the headers.
  ([#15](https://github.com/fmazzant/VimeoClient/issues/15))
- Resumable uploads (tus): `client.Videos.UploadAsync(filePath | stream, parameters, progress, cancellationToken)`
  creates the video and sends the file in chunks (`VimeoVideos.UploadChunkSize`, 8 MB), resuming from the offset
  received by Vimeo after a failed chunk (up to `UploadChunkRetries`, 3, in a row). `ResumeUploadAsync(uploadLink,
  stream, ...)` continues an upload that did not complete. `VimeoUploadResult` reports `Video`, `UploadLink`, `Size`,
  `Offset`, `IsCompleted`, `StatusCode` and `Exception`; HTTP errors are reported, not thrown. The stream must be
  seekable. ([#14](https://github.com/fmazzant/VimeoClient/issues/14))
- Interfaces: `IVimeo` and one interface per section (`IVimeoVideos`, `IVimeoUsers`, ...), with every public method,
  for mocking and dependency injection. `Vimeo` implements the section properties of `IVimeo` explicitly, so the
  existing API does not change. ([#17](https://github.com/fmazzant/VimeoClient/issues/17))
- New package **Mafesoft.VimeoClient.Extensions.DependencyInjection**: `services.AddVimeoClient(options => ...)` or
  `AddVimeoClient(configuration.GetSection("Vimeo"), ...)` registers `VimeoProperties`, `Vimeo`, `IVimeo` and every
  section interface as singletons (`TryAdd`, so a fake registered before is kept). ([#17](https://github.com/fmazzant/VimeoClient/issues/17))
- Nullable reference types: the packages are annotated. The fields of the Vimeo responses, the optional parameters and
  the results that can be missing (`Pagination.Next()` / `Previous()` on the last / first page, `GetRateLimit()`,
  `VimeoUploadResult.Video`, ...) are nullable. No runtime change; applications with nullable enabled get warnings
  where they read a response field without checking it. ([#18](https://github.com/fmazzant/VimeoClient/issues/18))

### Changed

- The default branch is `main` (was `master`).
- NuGet publishing packs both packages, checks that they have the same version and creates the GitHub Release of the
  tag with the notes of this file.
- Dependabot: grouped minor and patch NuGet updates, major updates ignored. `Mafesoft.RestClient` updated.

## [3.4.1] - 2026-11-14

### Added

- An `...Async` version of every API method of `Vimeo` and of every section (`client.Videos`, `client.Users`,
  `client.OnDemand`, ...): 484 new methods that return a `Task<RestResult<...>>`. The synchronous methods are
  unchanged; the methods that return the non-generic `RestResult` return `Task<RestResult<string>>` in the async
  version, as `VimeoLive` does. `[Obsolete]` methods have no async version.
  ([#12](https://github.com/fmazzant/VimeoClient/issues/12))
- `CancellationToken`: every asynchronous method has an optional `cancellationToken` last parameter, also the
  existing ones of `VimeoLive` and `VimeoAPIInformation`. When the token is canceled the request stops and the result
  has `IsCancellationRequested` set (no exception). `CommonFormatsParameters.SizesAsync` / `BatchAsync` have an extra
  overload `(command, array, CancellationToken)`. ([#13](https://github.com/fmazzant/VimeoClient/issues/13))
- Easier pagination: `Pagination<T>.NextAsync()` / `PreviousAsync()`, `GetAllItems()` (all the targets) and
  `GetAllItemsAsync()` for `await foreach` (.NET Standard 2.1, .NET 8 and later), which load the next pages one at a
  time while the items are read. ([#16](https://github.com/fmazzant/VimeoClient/issues/16))

### Fixed

- The lists of Categories, Channels, Groups, Likes, Users and Watch Later: `Next()` / `Previous()` are available on
  every page; before, the second page had no `Next()`. Same requests as before.
  ([#16](https://github.com/fmazzant/VimeoClient/issues/16))

### Changed

- The section classes are `partial` (the async methods are in separate files).
- CI and CodeQL run on the `release/*` and `release-candidate/*` branches too, not only on `master`.

## [3.4.0.4] - 2026-11-14

No breaking changes.

### Added

- XML documentation for every public type and member, published with the package, so IntelliSense shows it.
  ([#20](https://github.com/fmazzant/VimeoClient/issues/20))
- SourceLink and the symbol package (`.snupkg`): you can step into the library code while debugging.
  ([#21](https://github.com/fmazzant/VimeoClient/issues/21))
- Optional integration tests against the Vimeo API, skipped when `VIMEO_ACCESS_TOKEN` is not set.
  ([#24](https://github.com/fmazzant/VimeoClient/issues/24))

### Changed

- Simpler sample app: the keys are read from `dotnet user-secrets` or environment variables, with the common
  scenarios (authenticated user, videos with pagination, upload, webhooks).
  ([#25](https://github.com/fmazzant/VimeoClient/issues/25))
- Package description updated, empty `Body\Category` folder removed.
  ([#23](https://github.com/fmazzant/VimeoClient/issues/23))
- NuGet workflow: version input on manual runs, the tag must match `<Version>`.
- README: Support section with a PayPal donation link.

[3.4.0.4]: https://github.com/fmazzant/VimeoClient/compare/v3.4.0.3...v3.4.0.4

The versions before 3.4.0.4 are listed in the [GitHub releases](https://github.com/fmazzant/VimeoClient/releases).
