using Microsoft.AspNetCore.Http;
using NSubstitute;
using SimpleAuctions.Endpoints;
using SimpleAuctions.Models;
using SimpleAuctions.Repositories;

namespace SimpleAuctions.UnitTests.Endpoints;

// Enhetstester av handlern POST /api/auctions/{id}/cancel (regel R6).
// Repositories ersätts med NSubstitute så att ingen databas behövs.
public class AdminEndpointsTests
{
    private static readonly DateTimeOffset Now = new(2030, 1, 1, 12, 0, 0, TimeSpan.Zero);
    private const int AdminId = 5;

    private readonly IAuctionRepository auctions = Substitute.For<IAuctionRepository>();
    private readonly ICancellationRepository cancellations = Substitute.For<ICancellationRepository>();

    public AdminEndpointsTests()
    {
        // Standardläge: användare 5 är admin, auktion 1 är pågående och inte avbruten.
        cancellations.IsAdmin(AdminId).Returns(true);
        auctions.GetById(1).Returns(new Auction(1, "Testsak", Now.AddDays(1), SellerId: 2));
        cancellations.IsCancelled(1).Returns(false);
    }

    private static int StatusOf(IResult result) =>
        Assert.IsAssignableFrom<IStatusCodeHttpResult>(result).StatusCode ?? 0;

    [Fact]
    public async Task Cancel_Returns401_WhenNotLoggedIn()
    {
        IResult result = await AdminEndpoints.CancelAuctionAsync(1, userId: null, auctions, cancellations, Now);

        Assert.Equal(StatusCodes.Status401Unauthorized, StatusOf(result));
        await cancellations.DidNotReceive().Cancel(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTimeOffset>());
    }

    [Fact]
    public async Task Cancel_Returns403_WhenUserIsNotAdmin()
    {
        cancellations.IsAdmin(7).Returns(false);

        IResult result = await AdminEndpoints.CancelAuctionAsync(1, userId: 7, auctions, cancellations, Now);

        Assert.Equal(StatusCodes.Status403Forbidden, StatusOf(result));
        await cancellations.DidNotReceive().Cancel(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTimeOffset>());
    }

    [Fact]
    public async Task Cancel_Returns404_WhenAuctionDoesNotExist()
    {
        auctions.GetById(99).Returns((Auction?)null);

        IResult result = await AdminEndpoints.CancelAuctionAsync(99, AdminId, auctions, cancellations, Now);

        Assert.Equal(StatusCodes.Status404NotFound, StatusOf(result));
        await cancellations.DidNotReceive().Cancel(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTimeOffset>());
    }

    [Fact]
    public async Task Cancel_Returns400_WhenAuctionIsAlreadyCancelled()
    {
        cancellations.IsCancelled(1).Returns(true);

        IResult result = await AdminEndpoints.CancelAuctionAsync(1, AdminId, auctions, cancellations, Now);

        Assert.Equal(StatusCodes.Status400BadRequest, StatusOf(result));
        await cancellations.DidNotReceive().Cancel(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTimeOffset>());
    }

    [Fact]
    public async Task Cancel_Returns400_WhenAuctionHasEnded()
    {
        auctions.GetById(1).Returns(new Auction(1, "Testsak", Now.AddDays(-1), SellerId: 2));

        IResult result = await AdminEndpoints.CancelAuctionAsync(1, AdminId, auctions, cancellations, Now);

        Assert.Equal(StatusCodes.Status400BadRequest, StatusOf(result));
        await cancellations.DidNotReceive().Cancel(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<DateTimeOffset>());
    }

    [Fact]
    public async Task Cancel_Returns200AndSavesCancellation_WhenAdminCancelsActiveAuction()
    {
        IResult result = await AdminEndpoints.CancelAuctionAsync(1, AdminId, auctions, cancellations, Now);

        Assert.Equal(StatusCodes.Status200OK, StatusOf(result));
        await cancellations.Received(1).Cancel(1, AdminId, Now);
    }
}