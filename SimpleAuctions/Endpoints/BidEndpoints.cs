using SimpleAuctions.DTOs;
using SimpleAuctions.Models;
using SimpleAuctions.Repositories;
using SimpleAuctions.Rules;

namespace SimpleAuctions.Endpoints;

public static class BidEndpoints
{
    public static void MapBidEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auctions/{id:int}/bids");
        group.MapGet("", async (int id, IAuctionRepository auctions, IBidRepository bids) =>
        {
            if (await auctions.GetById(id) is null) return Results.NotFound();
            return Results.Ok(await bids.GetByAuction(id));
        });
        group.MapPost("", async (int id, CreateBidDto data, HttpContext context, IBidRepository repository) =>
        {
            int? buyerId = context.Session.GetInt32("UserId");
            if (buyerId is null) return Results.Unauthorized();
            var result = await repository.Create(id, data.Amount, buyerId.Value);
            if (!result.Found) return Results.NotFound();
            if (result.Error is not null) return Results.BadRequest(new { message = result.Error });
            return Results.Created($"/api/auctions/{id}/bids", result.Bid);
        });

        // M1: auktioner som den inloggade användaren har budat på.
        app.MapGet("/api/users/me/bids", (HttpContext context, IAuctionRepository auctions, IBidRepository bids) =>
            GetMyBidsAsync(context.Session.GetInt32("UserId"), auctions, bids));
    }

    // Utbruten till en namngiven metod så att den kan enhetstestas med mockade repositories.
    public static async Task<IResult> GetMyBidsAsync(int? userId, IAuctionRepository auctions, IBidRepository bids)
    {
        if (userId is null) return Results.Unauthorized();

        var myBids = await bids.GetByBuyer(userId.Value);
        List<Auction> myAuctions = [];
        List<Bid> allBids = [];
        foreach (int auctionId in myBids.Select(bid => bid.AuctionId).Distinct())
        {
            var auction = await auctions.GetById(auctionId);
            if (auction is null) continue;
            myAuctions.Add(auction);
            allBids.AddRange(await bids.GetByAuction(auctionId));
        }

        return Results.Ok(MyBids.Summarize(userId.Value, myAuctions, allBids, DateTimeOffset.UtcNow));
    }
}
