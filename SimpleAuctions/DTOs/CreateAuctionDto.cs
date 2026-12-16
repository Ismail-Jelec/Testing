namespace SimpleAuctions.DTOs;

public record CreateAuctionDto(string Name, DateTimeOffset EndTime, string? Category = null,
    string? Description = null, decimal StartPrice = 0);
