using SimpleAuctions.DTOs;
using SimpleAuctions.Models;
using SimpleAuctions.Repositories;
using SimpleAuctions.Rules;

namespace SimpleAuctions.Endpoints;

public static class AuctionEndpoints
{
    public static void MapAuctionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auctions");
        group.MapGet("", ListAuctionsAsync);
        group.MapGet("/{id:int}", GetAuctionByIdAsync);
        group.MapPost("", async (CreateAuctionDto data, HttpContext context, IAuctionRepository repository) =>
        {
            int? sellerId = context.Session.GetInt32("UserId");
            if (sellerId is null) return Results.Unauthorized();
            if (string.IsNullOrWhiteSpace(data.Name) || data.Name.Trim().Length > 200
                || data.EndTime <= DateTimeOffset.UtcNow || data.EndTime.Year < 1000)
                return Results.BadRequest(new { message = "Name (1–200 characters) and a future endTime are required." });
            var category = string.IsNullOrWhiteSpace(data.Category) ? "Övrigt" : data.Category.Trim();
            if (category.Length > 50)
                return Results.BadRequest(new { message = "Category can be at most 50 characters." });
            var description = data.Description?.Trim() ?? "";
            if (description.Length > 1000)
                return Results.BadRequest(new { message = "Description can be at most 1000 characters." });
            if (data.StartPrice < 0 || data.StartPrice > 9_999_999_999.99m)
                return Results.BadRequest(new { message = "startPrice must be 0 or more." });
            var auction = await repository.Create(data.Name.Trim(), data.EndTime, sellerId.Value, category,
                description, data.StartPrice);
            return Results.Created($"/api/auctions/{auction.Id}", auction);
        });

        // S1: auktioner som den inloggade användaren säljer.
        app.MapGet("/api/users/me/auctions", (HttpContext context, IAuctionRepository auctions, IBidRepository bids) =>
            GetMyAuctionsAsync(context.Session.GetInt32("UserId"), auctions, bids));
    }

    // Utbruten till en namngiven metod så att den kan enhetstestas med mockade repositories.
    public static async Task<IResult> GetMyAuctionsAsync(int? userId, IAuctionRepository auctions, IBidRepository bids)
    {
        if (userId is null) return Results.Unauthorized();

        var myAuctions = await auctions.GetBySeller(userId.Value);
        List<Bid> allBids = [];
        foreach (var auction in myAuctions)
            allBids.AddRange(await bids.GetByAuction(auction.Id));

        return Results.Ok(MyAuctions.Summarize(userId.Value, myAuctions, allBids, DateTimeOffset.UtcNow));
    }

    // Utbruten till en namngiven metod så att den kan enhetstestas med mockade repositories.
    public static async Task<IResult> GetAuctionByIdAsync(int id, IAuctionRepository auctions, IBidRepository bids)
    {
        var auction = await auctions.GetById(id);
        if (auction is null) return Results.NotFound();
        var history = await bids.GetByAuction(id);
        bool ended = DateTimeOffset.UtcNow >= auction.EndTime;
        var highest = history.FirstOrDefault();
        return Results.Ok(new
        {
            auction.Id, auction.Name, auction.EndTime, auction.SellerId,
            ended, currentPrice = highest?.Amount,
            winnerId = ended ? highest?.BuyerId : null,
            bids = history
        });
    }
        // GET /api/auctions?status=active|ended
    // Utan status visas pågående auktioner. Okänd status ger 400.
    public static async Task<IResult> ListAuctionsAsync(string? status, IAuctionRepository repository, string? category = null)
    {
        var auctions = AuctionListing.ByStatus(await repository.GetAll(), status, DateTimeOffset.UtcNow);
        if (auctions is null)
            return Results.BadRequest(new { message = "status must be 'active' or 'ended'." });
        return Results.Ok(AuctionListing.ByCategory(auctions, category));
    }
}
