# Security Policy

## Supported Versions

| Version | Supported |
| ------- | --------- |
| 3.4.x (`Mafesoft.VimeoClient*`) | :white_check_mark: |
| < 3.4 (`Mafe.VimeoClient`) | :x: |

The `Mafe.VimeoClient` package is deprecated: migrate to `Mafesoft.VimeoClient`
(see [Migrating from Mafe.VimeoClient](README.md#installation)).

## Reporting a Vulnerability

Please **do not open a public issue** for a security problem.

Report it privately with [GitHub private vulnerability reporting](https://github.com/fmazzant/VimeoClient/security/advisories/new)
(**Security** tab → **Report a vulnerability**), describing:

- the affected package and version;
- how to reproduce the problem;
- the impact you expect.

You will receive an answer as soon as possible. When the problem is confirmed, a fixed version is released and
the advisory is published with credit to the reporter, unless you prefer to stay anonymous.

## The access token

The Vimeo access token gives access to the account it belongs to. Keep it where the application keeps its other
secrets (user secrets, environment variables, a key vault), never in the source code or in a configuration file
committed to the repository, and give it only the scopes the application needs.
