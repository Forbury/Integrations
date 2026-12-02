# Changelog

Notable changes to the Forbury.Integrations NuGet package. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). Releases before 1.10.0 are
listed on [GitHub Releases](https://github.com/Forbury/Integrations/releases).

Add an entry under the version in the csproj with each PR. On release, replace
`Unreleased` with the date and copy the section into the GitHub Release.

## [2.0.0] - 2026-12-02

This is a breaking change for anyone not on .NET 10. The public API is unchanged.

### Changed

- The package now targets `net10.0` only, replacing `netstandard2.0` and `net8.0`.
  .NET Framework, .NET Core 3.1 to 7, .NET 8 and .NET 9 apps can no longer install it
  and should stay on 1.10.0.

### Removed

- The `netstandard2.0` build and its package dependencies: the ASP.NET Core 2.3.14
  packages, Microsoft.Extensions.Configuration.Binder, Microsoft.Extensions.Http,
  System.Net.Http and System.ComponentModel.Annotations. ASP.NET Core and
  Microsoft.Extensions come from the shared framework, so the only package dependency
  is Newtonsoft.Json.

## [1.10.0] - 2026-12-01

The public API is unchanged.

### Changed

- Target frameworks are now `netstandard2.0` and `net8.0`, replacing `net48`,
  `netcoreapp3.1`, `net5.0`, `net6.0`, `net7.0` and `net8.0`. .NET Framework apps and
  .NET Core 3.1 to 7 apps use the `netstandard2.0` build. .NET 8 and later, including
  .NET 10, use the `net8.0` build.
- On `net8.0`, ASP.NET Core and Microsoft.Extensions come from the shared framework,
  so the only package dependency is Newtonsoft.Json.
- On `netstandard2.0`, the ASP.NET Core packages move from 2.2 to 2.3.14 and
  Microsoft.Extensions.Http from 3.1.9 to 8.0.1.
  Microsoft.Extensions.Configuration.Binder and System.ComponentModel.Annotations are
  now direct dependencies.

### Removed

- The IdentityServer4.Storage dependency, which is end of life, and the ASP.NET Core
  2.2 packages. An app that used either of them only through this package now needs
  to reference it directly.

### Security

- No longer brings in Microsoft.AspNetCore.Routing 2.2.0, which Sonatype flags for
  [CVE-2020-1161](https://nvd.nist.gov/vuln/detail/CVE-2020-1161).
- Requires Microsoft.AspNetCore.WebUtilities 2.3.14 on `netstandard2.0`. Earlier 2.3.x
  versions carry CVE-2026-118750
  ([GHSA-6527-9fp8-r4x6](https://github.com/advisories/GHSA-6527-9fp8-r4x6)).

[2.0.0]: https://github.com/Forbury/Integrations/compare/1.10.0...2.0.0
[1.10.0]: https://github.com/Forbury/Integrations/compare/1.9.3...1.10.0
