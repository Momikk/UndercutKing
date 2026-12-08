// Minimal public-network fixtures for the isolated MarketPrices regression.
// The plugin Release build compiles against the real API 15 interfaces.
namespace Dalamud.Game.Network.Structures;

internal interface IMarketBoardItemListing
{
    uint ItemId { get; }
    ulong RetainerId { get; }
    bool OnMannequin { get; }
    bool IsHq { get; }
    uint PricePerUnit { get; }
}

internal interface IMarketBoardCurrentOfferings
{
    int RequestId { get; }
    IEnumerable<IMarketBoardItemListing> ItemListings { get; }
}
