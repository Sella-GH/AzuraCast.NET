---
title: Area labels
type: rules
summary: The labels for the parts of this product and who applies them, next to the four general area labels.
audience: [agent, human]
covers: [.github/dependabot.yml, scripts/OpenApiPullRequest.psm1]
last_reviewed: 2026-12-25
status: current
---

# Area labels

These labels complete the ones of [Issues and labels](020-issues-and-labels.md#labels), whose rules hold for them too.

1. **The parts of this product have these labels,** so a search finds the work on one of them:

   | Label | For | Applied by |
   |---|---|---|
   | `area-library` | The library: clients, the HTTP core, errors, logging and serialisation | Hand |
   | `area-models` | The generated models and request descriptions, the model generator, the OpenAPI snapshot and its patches | Hand, and the [update of the snapshot](../500-operations/095-update-the-openapi-snapshot.md) on its pull request |
   | `area-analyzers` | The analysers of this repository and their tests | Hand |
   | `area-samples` | The samples | Hand |

2. **`area-tests` covers the recorded fixtures, the recorder and the local AzuraCast server as well,** because they exist for the tests.
3. **`area-docs` covers the DocFX site as well,** because its pages are documents.
4. **`area-ci` covers the configuration of Dependabot as well,** because it moves the pins, which the label covers.
5. **The update bot of the [general labels](020-issues-and-labels.md#labels) is [Dependabot](../../.github/dependabot.yml), and a person applies the labels of this page,** because the configuration of the bot sets labels by the kind of an update and not by the part of the product.
   The update of the snapshot is the exception, because its pull request always changes the same part.
