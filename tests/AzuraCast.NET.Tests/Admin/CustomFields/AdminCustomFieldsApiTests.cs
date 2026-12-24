using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Admin.CustomFields;
using AzuraCast.Api.Errors;

using Xunit;

namespace AzuraCast.NET.Tests.Admin.CustomFields;

/// <summary>
/// The custom fields area of the administration sends the right request for each operation and reads the recorded answer.
/// </summary>
public sealed class AdminCustomFieldsApiTests
{
    public static TheoryData<Func<IAzuraCastClient, Task>> NullRequestCalls
        => new()
        {
            static async client => await client.Admin.CustomFields.CreateAsync(NullArgument.Of<AzuraCastCustomFieldCreateRequest>(), TestContext.Current.CancellationToken),
            static async client => await client.Admin.CustomFields.UpdateAsync(2, NullArgument.Of<AzuraCastCustomFieldUpdateRequest>(), TestContext.Current.CancellationToken)
        };

    [Fact]
    public async Task TheCustomFieldsAreListedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-custom-fields");

        IReadOnlyList<AzuraCastCustomField> fields = await recorded.Client.Admin.CustomFields.ListAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/custom_fields");
        AzuraCastCustomField field = Assert.Single(fields);
        Assert.Equal(1, field.Id);
        Assert.Equal("mood", field.ShortName);
    }

    [Fact]
    public async Task ACustomFieldIsReadByItsIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-custom-fields-2");

        AzuraCastCustomField field = await recorded.Client.Admin.CustomFields.GetAsync(2, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/custom_field/2");
        Assert.Equal(2, field.Id);
        Assert.Equal("rw88-field-renamed", field.Name);
        Assert.Equal("isrc", field.AutoAssign);
    }

    [Fact]
    public async Task ACustomFieldIsCreatedAndReturnedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-custom-fields-create");
        AzuraCastCustomFieldCreateRequest body = new() { Name = "rw88-field", ShortName = "rw88_field", AutoAssign = "genre" };

        AzuraCastCustomField field = await recorded.Client.Admin.CustomFields.CreateAsync(body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/custom_fields", """{"name":"rw88-field","short_name":"rw88_field","auto_assign":"genre"}""");
        Assert.Equal(2, field.Id);
        Assert.Equal("genre", field.AutoAssign);
    }

    [Fact]
    public async Task ACustomFieldIsUpdatedWithTheIdAndTheChangedPropertiesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-custom-fields-2-update");
        AzuraCastCustomFieldUpdateRequest body = new() { Name = "rw88-field-renamed", ShortName = "rw88_field", AutoAssign = "isrc" };

        await recorded.Client.Admin.CustomFields.UpdateAsync(2, body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/custom_field/2", """{"name":"rw88-field-renamed","short_name":"rw88_field","auto_assign":"isrc"}""");
    }

    [Fact]
    public async Task ACustomFieldIsDeletedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-custom-fields-2-delete");

        await recorded.Client.Admin.CustomFields.DeleteAsync(2, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/custom_field/2");
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-custom-field-not-found");

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await recorded.Client.Admin.CustomFields.GetAsync(99999, TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/custom_field/99999", exception.RequestPath);
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-custom-fields-denied");

        AzuraCastPermissionDeniedException exception = await Assert.ThrowsAsync<AzuraCastPermissionDeniedException>(async () => await recorded.Client.Admin.CustomFields.ListAsync(TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/custom_fields", exception.RequestPath);
    }

    [Fact]
    public async Task ARejectedRequestIsAValidationExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-custom-fields-validation");

        AzuraCastCustomFieldCreateRequest body = new() { Name = string.Empty };

        AzuraCastValidationException exception = await Assert.ThrowsAsync<AzuraCastValidationException>(async () => await recorded.Client.Admin.CustomFields.CreateAsync(body, TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/custom_fields", exception.RequestPath);
    }

    [Theory]
    [MemberData(nameof(NullRequestCalls))]
    public async Task ANullRequestIsRejectedBeforeAnyRequestAsync(Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await call(recorded.Client));
    }
}
