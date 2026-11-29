// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.
using Demo.Engine.Core.Components.Keyboard;
using Demo.Engine.Core.Components.Keyboard.Internal;
using Demo.Engine.Core.UTs.FunctionalTestFramework;
using Shouldly;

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
    public void ReadChars_StateUnderTest_ExpectedBehavior() => this.Test(
        arrange: static (@this)
            => @this._keyboardCache.SetupKeyboardCache(
                ['a', 'l', 'a', ' ', 'm', 'a', ' ', 'k', 'o', 't', 'a']),
        act: static (@this)
            => @this._charResponse.ReadCache(),
        assert: static (@this, actData)
            => actData.ShouldBe("ala ma kota"));

    [Test]
    public void ReadChars_Dequeues_Properly() => this.Test(
        arrange: static (@this)
            => @this._keyboardCache.SetupKeyboardCache(
                ['a', 'b', 'c']),
        act: static (@this) => (
            response1: @this._charResponse.ReadCache(),
            response2: @this._charResponse.ReadCache()),
        assert: static (@this, actData) =>
        {
            actData.response1.ShouldBe("abc");
            actData.response2.ShouldBeEmpty();
        });

    [Test]
    public void ReadChars_From_Multiple_Handlers() => this.Test(
        arrange: static (testData) => (
            charResponse1: new KeyboardCharCache(testData._keyboardCache),
            charResponse2: new KeyboardCharCache(testData._keyboardCache)),
        act: static (@this, arrangeData) =>
        {
            @this._keyboardCache.SetupKeyboardCache(
                ['a', 'b', 'c']);
            return arrangeData;
        },
        assert: static (@this, actData) =>
        {
            @this._charResponse.ReadCache().ShouldBe("abc");
            actData.charResponse1.ReadCache().ShouldBe("abc");
            actData.charResponse2.ReadCache().ShouldBe("abc");
        });

    [Test]
    public void ReadChars_Multiple_Handlers_Mixed_Reads() => this.Test(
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
        assert: static (@this, actData) =>
        {
            actData.charResponse1Read1.ShouldBe("a");
            actData.charResponse2Read1.ShouldBe("ab");
            actData.charResponse3Read1.ShouldBe("abc");
            actData.charResponse1Read2.ShouldBe("bc");
            actData.charResponse2Read2.ShouldBe("c");
            actData.charResponse3Read2.ShouldBeEmpty();
        });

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