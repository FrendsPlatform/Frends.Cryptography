# Changelog

## [2.1.0] - 2026-12-29

### Changed

- The default hash function is now `SHA256` instead of `MD5`. Existing processes are unaffected, as they keep their
  stored values; the new default applies only to new or re-edited steps.
- `MD5` and `SHA1` are documented as legacy algorithms. They remain selectable for compatibility.
- Add .net 10 target framework

## [2.0.0] - 2026-07-20

### Changed

- The task now targets .NET 8.
- Added an **Options** parameter to control error handling: you can choose whether the task throws an exception on
  failure (`ThrowErrorOnFailure`) or returns an error result with details (`ErrorMessageOnFailure`).
- The result now includes a `Success` flag and an `Error` object with details when the hash computation fails.
- **Breaking change**: The `GenerateHash` method signature has been updated to include the new `Options` and
  `CancellationToken` parameters.

## [1.0.0] - 2022-08-11

### Added

- Initial implementation
