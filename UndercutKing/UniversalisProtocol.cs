using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;

namespace UndercutKing;

public static class UniversalisProtocol
{
    public static byte[] Subscribe(uint world, string change) => new BsonDocument
    {
        { "event", "subscribe" }, { "channel", $"listings/{change}{{world={world}}}" },
    }.ToBson();

    public static (uint World, uint Item)? ReadChange(byte[] bytes)
    {
        var message = BsonSerializer.Deserialize<BsonDocument>(bytes);
        if (!message.TryGetValue("event", out var kind) || !kind.IsString || kind.AsString is not ("listings/add" or "listings/remove")) return null;
        if (!message.TryGetValue("world", out var world) || !message.TryGetValue("item", out var item)) return null;
        var w = world.ToInt64(); var i = item.ToInt64();
        return w is > 0 and <= uint.MaxValue && i is > 0 and <= uint.MaxValue ? ((uint)w, (uint)i) : null;
    }

    public static MarketQuote ParseQuote(JsonElement root, uint item, IReadOnlySet<string> owners, DateTimeOffset now)
    {
        if (!root.TryGetProperty("itemID", out var id) || id.GetUInt32() != item || !root.TryGetProperty("listings", out var listings) || listings.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException("市场响应缺少完整物品数据");
        uint? nq = null, hq = null;
        foreach (var listing in listings.EnumerateArray())
        {
            if (listing.TryGetProperty("onMannequin", out var mannequin) && mannequin.ValueKind == JsonValueKind.True) continue;
            if (listing.TryGetProperty("retainerName", out var name) && owners.Contains(name.GetString() ?? "")) continue;
            if (!listing.TryGetProperty("pricePerUnit", out var unitPrice) || !listing.TryGetProperty("hq", out var quality))
                throw new InvalidDataException("市场挂牌缺少价格或品质");
            var price = unitPrice.GetUInt32();
            if (price == 0) continue;
            if (quality.GetBoolean()) hq = hq == null ? price : Math.Min(hq.Value, price);
            else nq = nq == null ? price : Math.Min(nq.Value, price);
        }
        var uploaded = root.TryGetProperty("lastUploadTime", out var time) ? DateTimeOffset.FromUnixTimeMilliseconds(time.GetInt64()) : DateTimeOffset.MinValue;
        if (uploaded > now.AddMinutes(5)) throw new InvalidDataException("市场数据时间异常");
        return new(nq, hq, uploaded, "Universalis", listings.GetArrayLength() < 100);
    }

    internal sealed record BatchQuotes(IReadOnlyList<(uint Item, MarketQuote Quote)> Received,
        uint[] RetryItems, uint[] UnresolvedItems);

    internal static BatchQuotes ParseBatch(JsonElement root, uint[] items, IReadOnlySet<string> owners, DateTimeOffset now)
    {
        if (root.ValueKind != JsonValueKind.Object) throw new InvalidDataException("市场响应格式异常");
        var unresolved = new HashSet<uint>();
        if (root.TryGetProperty("unresolvedItems", out var unresolvedItems) && unresolvedItems.ValueKind == JsonValueKind.Array)
            foreach (var value in unresolvedItems.EnumerateArray())
                if (value.ValueKind == JsonValueKind.Number && value.TryGetUInt32(out var id)) unresolved.Add(id);

        var received = new List<(uint, MarketQuote)>();
        var failed = new List<uint>();
        var notResolved = new List<uint>();
        var multiple = root.TryGetProperty("items", out var values);
        foreach (var item in items)
        {
            try
            {
                var value = root;
                if (multiple)
                {
                    if (values.ValueKind != JsonValueKind.Object || !values.TryGetProperty(item.ToString(), out value))
                        throw new InvalidDataException("批量响应缺少物品");
                }
                else if (items.Length > 1) throw new InvalidDataException("批量响应缺少物品");
                received.Add((item, ParseQuote(value, item, owners, now)));
            }
            catch (Exception ex) when (ex is InvalidDataException or JsonException or InvalidOperationException
                or FormatException or OverflowException or ArgumentOutOfRangeException)
            {
                // Explicitly unresolved IDs may be unsupported; don't repeatedly query them.
                if (unresolved.Contains(item)) notResolved.Add(item);
                else failed.Add(item);
            }
        }
        return new(received, failed.ToArray(), notResolved.ToArray());
    }
}
