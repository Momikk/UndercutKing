using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;
using Dalamud.Game.Network.Structures;
using UndercutKing;

internal static class UniversalisCompatibilityRegression
{
    internal static async Task RunAsync()
    {
        var checks = 0;
        void Check(bool condition, string name) { checks++; if (!condition) throw new Exception(name); }
        var now = DateTimeOffset.UtcNow;
        MarketQuote Parse(params object[] listings)
        {
            using var document = JsonDocument.Parse(JsonSerializer.Serialize(Item(100, listings, now)));
            return UniversalisProtocol.ParseQuote(document.RootElement, 100, new HashSet<string> { "Own" }, now);
        }
        object Listing(uint price, object? mannequin, string name = "Other", bool hq = false) =>
            new { pricePerUnit = price, onMannequin = mannequin, retainerName = name, hq };
        var quote = Parse(Listing(1, true), Listing(2, false, "Own"), Listing(900, false), Listing(800, null, hq: true));
        Check(quote.Nq == 900 && quote.Hq == 800 && quote.Complete, "REST excludes mannequin and own listings, retaining nullable mannequin flags");
        Check(Parse(new { pricePerUnit = 700, retainerName = "Other", hq = false }).Lowest == 700,
            "Legacy listings without onMannequin remain eligible");
        Check(Parse(Listing(600, "true")).Lowest == 600, "Only boolean true excludes a REST mannequin listing");
        Check(Parse().Lowest == null && Parse().Complete, "Real empty REST markets remain complete");
        Check(Parse(Enumerable.Repeat(Listing(1, true), 100).ToArray()) is { Lowest: null, Complete: false },
            "The raw 100-listing boundary remains incomplete after filtering");
        Check(Parse(Enumerable.Repeat(Listing(1, true), 99).ToArray()) is { Lowest: null, Complete: true },
            "A complete mannequin-only response has no competing price");
        Check(quote.ObservedAt.ToUnixTimeMilliseconds() == now.ToUnixTimeMilliseconds(), "Upload timestamp remains in milliseconds");
        using (var malformed = JsonDocument.Parse(JsonSerializer.Serialize(new
        {
            items = new Dictionary<string, object>
            {
                ["1"] = Item(1, [new { pricePerUnit = 900, hq = false }], now),
                ["2"] = Item(2, [new { pricePerUnit = 1 }], now),
                ["3"] = Item(3, [new { hq = false }], now),
                ["4"] = new { itemID = 4, listings = "broken" },
            },
        })))
        {
            var batch = UniversalisProtocol.ParseBatch(malformed.RootElement, [1, 2, 3, 4], new HashSet<string>(), now);
            Check(batch.Received.Single().Item == 1 && batch.RetryItems.SequenceEqual(new uint[] { 2, 3, 4 }),
                "Missing price, missing quality and malformed arrays cannot discard another item's valid quote");
        }

        using (var prices = new MarketPrices())
        {
            prices.SetOwners([10], ["Own"]);
            prices.Begin(0, 4, 1, 100);
            prices.Receive(new Page(7, [new Offering(100, 20, true, false, 1), new Offering(100, 10, false, false, 2)]));
            Check(prices.Get(1, 100) == null, "A partial game response never publishes a filtered empty quote");
            prices.Receive(new Page(7, [new Offering(100, 21, false, false, 900), new Offering(100, 22, false, true, 800)]));
            Check(prices.Get(1, 100) is { Nq: 900, Hq: 800, Complete: true }, "Game quotes exclude mannequin and owned retainers after all pages arrive");
            prices.Begin(0, 100, 1, 101);
            prices.Receive(new Page(8, Enumerable.Range(0, 100).Select(_ => new Offering(101, 20, true, false, 1))));
            Check(prices.Get(1, 101) is { Lowest: null, Complete: false }, "Game truncation uses raw count, not surviving competitors");
            prices.Begin(0, 0, 1, 102);
            Check(prices.Get(1, 102) is { Lowest: null, Complete: true }, "Successful empty game market is distinct from a partial response");
        }

        var old = new MarketQuote(123, null, now.AddHours(-1), "old");
        var cache = new ConcurrentDictionary<(uint, uint), MarketQuote>(Enumerable.Range(1, 5)
            .Select(i => new KeyValuePair<(uint, uint), MarketQuote>((1, (uint)i), old)));
        var writes = new ConcurrentDictionary<uint, int>();
        var handler = new PartialHandler();
        using var client = new UniversalisClient((w, i) => cache.GetValueOrDefault((w, i)), (w, i, q) =>
        {
            cache.AddOrUpdate((w, i), q, (_, prior) => q.ObservedAt >= prior.ObservedAt ? q : prior);
            writes.AddOrUpdate(i, 1, (_, count) => count + 1);
        }, new HttpClient(handler), startFeed: false);
        client.Watch(Enumerable.Range(1, 5).Select(i => (1u, (uint)i)), [], false);
        for (uint i = 1; i <= 5; i++) client.Queue(1, i, true, 15);
        var deadline = DateTimeOffset.UtcNow.AddSeconds(12);
        while (!writes.ContainsKey(5) && DateTimeOffset.UtcNow < deadline) await Task.Delay(100);
        Check(cache[(1, 1)].Lowest == 900 && cache[(1, 5)] is { Lowest: null, Complete: true },
            "HTTP 200 partial batches publish valid and genuine empty items immediately");
        Check(ReferenceEquals(cache[(1, 2)], old) && ReferenceEquals(cache[(1, 3)], old) && ReferenceEquals(cache[(1, 4)], old),
            "Unresolved, malformed and missing items retain their cached quote");
        Check(client.LastError.Contains("部分") && client.Status.Contains("暂停"), "Partial failures retain existing global backoff");
        deadline = DateTimeOffset.UtcNow.AddSeconds(38);
        while (!writes.ContainsKey(4) && DateTimeOffset.UtcNow < deadline) await Task.Delay(100);
        Check(handler.Requests.Count == 2 && handler.Requests.Last().Ids.Order().SequenceEqual(new uint[] { 3, 4 }),
            "Only missing or malformed items retry; explicit unresolved and successful items are not repeated");
        Check(handler.Requests.Last().At - handler.Requests.First().At >= TimeSpan.FromSeconds(29), "Partial failure retries obey the existing failure delay");
        Check(writes[1] == 1 && writes[5] == 1 && !writes.ContainsKey(2) && cache[(1, 4)].Lowest == 900,
            "Retry success preserves earlier valid results and unresolved cache");

        using var single = JsonDocument.Parse(JsonSerializer.Serialize(new { items = new Dictionary<string, object> { ["100"] = Item(100, [], now) } }));
        Check(UniversalisProtocol.ParseBatch(single.RootElement, [100], new HashSet<string>(), now).Received.Count == 1,
            "A single requested item also accepts a wrapped partial-batch shape");
        Console.WriteLine($"PASS: {checks} mannequin quote filtering and partial Universalis batch scenarios");
    }

    private static object Item(uint id, object[] listings, DateTimeOffset now) =>
        new { itemID = id, lastUploadTime = now.ToUnixTimeMilliseconds(), listings };

    private sealed record Offering(uint ItemId, ulong RetainerId, bool OnMannequin, bool IsHq, uint PricePerUnit) : IMarketBoardItemListing;
    private sealed record Page(int RequestId, IEnumerable<IMarketBoardItemListing> ItemListings) : IMarketBoardCurrentOfferings;

    private sealed class PartialHandler : HttpMessageHandler
    {
        internal ConcurrentQueue<(DateTimeOffset At, uint[] Ids)> Requests { get; } = new();
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var ids = request.RequestUri!.AbsolutePath.Split('/')[^1].Split(',').Select(uint.Parse).ToArray();
            Requests.Enqueue((DateTimeOffset.UtcNow, ids));
            object Valid(uint id, bool empty = false) => Item(id, empty ? [] : [new { pricePerUnit = 900, hq = false }], DateTimeOffset.UtcNow);
            object payload = Requests.Count == 1
                ? new { items = new Dictionary<string, object> { ["1"] = Valid(1), ["3"] = Item(3, [new { pricePerUnit = 1 }], DateTimeOffset.UtcNow), ["5"] = Valid(5, true) }, unresolvedItems = new uint[] { 2 } }
                : new { items = ids.ToDictionary(i => i.ToString(), i => Valid(i)) };
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(JsonSerializer.Serialize(payload)) });
        }
    }
}
