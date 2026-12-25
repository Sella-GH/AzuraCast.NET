---
title: Prove the AOT check fails
type: runbook
summary: Publish the AOT consumer with the property AotCheckUnsafe and see the publish fail with IL2057, which shows that the AOT check catches a call that the compiler cannot trim.
audience: [agent, human]
covers: [tests/AzuraCast.NET.AotCheck/**]
last_reviewed: 2026-12-25
status: current
---

# Prove the AOT check fails

Use this runbook after a change to the AOT check, the consumer or the toolchain, to see that the check still fails when it should.
What the check does is in [the AOT check](005-ci.md#the-aot-check).
Follow it from the top; do not skip a check.

**Last run:** 2026-12-19 on Windows (`win-x64`): step 1 failed with IL2057 and step 2 passed, as expected.

## Before you start

- The linker of native AOT for your machine: the C++ build tools of Visual Studio on Windows, `clang` and `zlib1g-dev` on Linux, Xcode on macOS.
- The runtime identifier of your machine, such as `win-x64`, `linux-x64` or `osx-arm64`.

## Steps

1. Publish the consumer with the property `AotCheckUnsafe`, which compiles in a call to `Type.GetType` with a name known only at run time:

   ```bash
   dotnet publish tests/AzuraCast.NET.AotCheck -c Release -f net11.0 -r <runtime identifier> -warnaserror -p:AotCheckUnsafe=true
   ```

   **Expect:** the publish fails with IL2057.
   **Otherwise:** the check is blind to that call; repair the check before you trust its result.
2. Publish the consumer without the property:

   ```bash
   dotnet publish tests/AzuraCast.NET.AotCheck -c Release -f net11.0 -r <runtime identifier> -warnaserror
   ```

   **Expect:** the publish analyses the whole library and succeeds without an IL2xxx or IL3xxx warning.
   **Otherwise:** the failure is real; fix the code that the warning names.

## Afterwards

- Delete the folders that the publish wrote under `artifacts/`, or leave them: they are ignored.
