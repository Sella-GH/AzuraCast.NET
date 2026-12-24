---
title: Security
type: rules
summary: What never goes into a file, a log or a pull request, how outside input is treated, which permissions a token gets, what telemetry needs, and how a vulnerability is reported.
audience: [agent, human]
last_reviewed: 2026-12-24
status: current
---

# Security

These rules apply to code, tests, logs, documents, commit messages, issues and pull requests.

## Secrets and identifiers

1. **No secret, real host name, contact address or personal data goes into a file, a test, an issue or a pull request.**
   Git keeps every commit, so a secret that was committed once has to be revoked, and removing it from the tree is not enough.
   Write a placeholder of lower-case words in angle brackets instead, such as `<your host>` and `<api key>`.
2. **A program reads its secrets from a secret store of the platform, environment variables or a settings file outside Git, never from a constant,** which Git keeps with every commit.
3. **Settings of one machine are never committed:** user settings, files with credentials, build output, local databases and logs.
   The project lists them in its `.gitignore`, so that none is staged by accident.
4. **Test data is anonymised.**
   A recorded answer keeps no real host, name, address or key, and a test of the project must fail when a committed file holds one, because a person overlooks one value in a long file.
5. **A secret scan reads the whole history, not only the diff,** because a secret in an earlier commit is just as public.
   A reviewed false positive goes into the ignore file of the scanner with its fingerprint, and history is not rewritten for it.
6. **Leave the user name out of a path** in a log, a screenshot, a document and an error report, because it names a person.

## Logs and messages

1. **Never log a secret, the value of a setting or the content of a file,** and keep them out of exception messages, because both reach log files, error reports and issues.
   Log paths, counts and names of operations instead.
2. **A secret never goes into an address.**
   Send it in a header or in the body, because logs and proxies keep addresses.
3. **An address that a user typed is logged only up to its origin,** the scheme, the host and the port, because the rest may hold a token.
4. **A trace and a metric carry only fixed names,** such as the operation, the method and the template of the path, and never a host, a value or an exception message, because they leave the machine by design.
5. **Check what the HTTP client logs by itself.**
   Its default logging can write headers and whole addresses, so turn it off or filter it where a request carries a secret.

## Outside input

1. **Outside input is untrusted until it is checked.**
   That covers a path, an address, an archive entry, a registry value, a file name, a version argument, a request body, and the answer of a server, which may be misconfigured or taken over.
2. **Check a value before it reaches a path, a command, a query, an address or markup, and add a test for every rule that you touch,** because a check without a test is removed by accident.
3. **Every value in an address is escaped,** and an empty segment, `.` and `..` are rejected, because such a value leads the request to another place.
4. **SQL is parameterised.**
   A value never becomes a part of the text of a statement.
5. **Text from outside is shown as text, never as markup,** and an address from outside becomes a link only when its scheme is `http` or `https`.
6. **A server checks everything that it accepts,** whatever a client has checked before.
   The checks of a client give quick feedback and are never the only ones, because anybody can send a request without that client.

## Permissions

1. **A token, an app or a job gets only the permissions that its work needs, and only on the repositories where that work is,** because its key can do everything that was granted.
2. **Prefer a short-lived token to a stored one,** such as the token of a run or a login through OpenID Connect, because a stored key can be copied and used later.

## Dependencies

1. **Set up the build to fail on a package with a known vulnerability,** so that none ships unnoticed.
   An advisory without a fixed version is suppressed for its address only, with the reason and the date, so the next one is still reported.
2. **Each package has exactly one source,** so a package of the same name from another source cannot take its place.

## Telemetry

These rules apply where a product sends usage or error data.

1. **Nothing is sent before the user has agreed, and nothing after a no,** not even an anonymous sign of life.
   Each kind of data has a choice of its own, which is off at first.
2. **Never call the data anonymous when it carries an identifier of the installation.**
   It is pseudonymous, and the privacy text says so.
3. **Personal data is removed on the device, before the report leaves it,** because a rule on the server works only after the data has arrived.
4. **A change of what is collected or stored changes the privacy text in the same change,** so the text is true on every day.

## Reporting a vulnerability

1. **Never open a public issue, discussion or pull request about a vulnerability,** because it shows the weakness to everyone before a fix exists.
   A public repository says in its `SECURITY.md` how to report one in private, and in a private repository it goes to the owner directly.
2. **A security review and its evidence stay out of a public tree, its commits and its pull requests.**
   A fix says what it changes and not how the old behaviour could be attacked, because not every user has the fix yet.
