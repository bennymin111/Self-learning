using FluentAssertions;
using Moq;
using Oms.Infrastructure.Caching;
using StackExchange.Redis;

namespace Oms.Infrastructure.Tests.Caching;

public class RedisCacheServiceTests
{
    private readonly Mock<IConnectionMultiplexer> _redisMock = new();
    private readonly Mock<IDatabase> _dbMock = new();
    private readonly RedisCacheService _sut;

    public RedisCacheServiceTests()
    {
        _redisMock
            .Setup(r => r.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
            .Returns(_dbMock.Object);

        _sut = new RedisCacheService(_redisMock.Object);
    }

    [Fact]
    public async Task GetAsync_WhenKeyExists_ReturnsValue()
    {
        // Arrange — simulate a cache hit with a JSON-serialized string value
        var key = "test:key";
        var jsonValue = """{"name":"Widget","price":99.99}""";

        _dbMock
            .Setup(db => db.StringGetAsync(key, It.IsAny<CommandFlags>()))
            .ReturnsAsync(new RedisValue(jsonValue));

        // Act
        var result = await _sut.GetAsync<TestCacheItem>(key);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Widget");
        result.Price.Should().Be(99.99m);
    }

    [Fact]
    public async Task GetAsync_WhenKeyDoesNotExist_ReturnsDefault()
    {
        // Arrange — simulate a cache miss
        var key = "missing:key";

        _dbMock
            .Setup(db => db.StringGetAsync(key, It.IsAny<CommandFlags>()))
            .ReturnsAsync(RedisValue.Null);

        // Act
        var result = await _sut.GetAsync<TestCacheItem>(key);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task SetAsync_CallsStringSetAsync()
    {
        // Arrange
        var key = "test:set";
        var value = new TestCacheItem { Name = "Gadget", Price = 49.99m };
        var expiry = TimeSpan.FromMinutes(10);

        _dbMock
            .Setup(db => db.StringSetAsync(
                key,
                It.IsAny<RedisValue>(),
                expiry,
                It.IsAny<bool>(),
                It.IsAny<When>(),
                It.IsAny<CommandFlags>()))
            .ReturnsAsync(true);

        // Act
        await _sut.SetAsync(key, value, expiry);

        // Assert — verify StringSetAsync was called with the correct key and expiry
        _dbMock.Verify(
            db => db.StringSetAsync(
                key,
                It.Is<RedisValue>(v => v.ToString().Contains("Gadget")),
                expiry,
                It.IsAny<bool>(),
                It.IsAny<When>(),
                It.IsAny<CommandFlags>()),
            Times.Once,
            "StringSetAsync should be called with the serialized value and correct expiry.");
    }

    [Fact]
    public async Task RemoveAsync_CallsKeyDeleteAsync()
    {
        // Arrange
        var key = "test:remove";

        _dbMock
            .Setup(db => db.KeyDeleteAsync(key, It.IsAny<CommandFlags>()))
            .ReturnsAsync(true);

        // Act
        await _sut.RemoveAsync(key);

        // Assert
        _dbMock.Verify(
            db => db.KeyDeleteAsync(key, It.IsAny<CommandFlags>()),
            Times.Once);
    }

    [Fact]
    public async Task ExistsAsync_WhenKeyExists_ReturnsTrue()
    {
        // Arrange
        var key = "test:exists";

        _dbMock
            .Setup(db => db.KeyExistsAsync(key, It.IsAny<CommandFlags>()))
            .ReturnsAsync(true);

        // Act
        var result = await _sut.ExistsAsync(key);

        // Assert
        result.Should().BeTrue();
    }

    // Simple POCO used for serialization/deserialization testing
    private class TestCacheItem
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
