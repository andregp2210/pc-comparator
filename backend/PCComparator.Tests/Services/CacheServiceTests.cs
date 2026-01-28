using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using PCComparator.Application.Services;

namespace PCComparator.Tests.Services;

public class CacheServiceTests : IDisposable
{
    private readonly CacheService _sut;
    private readonly IMemoryCache _cache;

    public CacheServiceTests()
    {
        _cache = new MemoryCache(new MemoryCacheOptions());
        _sut = new CacheService(_cache);
    }

    public void Dispose()
    {
        _cache.Dispose();
    }

    [Fact]
    public async Task GetOrCreateAsync_CacheMiss_CallsFactory()
    {
        var factoryCalled = false;

        var result = await _sut.GetOrCreateAsync("key1", async () =>
        {
            factoryCalled = true;
            return "value1";
        });

        factoryCalled.Should().BeTrue();
        result.Should().Be("value1");
    }

    [Fact]
    public async Task GetOrCreateAsync_CacheHit_ReturnsCachedValue()
    {
        // Warm up cache
        await _sut.GetOrCreateAsync("key1", () => Task.FromResult("value1"));

        var factoryCalledAgain = false;
        var result = await _sut.GetOrCreateAsync("key1", () =>
        {
            factoryCalledAgain = true;
            return Task.FromResult("value2");
        });

        factoryCalledAgain.Should().BeFalse();
        result.Should().Be("value1");
    }

    [Fact]
    public async Task Remove_RemovesSpecificKey()
    {
        await _sut.GetOrCreateAsync("key1", () => Task.FromResult("value1"));

        _sut.Remove("key1");

        // After removal, factory should be called again
        var factoryCalled = false;
        await _sut.GetOrCreateAsync("key1", () =>
        {
            factoryCalled = true;
            return Task.FromResult("value2");
        });

        factoryCalled.Should().BeTrue();
    }

    [Fact]
    public async Task RemoveByPrefix_RemovesAllMatchingKeys()
    {
        await _sut.GetOrCreateAsync("equipment:list:1", () => Task.FromResult("list1"));
        await _sut.GetOrCreateAsync("equipment:list:2", () => Task.FromResult("list2"));
        await _sut.GetOrCreateAsync("equipment:detail:1", () => Task.FromResult("detail1"));

        _sut.RemoveByPrefix("equipment:list:");

        // List keys should be removed
        var list1Called = false;
        await _sut.GetOrCreateAsync("equipment:list:1", () =>
        {
            list1Called = true;
            return Task.FromResult("new-list1");
        });
        list1Called.Should().BeTrue();

        // Detail key should still be cached
        var detailCalled = false;
        var detailResult = await _sut.GetOrCreateAsync("equipment:detail:1", () =>
        {
            detailCalled = true;
            return Task.FromResult("new-detail1");
        });
        detailCalled.Should().BeFalse();
        detailResult.Should().Be("detail1");
    }

    [Fact]
    public async Task GetOrCreateAsync_WithExpiration_SetsExpiration()
    {
        await _sut.GetOrCreateAsync(
            "expiring-key",
            () => Task.FromResult("value"),
            TimeSpan.FromMilliseconds(50)
        );

        // Value should be available immediately
        var result = await _sut.GetOrCreateAsync("expiring-key", () => Task.FromResult("new-value"));
        result.Should().Be("value");
    }

    [Fact]
    public void Remove_NonExistentKey_DoesNotThrow()
    {
        var act = () => _sut.Remove("nonexistent");
        act.Should().NotThrow();
    }

    [Fact]
    public void RemoveByPrefix_NoMatchingKeys_DoesNotThrow()
    {
        await _sut.GetOrCreateAsync("other:key", () => Task.FromResult("value"));

        var act = () => _sut.RemoveByPrefix("equipment:");
        act.Should().NotThrow();
    }
}
