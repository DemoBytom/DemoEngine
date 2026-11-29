// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using Demo.Engine.Core.UTs.FunctionalTestFramework.TestSteps;

namespace Demo.Engine.Core.UTs.FunctionalTestFramework;

/// <summary>
/// Simple Functional Test Framework
/// </summary>
internal static class TestAsyncExtensions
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
    }
}