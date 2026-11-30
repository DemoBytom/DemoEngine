// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using Demo.Engine.Core.Components.Keyboard;
using Demo.Engine.Core.Interfaces.Components;
using Demo.Engine.Core.Platform;
using Demo.Test.Tools;
using Demo.Test.Tools.FunctionalTestFramework;
using TUnit.Assertions.Should;
using TUnit.Assertions.Should.Extensions;

namespace Demo.Engine.Core.UTs.Components.Keyboard;

public class KeyboardHandleTests
{
    private readonly Mock<IKeyboardCache> _mockKeyboardCache;
    private readonly Memory<bool> _keyboardCache;

    public KeyboardHandleTests()
    {
        _mockKeyboardCache = IKeyboardCache.Mock(MockBehavior.Strict);
        _keyboardCache = Enumerable.Repeat(false, 256).ToArray().AsMemory();
        _ = _mockKeyboardCache.KeysPressed.Returns(_keyboardCache);
    }

    private KeyboardHandle CreateKeyboardHandle()
        => new(_mockKeyboardCache.Object);

    [Test]
    [UnitTest]
    public async Task GetKeyPressed_Only_One_Pressed()
    {
        const VirtualKeys TESTKEY = VirtualKeys.Q;
        await this.TestAsync(
            arrange: static @this =>
            {
                var keyboardHandle = @this.CreateKeyboardHandle();

                @this._keyboardCache.Span[(char)TESTKEY] = true;

                return keyboardHandle;
            },
            act: async static (@this, keyboardHandle, ct) =>
            {
                foreach (var key in Enum.GetValues<VirtualKeys>().Cast<VirtualKeys>())
                {
                    var result = keyboardHandle.GetKeyPressed(key);
                    await result.Should().BeEqualTo(key == TESTKEY, $"{key} is {result}");
                }
            },
            assert: static @this
                => @this._mockKeyboardCache.KeysPressed.WasCalled(Times.Exactly(189)));
    }

    [Test]
    [UnitTest]
    public async Task GetKeyPressed_Multiple_Keys_Pressed()
        => await this.TestAsync(
        arrange: static @this =>
        {
            var keyboardHandle = @this.CreateKeyboardHandle();
            var testKeys = new[]
            {
                VirtualKeys.Q,
                VirtualKeys.W,
                VirtualKeys.ShiftKey
            };
            foreach (var key in testKeys)
            {
                @this._keyboardCache.Span[(char)key] = true;
            }

            return (
                keyboardHandle,
                testKeys);
        },
        act: async static (@this, arrangeData, ct) =>
        {
            var (keyboardHandle, testKeys) = arrangeData;
            foreach (var key in Enum.GetValues<VirtualKeys>().Cast<VirtualKeys>())
            {
                var result = keyboardHandle.GetKeyPressed(key);
                await result.Should().BeEqualTo(testKeys.Contains(key), $"{key} is {result}");
            }
        },
        assert: static @this
            => @this._mockKeyboardCache.KeysPressed.WasCalled(Times.Exactly(189)));
}