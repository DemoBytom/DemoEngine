// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using Demo.Test.Tools.FunctionalTestFramework;
using Demo.Test.Tools.FunctionalTestFramework.TestSteps;

namespace Demo.Test.Tools.FunctionalTestFramework;

/// <summary>
/// Simple Functional Test Framework
/// </summary>
public static class TestAsyncExtensions
{
    extension<TInput>(TInput input)
    {
        /// <summary>
        /// Test method with dedicated Arrange, Act and Assert steps
        /// </summary>
        /// <typeparam name="TArrangeOutput"></typeparam>
        /// <typeparam name="TActOutput"></typeparam>
        /// <param name="arrange">Arrange test step</param>
        /// <param name="act">Act test step</param>
        /// <param name="assert">Assert test step</param>
        /// <param name="name"></param>
        /// <param name="kind"></param>
        /// <param name="parentContext"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task TestAsync<TArrangeOutput, TActOutput>(
            Func<TInput, TArrangeOutput> arrange,
            Func<TInput, TArrangeOutput, CancellationToken, ValueTask<TActOutput>> act,
            Action<TInput, TActOutput> assert,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            // Arrange
            var arrangeOutput = input.Arrange(
                arrange,
                name, kind, parentContext);

            // Act
            var actOutput = await input.ActAsync(
                arrangeOutput,
                act,
                name, kind, parentContext,
                cancellationToken);

            // Assert
            input.Assert(
                actOutput,
                assert,
                name, kind, parentContext);
        }

        // <summary>
        /// Test method with dedicated Arrange, Act and Assert steps
        /// </summary>
        /// <typeparam name="TArrangeOutput"></typeparam>
        /// <typeparam name="TActOutput"></typeparam>
        /// <param name="arrange">Arrange test step</param>
        /// <param name="act">Act test step</param>
        /// <param name="assert">Assert test step</param>
        /// <param name="name"></param>
        /// <param name="kind"></param>
        /// <param name="parentContext"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task TestAsync<TArrangeOutput>(
            Func<TInput, TArrangeOutput> arrange,
            Func<TInput, TArrangeOutput, CancellationToken, ValueTask> act,
            Action<TInput> assert,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            // Arrange
            var arrangeOutput = input.Arrange(
                arrange,
                name, kind, parentContext);

            // Act
            await input.ActAsync(
                arrangeOutput,
                act,
                name, kind, parentContext,
                cancellationToken);

            // Assert
            input.Assert(
                assert,
                name, kind, parentContext);
        }

        /// <summary>
        /// Test method with dedicated Arrange, Act and Assert steps
        /// </summary>
        /// <typeparam name="TArrangeOutput"></typeparam>
        /// <typeparam name="TActOutput"></typeparam>
        /// <param name="arrange">Arrange test step</param>
        /// <param name="act">Act test step</param>
        /// <param name="assert">Assert test step</param>
        /// <param name="name"></param>
        /// <param name="kind"></param>
        /// <param name="parentContext"></param>
        public async ValueTask TestAsync<TArrangeOutput, TActOutput>(
            Func<TInput, TArrangeOutput> arrange,
            Func<TInput, TArrangeOutput, TActOutput> act,
            Func<TInput, TActOutput, CancellationToken, ValueTask> assert,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            // Arrage
            var arrangeOutput = input.Arrange(
                arrange,
                name, kind, parentContext);

            // Act
            var actOutput = input.Act(
                arrangeOutput,
                act,
                name, kind, parentContext);

            // Assert
            await input.AssertAsync(
                actOutput,
                assert,
                name, kind, parentContext,
                cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Test method with dedicated Arrange, Act and Assert steps
        /// </summary>
        /// <typeparam name="TActOutput"></typeparam>
        /// <param name="arrange">Arrange test step</param>
        /// <param name="act">Act test step</param>
        /// <param name="assert">Assert test step</param>
        /// <param name="name"></param>
        /// <param name="kind"></param>
        /// <param name="parentContext"></param>
        public async ValueTask TestAsync<TActOutput>(
            Action<TInput> arrange,
            Func<TInput, TActOutput> act,
            Func<TInput, TActOutput, CancellationToken, ValueTask> assert,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            // Arrange
            input.Arrange(
                arrange,
                name, kind, parentContext);

            // Act
            var actOutput = input.Act(
                act,
                name, kind, parentContext);

            // Assert
            await input.AssertAsync(
                actOutput,
                assert,
                name, kind, parentContext,
                cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Test method with dedicated Arrange, Act and Assert steps
        /// </summary>
        /// <typeparam name="TArrangeOutput"></typeparam>
        /// <param name="arrange">Arrange test step</param>
        /// <param name="act">Act test step</param>
        /// <param name="assert">Assert test step</param>
        /// <param name="name"></param>
        /// <param name="kind"></param>
        /// <param name="parentContext"></param>
        public async ValueTask Test<TArrangeOutput>(
            Func<TInput, TArrangeOutput> arrange,
            Action<TInput, TArrangeOutput> act,
            Func<TInput, CancellationToken, ValueTask> assert,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            // Arrange
            var arrangeOutput = input.Arrange(
                arrange,
                name, kind, parentContext);

            // Act
            input.Act(
                arrangeOutput,
                act,
                name, kind, parentContext);

            // Assert
            await input.AssertAsync(
                assert,
                name, kind, parentContext,
                cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Test method with dedicated Arrange, Act and Assert steps
        /// </summary>
        /// <typeparam name="TArrangeOutput"></typeparam>
        /// <param name="arrange">Arrange test step</param>
        /// <param name="act">Act test step</param>
        /// <param name="assert">Assert test step</param>
        /// <param name="name"></param>
        /// <param name="kind"></param>
        /// <param name="parentContext"></param>
        public async ValueTask TestAsync<TArrangeOutput, TActOutput>(
            Func<TInput, CancellationToken, ValueTask<TArrangeOutput>> arrange,
            Func<TInput, TArrangeOutput, CancellationToken, ValueTask<TActOutput>> act,
            Func<TInput, TActOutput, CancellationToken, ValueTask> assert,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            // Arrange
            var arrangeOutput = await input.ArrangeAsync(
                arrange,
                name, kind, parentContext,
                cancellationToken);

            // Act
            var actOutput = await input.ActAsync(
                arrangeOutput,
                act,
                name, kind, parentContext,
                cancellationToken);

            // Assert
            await input.AssertAsync(
                actOutput,
                assert,
                name, kind, parentContext,
                cancellationToken: cancellationToken);
        }

        public async ValueTask TestAsync<TArrangeOutput, TActOutput>(
            Func<TInput, CancellationToken, ValueTask<TArrangeOutput>> arrange,
            Func<TInput, TArrangeOutput, CancellationToken, ValueTask<TActOutput>> act,
            Func<TInput, TActOutput, CancellationToken, ValueTask> assert,
            Func<TArrangeOutput?, TActOutput?, CancellationToken, ValueTask> @finally,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            // Arrange
            TArrangeOutput? arrangeOutput = default;
            TActOutput? actOutput = default;
            try
            {
                arrangeOutput = await input.ArrangeAsync(
                    arrange,
                    name, kind, parentContext,
                    cancellationToken);

                // Act
                actOutput = await input.ActAsync(
                    arrangeOutput,
                    act,
                    name, kind, parentContext,
                    cancellationToken);

                // Assert
                await input.AssertAsync(
                    actOutput,
                    assert,
                    name, kind, parentContext,
                    cancellationToken: cancellationToken);
            }
            finally
            {
                using var finallyActivity = Instrumentation.Finally(
                    name, kind, parentContext);

                await @finally(arrangeOutput, actOutput, cancellationToken);
            }
        }

        /// <summary>
        /// Test method with dedicated Arrange, Act and Assert steps
        /// </summary>
        /// <typeparam name="TArrangeOutput"></typeparam>
        /// <param name="arrange">Arrange test step</param>
        /// <param name="act">Act test step</param>
        /// <param name="assert">Assert test step</param>
        /// <param name="name"></param>
        /// <param name="kind"></param>
        /// <param name="parentContext"></param>
        public async ValueTask TestAsync<TParameterData, TArrangeOutput, TActOutput>(
            TParameterData parameterData,
            Func<TInput, TParameterData, CancellationToken, ValueTask<TArrangeOutput>> arrange,
            Func<TInput, TParameterData, TArrangeOutput, CancellationToken, ValueTask<TActOutput>> act,
            Func<TInput, TParameterData, TActOutput, CancellationToken, ValueTask> assert,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            // Arrange
            var arrangeOutput = await input.ArrangeAsync(
                parameterData,
                arrange,
                name, kind, parentContext,
                cancellationToken);

            // Act
            var actOutput = await input.ActAsync(
                parameterData,
                arrangeOutput,
                act,
                name, kind, parentContext,
                cancellationToken);

            // Assert
            await input.AssertAsync(
                parameterData,
                actOutput,
                assert,
                name, kind, parentContext,
                cancellationToken: cancellationToken);
        }
    }
}