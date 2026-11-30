// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.
using Demo.Engine.Core.Components.Keyboard;
using Demo.Engine.Core.Components.Keyboard.Internal;
using Demo.Test.Tools;
using Demo.Test.Tools.FunctionalTestFramework;
using TUnit.Assertions.Should;
using TUnit.Assertions.Should.Extensions;

namespace Demo.Engine.Core.UTs.Components.Keyboard;

public sealed class KeyboardCharCacheTests : IDisposable
{
    private readonly KeyboardCache _keyboardCache;
    private readonly KeyboardCharCache _charResponse;
    public KeyboardCharCacheTests()
    {
        _keyboardCache = new KeyboardCache();
        _charResponse = new KeyboardCharCache(_keyboardCache);
    }

    [Test]
    [UnitTest]
    public async ValueTask ReadChars_StateUnderTest_ExpectedBehavior(CancellationToken cancellationToken = default) => await this.TestAsync(
        arrange: static (@this)
            => @this._keyboardCache.SetupKeyboardCache(
                ['a', 'l', 'a', ' ', 'm', 'a', ' ', 'k', 'o', 't', 'a']),
        act: static (@this)
            => @this._charResponse.ReadCache(),
        assert: async static (@this, actData, ct)
            => await actData.Should().BeEqualTo("ala ma kota"),
        cancellationToken: cancellationToken);

    [Test]
    [UnitTest]
    public async ValueTask ReadChars_Dequeues_Properly(CancellationToken cancellationToken = default) => await this.TestAsync(
        arrange: static (@this)
            => @this._keyboardCache.SetupKeyboardCache(
                ['a', 'b', 'c']),
        act: static (@this) => (
            response1: @this._charResponse.ReadCache(),
            response2: @this._charResponse.ReadCache()),
        assert: async static (@this, actData, ct) =>
        {
            await actData.response1.Should().BeEqualTo("abc");
            await actData.response2.Should().BeEmpty();
        },
        cancellationToken: cancellationToken);

    [Test]
    [UnitTest]
    public async ValueTask ReadChars_From_Multiple_Handlers(CancellationToken cancellationToken = default) => await this.TestAsync(
        arrange: static (testData) => (
            charResponse1: new KeyboardCharCache(testData._keyboardCache),
            charResponse2: new KeyboardCharCache(testData._keyboardCache)),
        act: static (@this, arrangeData) =>
        {
            @this._keyboardCache.SetupKeyboardCache(
                ['a', 'b', 'c']);
            return arrangeData;
        },
        assert: async static (@this, actData, ct) =>
        {
            await @this._charResponse.ReadCache().Should().BeEqualTo("abc");
            await actData.charResponse1.ReadCache().Should().BeEqualTo("abc");
            await actData.charResponse2.ReadCache().Should().BeEqualTo("abc");
        },
        cancellationToken: cancellationToken);

    [Test]
    [UnitTest]
    public async ValueTask ReadChars_Multiple_Handlers_Mixed_Reads(CancellationToken cancellationToken = default) => await this.TestAsync(
        arrange: static (testData) => (
            charResponse1: new KeyboardCharCache(testData._keyboardCache),
            charResponse2: new KeyboardCharCache(testData._keyboardCache)),
        act: static (@this, arrangeData) =>
        {
            @this._keyboardCache.Char('a');
            var charResponse1Read1 = arrangeData.charResponse1.ReadCache();
            @this._keyboardCache.Char('b');
            var charResponse2Read1 = arrangeData.charResponse2.ReadCache();
            @this._keyboardCache.Char('c');
            var charResponse3Read1 = @this._charResponse.ReadCache();
            var charResponse1Read2 = arrangeData.charResponse1.ReadCache();
            var charResponse2Read2 = arrangeData.charResponse2.ReadCache();
            var charResponse3Read2 = @this._charResponse.ReadCache();

            return (
                charResponse1Read1,
                charResponse2Read1,
                charResponse3Read1,
                charResponse1Read2,
                charResponse2Read2,
                charResponse3Read2);
        },
        assert: async static (@this, actData, ct) =>
        {
            await actData.charResponse1Read1.Should().BeEqualTo("a");
            await actData.charResponse2Read1.Should().BeEqualTo("ab");
            await actData.charResponse3Read1.Should().BeEqualTo("abc");
            await actData.charResponse1Read2.Should().BeEqualTo("bc");
            await actData.charResponse2Read2.Should().BeEqualTo("c");
            await actData.charResponse3Read2.Should().BeEqualTo(string.Empty);
        },
        cancellationToken: cancellationToken);

    public void Dispose()
        => _charResponse.Dispose();
}

static file class KeyboardCharCacheTestsExtensions
{
    public static void SetupKeyboardCache(
        this KeyboardCache keyboardCache,
        ReadOnlySpan<char> chars)
    {
        foreach (var ch in chars)
        {
            keyboardCache.Char(ch);
        }
    }
}