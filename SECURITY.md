# Security policy

This policy tells you how to report a vulnerability in AzuraCast.NET privately, and what happens after you do.
Thank you for helping to keep the library and its users safe.

## What this policy covers

- The library in [src/AzuraCast.NET/](src/AzuraCast.NET/) and the package built from it.
- The samples in [samples/](samples/), the tools, the scripts and the workflows of this repository.

A weakness in AzuraCast itself belongs to the [AzuraCast project](https://github.com/AzuraCast/AzuraCast/security), not here.

## Supported versions

The newest version of the package receives fixes, and a fix reaches the `main` branch first.
Update to it before you report a problem, and name the version you tested.

## Reporting a vulnerability

Do not open a public issue, discussion or pull request about a vulnerability, and never post an API key or a host name anywhere.

1. Open the **Security** tab of the repository and choose **Report a vulnerability**.
   The report stays private to you and the maintainer until a fix is published.
2. Name the affected version or commit, the steps to reproduce the problem and what an attacker gains.
   Replace your keys and host names with `<api key>` and `<azuracast host>`.

## What happens next

The maintainer confirms the report, works on a fix with you, and agrees with you on a date to publish it.
The fix is published with a GitHub security advisory, which can credit you if you wish.

## If your own key leaked

A key that was posted publicly, also in an issue that was deleted later, must be treated as known.
Delete it in your AzuraCast account and create a new one, because removing the post is not enough.

## Related

- The rules that the code follows for keys, host names, logs and server answers are in the [security rules](docs/000-handbook/080-security.md) and in [the API key and the logs](docs/000-handbook/085-api-key-and-logs.md).
- The [code of conduct](CODE_OF_CONDUCT.md) covers how people treat each other in this project.
