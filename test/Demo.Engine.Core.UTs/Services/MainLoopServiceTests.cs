// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics.CodeAnalysis;
using Demo.Engine.Core.Components.Keyboard;
using Demo.Engine.Core.Features.StaThread;
using Demo.Engine.Core.Interfaces;
using Demo.Engine.Core.Interfaces.Components;
using Demo.Engine.Core.Interfaces.Platform;
using Demo.Engine.Core.Interfaces.Rendering;
using Demo.Engine.Core.Services;
using Demo.Engine.Core.ValueObjects;
using Demo.Test.Tools;
using Demo.Test.Tools.FunctionalTestFramework;
using Mediator;
using Microsoft.Extensions.Logging;
using TUnit.Assertions.Should;
using TUnit.Assertions.Should.Extensions;

namespace Demo.Engine.Core.UTs.Services;

public sealed class MainLoopServiceTests
{
    private readonly MockRepository _mockRepository;
    private readonly Mock<ILogger<MainLoopService>> _subLogger;
    private readonly Mock<IStaThreadWriter> _subStaThreadWriter;
    private readonly Mock<IMediator> _subMediator;
    private readonly IFpsTimer _subFpsTimer;
    private readonly Mock<IRenderingEngine> _subRenderingEngine;
    private readonly Mock<IMainLoopLifetime> _subMainLoopLifetime;
    private readonly Mock<ILoopJob> _subLoopJob;

    public MainLoopServiceTests()
    {
        _mockRepository = new MockRepository(MockBehavior.Strict);

        _subLogger = _mockRepository.Of<ILogger<MainLoopService>>(MockBehavior.Loose);
        _subStaThreadWriter = _mockRepository.Of<IStaThreadWriter>();
        _subMediator = _mockRepository.Of<IMediator>();

        _subFpsTimer = new FpsTimer(
            _mockRepository
                .Of<ILogger<FpsTimer>>(MockBehavior.Loose)
                .Object);

        _subRenderingEngine = _mockRepository.Of<IRenderingEngine>();
        _subMainLoopLifetime = _mockRepository.Of<IMainLoopLifetime>();
        _subLoopJob = _mockRepository.Of<ILoopJob>();
    }

    private MainLoopService CreateMainLoopService()
        => new(
            _subLogger.Object,
            _subStaThreadWriter.Object,
            _subMediator.Object,
            _subFpsTimer,
            _subRenderingEngine.Object,
            _subMainLoopLifetime.Object,
            _subLoopJob.Object);

    [Test]
    [UnitTest]
    [Timeout(10_000)]
    [SuppressMessage(
        category: "Reliability",
        checkId: "CA2012:Use ValueTasks correctly",
        Justification = "There are several ValueTasks that report as not being awaited, because they are actually only nSubstitute mock setups/verifies")]
    public async Task MainLoopService_Constructor_Starts_Loop_And_Can_Be_Properly_Finished(
        CancellationToken cancellationToken) => await this.TestAsync(
            arrange: async static (@this, ct) =>
            {
                var keyboardCacheSub = IKeyboardCache.Mock(MockBehavior.Strict);
                var keyboardCharCache = new KeyboardCharCache(keyboardCacheSub.Object);
                var keyboardHandle = new KeyboardHandle(keyboardCacheSub.Object);
                var renderingFormMock = IRenderingControl.Mock(MockBehavior.Strict);

                var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                _ = @this._subMainLoopLifetime.Token.Returns(cts.Token);
                @this._subMainLoopLifetime.Cancel().Callback(cts.Cancel);

                _ = @this._subMediator
                    .Send(
                        Any<IRequest<KeyboardCharCache>>(),
                        Any<CancellationToken>())
                    .Returns(
                        keyboardCharCache);

                _ = @this._subMediator
                    .Send(
                        Any<IRequest<KeyboardHandle>>(),
                        Any<CancellationToken>())
                    .Returns(
                        keyboardHandle);

                var renderingSurfaceId = RenderingSurfaceId.NewId();
                _ = @this._subStaThreadWriter.CreateSurface(
                    Is(@this._subRenderingEngine.Object),
                    cts.Token)
                    .ReturnsAsync(
                        Task.FromResult(
                            renderingSurfaceId));

                var renderingSurface = IRenderingSurface.Mock(MockBehavior.Strict);

                _ = @this._subRenderingEngine
                    .TryGetRenderingSurface(
                        renderingSurfaceId)
                    .SetsOutRenderingSurface(
                        renderingSurface)
                    .Returns(true);

                await renderingSurface.Should().NotBeNull();
                renderingSurface.RenderingControl.Returns(renderingFormMock);

                _ = @this._subLoopJob
                    .Update(
                        renderingSurface: renderingSurface,
                        keyboardHandle: keyboardHandle,
                        keyboardCharCache: keyboardCharCache)
                    .ReturnsAsync(
                        new ValueTask());

                @this._subLoopJob
                    .Render(
                        Is(@this._subRenderingEngine.Object),
                        renderingSurfaceId);

                return (
                    renderingSurface,
                    renderingSurfaceId,
                    keyboardHandle,
                    keyboardCharCache);
            },
            act: async static (
                @this,
                arrangeData,
                ct) =>
            {
                MainLoopService? mainLoopService = null;
                try
                {
                    mainLoopService = @this.CreateMainLoopService();

                    // Assert
                    await mainLoopService.ExecutingTask.IsCompleted
                        .Should().BeFalse()
                        .Because("The executing task should not be completed yet");

                    await Task.Delay(100, ct);
                }
                finally
                {
                    if (mainLoopService is not null)
                    {
                        await mainLoopService.DisposeAsync();
                    }
                }

                return (
                    mainLoopService,
                    arrangeData.renderingSurface,
                    arrangeData.renderingSurfaceId,
                    arrangeData.keyboardHandle,
                    arrangeData.keyboardCharCache);
            },
            assert: async static (@this, actData, ct) =>
            {
                await actData.mainLoopService.ExecutingTask.IsCompleted
                    .Should().BeTrue();

                @this._mockRepository.VerifyAll();

                @this._subLoopJob
                    .Update(
                        actData.renderingSurface,
                        actData.keyboardHandle,
                        actData.keyboardCharCache)
                    .WasCalled(Times.AtLeastOnce);

                @this._subLoopJob
                    .Render(
                        Is(@this._subRenderingEngine.Object),
                        actData.renderingSurfaceId)
                    .WasCalled(Times.AtLeastOnce);
            },
            cancellationToken: cancellationToken);
}