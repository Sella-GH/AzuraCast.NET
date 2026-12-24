using System;
using System.Collections.Generic;
using System.Linq;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// Compares the operations of the OpenAPI document with the client methods that claim them.
/// </summary>
internal static class OperationCoverage
{
    /// <summary>
    /// The path of the committed list of operations without a client method, which the messages name.
    /// </summary>
    internal const string ListPath = "openapi/uncovered-operations.txt";

    /// <summary>
    /// Returns the problems of the claims: an unknown operation, an operation claimed twice, a page method that the document or a whole-list method does not back, a paged operation without a page method, and the difference between the operations without a method and the committed list.
    /// </summary>
    /// <param name="operationIds">Every operationId of the document.</param>
    /// <param name="pagedIds">The operationIds that the document marks with <c language="text">x-pagedAnswer</c>.</param>
    /// <param name="claims">The client methods that carry the attribute, with the operationId they name and whether they read a page.</param>
    /// <param name="listed">The operationIds of the committed list of operations without a method.</param>
    public static List<string> Check(IReadOnlyCollection<string> operationIds, IReadOnlyCollection<string> pagedIds, IReadOnlyCollection<(string Method, string OperationId, bool IsPage)> claims, IReadOnlyCollection<string> listed)
    {
        List<string> problems = [];
        HashSet<string> known = [with(StringComparer.Ordinal), .. operationIds];

        foreach ((string method, string operationId, _) in claims.Where(claim => !known.Contains(claim.OperationId)))
        {
            problems.Add($"{method} names the operationId '{operationId}', which the document does not have.");
        }

        foreach (IGrouping<(string OperationId, bool IsPage), (string Method, string OperationId, bool IsPage)> group in claims.GroupBy(static claim => (claim.OperationId, claim.IsPage)).Where(static group => group.Skip(1).Any()))
        {
            string subject = (group.Key.IsPage) ? "A page of the operationId" : "The operationId";

            problems.Add($"{subject} '{group.Key.OperationId}' is claimed by {string.Join(" and ", group.Select(static claim => claim.Method))}.");
        }

        HashSet<string> paged = [with(StringComparer.Ordinal), .. pagedIds];
        HashSet<string> claimed = [with(StringComparer.Ordinal), .. claims.Where(static claim => !claim.IsPage).Select(static claim => claim.OperationId)];
        HashSet<string> claimedPages = [with(StringComparer.Ordinal), .. claims.Where(static claim => claim.IsPage).Select(static claim => claim.OperationId)];
        foreach ((string method, string operationId, _) in claims.Where(claim => claim.IsPage && known.Contains(claim.OperationId)))
        {
            if (!paged.Contains(operationId))
            {
                problems.Add($"{method} reads a page of '{operationId}', which the document does not mark with x-pagedAnswer.");
            }
            else if (!claimed.Contains(operationId))
            {
                problems.Add($"{method} reads a page of '{operationId}', which has no method for the whole list.");
            }
        }

        string[] withoutPage = [.. paged.Where(id => claimed.Contains(id) && !claimedPages.Contains(id)).Order(StringComparer.Ordinal)];
        if (withoutPage.Length is > 0)
            problems.Add("Add a page method (IsPage = true) for these operations, which the document marks with x-pagedAnswer:" + Environment.NewLine + string.Join(Environment.NewLine, withoutPage));

        string[] uncovered = [.. operationIds.Where(id => !claimed.Contains(id)).Order(StringComparer.Ordinal)];
        string[] toAdd = [.. uncovered.Except(listed, StringComparer.Ordinal)];
        string[] toRemove = [.. listed.Except(uncovered, StringComparer.Ordinal)];

        if (toAdd.Length is > 0)
            problems.Add($"Add these operations to {ListPath} (they have no client method):" + Environment.NewLine + string.Join(Environment.NewLine, toAdd));

        if (toRemove.Length is > 0)
            problems.Add($"Remove these operations from {ListPath} (they have a client method, or the document dropped them):" + Environment.NewLine + string.Join(Environment.NewLine, toRemove));

        if (!listed.SequenceEqual(listed.Order(StringComparer.Ordinal), StringComparer.Ordinal))
            problems.Add($"{ListPath} is not sorted ordinally.");

        return problems;
    }
}
