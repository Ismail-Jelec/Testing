using SimpleAuctions.Repositories;
using SimpleAuctions.Rules;

namespace SimpleAuctions.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this WebApplication app)
    {
        // R6: POST /api/auctions/{id}/cancel. Inloggad användare tas från sessionen, tiden sätts av servern.
        app.MapPost("/api/auctions/{id:int}/cancel",
            (int id, HttpContext context, IAuctionRepository auctions, ICancellationRepository cancellations) =>
                CancelAuctionAsync(id, context.Session.GetInt32("UserId"), auctions, cancellations,
                    DateTimeOffset.UtcNow));
    }

    // Regel R6: admin avbryter en pågående auktion.
    // Utbruten till en namngiven metod så att den kan enhetstestas med mockade repositories.
    public static async Task<IResult> CancelAuctionAsync(int id, int? userId, IAuctionRepository auctions,
        ICancellationRepository cancellations, DateTimeOffset now)
    {
        if (userId is null)
            return Results.Unauthorized();

        bool isAdmin = await cancellations.IsAdmin(userId.Value);
        if (!isAdmin)
            return Results.Json(new { message = "Only admins can cancel auctions." },
                statusCode: StatusCodes.Status403Forbidden);

        var auction = await auctions.GetById(id);
        if (auction is null)
            return Results.NotFound();

        if (await cancellations.IsCancelled(id))
            return Results.BadRequest(new { message = "Auction is already cancelled." });

        string? error = AuctionCancellation.Validate(isAdmin, auction, now);
        if (error is not null)
            return Results.BadRequest(new { message = error });

        await cancellations.Cancel(id, userId.Value, now);
        return Results.Ok(new { auctionId = id, cancelledAt = now });
    }
}