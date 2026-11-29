// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using Demo.Engine.Core.Components.Keyboard;
using Demo.Engine.Core.Interfaces.Components;
using Demo.Engine.Core.Platform;
using Demo.Engine.Core.UTs.FunctionalTestFramework;
using NSubstitute;
using Shouldly;

namespace Demo.Engine.Core.UTs.Components.Keyboard;

public class KeyboardHandleTests
{
    private readonly IKeyboardCache _mockKeyboardCache;
    private readonly Memory<bool> _keyboardCache;

    public KeyboardHandleTests()
    {
        _mockKeyboardCache = Substitute.For<IKeyboardCache>();
        _keyboardCache = Enumerable.Repeat(false, 256).ToArray().AsMemory();
        _ = _mockKeyboardCache.KeysPressed.Returns(_keyboardCache);
    }

    private KeyboardHandle CreateKeyboardHandle()
        => new(_mockKeyboardCache);

    [Test]
    public void GetKeyPressed_Only_One_Pressed()
    {
        const VirtualKeys TESTKEY = VirtualKeys.Q;
        this.Test(
            arrange: static @this =>
            {
                var keyboardHandle = @this.CreateKeyboardHandle();

                @this._keyboardCache.Span[(char)TESTKEY] = true;

                return keyboardHandle;
            },
            act: static (@this, keyboardHandle) =>
            {
                foreach (var key in Enum.GetValues<VirtualKeys>().Cast<VirtualKeys>())
                {
                    var result = keyboardHandle.GetKeyPressed(key);
                    result.ShouldBe(key == TESTKEY, $"{key} is {result}");
                }
            },
            assert: static @this
                => _ = @this._mockKeyboardCache.Received().KeysPressed);
    }

    [Test]
    public void GetKeyPressed_Multiple_Keys_Pressed() => this.Test(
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
        act: static (@this, arrangeData) =>
        {
            var (keyboardHandle, testKeys) = arrangeData;
            foreach (var key in Enum.GetValues<VirtualKeys>().Cast<VirtualKeys>())
            {
                var result = keyboardHandle.GetKeyPressed(key);
                result.ShouldBe(testKeys.Contains(key), $"{key} is {result}");
            }
        },
        assert: static @this
            => _ = @this._mockKeyboardCache.Received().KeysPressed);
}