// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using Demo.Engine.Core.Features.StaThread;
using Demo.Engine.Platform.Windows;
using Demo.Test.Tools;
using Demo.Test.Tools.FunctionalTestFramework;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TUnit.Assertions.Should;
using TUnit.Assertions.Should.Extensions;

namespace Demo.Engine.UTs;

[DisplayName("WindowsMessagePump")]
public class WindowsMessagePumpTests
{
    [Test]
    [Timeout(10_000)]
    [UnitTest]
    [DisplayName("WindowsMessagePump should invoke the provided callback on a STA thread")]
    public async Task WindowsMessagePumpInvokesOnStaThread(
        CancellationToken timeoutToken) => await this.TestAsync(
            arrange: async static (@this, timeoutToken) =>
            {
                var cts = CancellationTokenSource.CreateLinkedTokenSource(timeoutToken);

                var logger = ILogger<WindowsMessagePump>.Mock(MockBehavior.Loose);
                var hostApplicationLifetime = IHostApplicationLifetime.Mock(MockBehavior.Strict);
                var staThreadReader = new TestStaThreadReader(cts);

                hostApplicationLifetime.ApplicationStopping.Returns(cts.Token);

                var windowsMessagePump = new WindowsMessagePump(
                    logger.Object,
                    hostApplicationLifetime.Object,
                    staThreadReader);

                return (
                    cts,
                    staThreadReader,
                    windowsMessagePump);
            },
            act: async static (
                @this,
                arrangeData,
                timeoutToken) =>
            {
                var (_, staThreadReader, windowsMessagePump) = arrangeData;

                await windowsMessagePump.StartAsync(timeoutToken);
                await windowsMessagePump.ExecuteTask
                    .Should().NotBeNull();

                await windowsMessagePump.ExecuteTask
                    .WaitAsync(timeoutToken);
                await windowsMessagePump.StopAsync(timeoutToken);

                return staThreadReader;
            },
            assert: async static (
                @this,
                staThreadReader,
                timeoutToken) =>
            {
                await staThreadReader.Invoked.Should().BeTrue();
                await staThreadReader.InvokedThreadName.Should().BeEqualTo("Main STA thread");
                await staThreadReader.ApartmentState.Should().BeEqualTo(ApartmentState.STA);
            },
            @finally: async static (
                arrangeData,
                _,
                _) =>
            {
                var (cts, _, windowsMessagePump) = arrangeData;

                windowsMessagePump?.Dispose();
                cts?.Dispose();
            },
            cancellationToken: timeoutToken);

    [Test]
    [Timeout(10_000)]
    [UnitTest]
    [DisplayName("WindowsMessagePump should correctly cancel the STA thread when requested")]
    public async Task WindowsMessagePumpCorrectlyCancels(
        CancellationToken timeoutToken) => await this.TestAsync(
            arrange: async static (@this, timeoutToken) =>
            {
                var cts = CancellationTokenSource.CreateLinkedTokenSource(
                    timeoutToken);

                var logger = ILogger<WindowsMessagePump>.Mock(MockBehavior.Loose);
                var hostApplicationLifetime = IHostApplicationLifetime.Mock(MockBehavior.Strict);
                var staThreadReader = new TestStaThreadReaderWithDelay(cts, TimeSpan.FromSeconds(5));

                hostApplicationLifetime.ApplicationStopping.Returns(cts.Token);
                var windowsMessagePump = new WindowsMessagePump(
                    logger.Object,
                    hostApplicationLifetime.Object,
                    staThreadReader);

                return (cts, staThreadReader, windowsMessagePump);
            },
            act: async static (
                @this,
                arrangeData,
                timeoutToken) =>
            {
                var (cts, staThreadReader, windowsMessagePump) = arrangeData;

                await windowsMessagePump.StartAsync(timeoutToken);
                await windowsMessagePump.ExecuteTask
                        .Should().NotBeNull();

                await Task.WhenAll(
                    windowsMessagePump.ExecuteTask
                        .WaitAsync(timeoutToken),
                    CancelAfterDelyingStarted());
                await windowsMessagePump.StopAsync(timeoutToken);

                async Task CancelAfterDelyingStarted()
                {
                    await staThreadReader.DelyingStarted.WaitAsync(timeoutToken);
                    await cts.CancelAsync();
                }

                return staThreadReader;
            },
            assert: async static (
                @this,
                staThreadReader,
                timeoutToken) =>
            {
                await staThreadReader.Delying.Should().BeTrue();
                await staThreadReader.Cancelled.Should().BeFalse();
                await timeoutToken.IsCancellationRequested.Should().BeFalse();
            },
            @finally: async static (
                arrangeData,
                _,
                _) =>
            {
                var (cts, _, windowsMessagePump) = arrangeData;
                windowsMessagePump?.Dispose();
                cts?.Dispose();
            },
            cancellationToken: timeoutToken);

    private sealed class TestStaThreadReader(
        CancellationTokenSource cancellationTokenSource)
        : IStaThreadReader
    {
        public bool Invoked { get; private set; }
        public string? InvokedThreadName { get; private set; }
        public ApartmentState ApartmentState { get; private set; }

        public async Task Invoke(
            Func<Func<CancellationToken, ValueTask<bool>>, CancellationToken, Task<bool>> callback,
            CancellationToken cancellationToken = default)
            => await callback(
                async ct =>
                {
                    Invoked = true;
                    InvokedThreadName = Thread.CurrentThread.Name;
                    ApartmentState = Thread.CurrentThread.GetApartmentState();

                    cancellationTokenSource.Cancel();
                    return true;
                },
                cancellationToken);
    }

    private sealed class TestStaThreadReaderWithDelay(
        CancellationTokenSource cancellationTokenSource,
        TimeSpan delay)
        : IStaThreadReader
    {
        public bool Cancelled { get; private set; }
        public bool Delying { get; private set; }

        private readonly TaskCompletionSource _delyingStartedCompletionSource = new(
            TaskCreationOptions.RunContinuationsAsynchronously);

        public Task DelyingStarted => _delyingStartedCompletionSource.Task;

        public async Task Invoke(
            Func<Func<CancellationToken, ValueTask<bool>>, CancellationToken, Task<bool>> callback,
            CancellationToken cancellationToken = default)
            => await callback(
                async ct =>
                {
                    Delying = true;
                    _delyingStartedCompletionSource.SetResult();
                    await Task.Delay(delay, ct);

                    cancellationTokenSource.Cancel();
                    Cancelled = true;
                    return true;
                },
                cancellationToken);
    }
}