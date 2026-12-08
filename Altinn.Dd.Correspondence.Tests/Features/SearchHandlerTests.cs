using Altinn.Dd.Correspondence.Features.Search;
using Altinn.Dd.Correspondence.HttpClients;
using Altinn.Dd.Correspondence.Models;
using System.Net;
using Altinn.Dd.Correspondence.Tests.TestSupport;

using CorrespondencesRoleType = Altinn.Dd.Correspondence.Models.CorrespondencesRoleType;


namespace Altinn.Dd.Correspondence.Tests.Features;

/// <summary>
/// Covers the guard clauses and error translation in Features.Search.Handler. Role and ResourceId
/// are mandatory on the Altinn 3 endpoint, so the handler must reject a query locally rather than
/// spend a call discovering it.
/// </summary>
public class SearchHandlerTests
{
    private static Query AValidQuery() => new(
        ResourceId: "digdir-dd-correspondence",
        Role: CorrespondencesRoleType.Sender);

    [Fact]
    public async Task Search_WithoutRole_FailsWithoutCallingTheApi()
    {
        using var harness = new HandlerHarness().RespondsWith(HttpMethod.Get, new CorrespondencesExt { Ids = [] });
        var sut = new Handler(harness.Client());

        var result = await sut.Handle(AValidQuery() with { Role = null });

        Assert.True(result.IsFailure);
        Assert.Equal("Role is required for searching correspondences.", result.Error);
        Assert.Equal(0, harness.RequestCount);
    }

    [Fact]
    public async Task Search_WithoutResourceId_FailsWithoutCallingTheApi()
    {
        using var harness = new HandlerHarness().RespondsWith(HttpMethod.Get, new CorrespondencesExt { Ids = [] });
        var sut = new Handler(harness.Client());

        var result = await sut.Handle(AValidQuery() with { ResourceId = null });

        Assert.True(result.IsFailure);
        Assert.Equal("ResourceId is required for searching correspondences.", result.Error);
        Assert.Equal(0, harness.RequestCount);
    }

    [Fact]
    public async Task Search_WithAValidQuery_ReturnsTheMatchingIds()
    {
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid() };
        using var harness = new HandlerHarness().RespondsWith(HttpMethod.Get, new CorrespondencesExt { Ids = ids });
        var sut = new Handler(harness.Client());

        var result = await sut.Handle(AValidQuery());

        Assert.True(result.IsSuccess, result.Error);
        Assert.Equal(ids, result.Value);
        Assert.Equal(1, harness.RequestCount);
    }

    [Fact]
    public async Task Search_ForwardsTheOptionalFiltersAsQueryParameters()
    {
        using var harness = new HandlerHarness().RespondsWith(HttpMethod.Get, new CorrespondencesExt { Ids = [] });
        var sut = new Handler(harness.Client());

        var result = await sut.Handle(AValidQuery() with
        {
            SendersReference = "caller-reference",
            Status = CorrespondenceStatus.Published
        });

        Assert.True(result.IsSuccess, result.Error);
        Assert.Contains("resourceId=digdir-dd-correspondence", harness.LastRequestQuery);
        Assert.Contains("sendersReference=caller-reference", harness.LastRequestQuery);
        // The enums go on the wire by their EnumMember name, not their numeric value.
        Assert.Contains("role=Sender", harness.LastRequestQuery);
        Assert.Contains("status=Published", harness.LastRequestQuery);
    }

    [Fact]
    public async Task Search_SendsFromAndToAsUtc()
    {
        // The generated client formats the window without an offset, so a time given in another
        // offset has to be converted first or the window shifts by that offset.
        using var harness = new HandlerHarness().RespondsWith(HttpMethod.Get, new CorrespondencesExt { Ids = [] });
        var sut = new Handler(harness.Client());
        var oslo = TimeSpan.FromHours(2);

        var result = await sut.Handle(AValidQuery() with
        {
            From = new DateTimeOffset(2026, 9, 25, 16, 0, 0, oslo),
            To = new DateTimeOffset(2026, 9, 25, 18, 30, 0, oslo)
        });

        Assert.True(result.IsSuccess, result.Error);
        var query = Uri.UnescapeDataString(harness.LastRequestQuery!);
        Assert.Contains("from=2026-09-25T14:00:00", query);
        Assert.Contains("to=2026-09-25T16:30:00", query);
    }

    [Fact]
    public async Task Search_WhenApiRejectsTheRequest_ReturnsFailureCarryingTheProblemDetail()
    {
        using var harness = new HandlerHarness()
            .RespondsWithProblem(HttpMethod.Get, HttpStatusCode.BadRequest, "Invalid resource id");
        var sut = new Handler(harness.Client());

        var result = await sut.Handle(AValidQuery());

        Assert.True(result.IsFailure);
        Assert.Equal("Invalid resource id", result.Error);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task Search_WhenAltinnRejects_CarriesItsErrorCodeAndStatus()
    {
        using var harness = new HandlerHarness()
            .RespondsWithProblem(HttpMethod.Get, HttpStatusCode.BadRequest, "Invalid search", 1099);
        var sut = new Handler(harness.Client());

        var result = await sut.Handle(AValidQuery());

        Assert.True(result.IsFailure);
        Assert.Equal(1099, result.ErrorCode);
        Assert.Equal(400, result.StatusCode);
    }
}
