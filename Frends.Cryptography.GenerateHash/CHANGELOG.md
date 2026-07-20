# Changelog

## [2.0.0] - 2026-07-20
### Changed
- The task now targets .NET 8.
- Added an **Options** parameter to control error handling: you can choose whether the task throws an exception on failure (`ThrowErrorOnFailure`) or returns an error result with details (`ErrorMessageOnFailure`).
- The result now includes a `Success` flag and an `Error` object with details when the hash computation fails.
- **Breaking change**: The `GenerateHash` method signature has been updated to include the new `Options` and `CancellationToken` parameters.

## [1.0.0] - 2022-08-11
### Added
- Initial implementation