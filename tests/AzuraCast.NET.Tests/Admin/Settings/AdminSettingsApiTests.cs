using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api.Admin.Settings;
using AzuraCast.Api.Errors;

using Xunit;

namespace AzuraCast.NET.Tests.Admin.Settings;

/// <summary>
/// The operations of the system settings, called through the public client against recorded answers.
/// </summary>
public sealed class AdminSettingsApiTests
{
    [Fact]
    public async Task GetReadsTheSystemSettingsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-settings");

        AzuraCastSettings settings = await recorded.Client.Admin.Settings.GetAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/settings");
        Assert.Equal("Instance name", settings.InstanceName);
        Assert.Equal(60, settings.HistoryKeepDays);
    }

    [Fact]
    public async Task UpdateSendsOnlyTheSettingsThatTheRequestSetsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-settings-update");
        AzuraCastSettingsUpdateRequest request = new() { InstanceName = "local test", HistoryKeepDays = 60 };

        await recorded.Client.Admin.Settings.UpdateAsync(request, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/settings", """{"instance_name":"local test","history_keep_days":60}""");
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-settings-denied");

        AzuraCastPermissionDeniedException exception = await Assert.ThrowsAsync<AzuraCastPermissionDeniedException>(async () => await recorded.Client.Admin.Settings.GetAsync(TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/settings", exception.RequestPath);
    }

    [Fact]
    public async Task ARejectedSettingIsAValidationExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-settings-invalid");

        AzuraCastSettingsUpdateRequest body = new() { HistoryKeepDays = -1 };

        AzuraCastValidationException exception = await Assert.ThrowsAsync<AzuraCastValidationException>(async () => await recorded.Client.Admin.Settings.UpdateAsync(body, TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/settings", exception.RequestPath);
    }

    [Fact]
    public async Task ANullRequestIsRejectedBeforeAnyRequestAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await recorded.Client.Admin.Settings.UpdateAsync(NullArgument.Of<AzuraCastSettingsUpdateRequest>(), TestContext.Current.CancellationToken));
    }
}
