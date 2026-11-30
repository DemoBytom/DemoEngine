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
public static class TestExtensions
{
    extension<TInput>(TInput input)
    where TInput : allows ref struct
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
        public void Test<TArrangeOutput, TActOutput>(
            Func<TInput, TArrangeOutput> arrange,
            Func<TInput, TArrangeOutput, TActOutput> act,
            Action<TInput, TActOutput> assert,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TArrangeOutput : allows ref struct
            where TActOutput : allows ref struct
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
            input.Assert(
                actOutput,
                assert,
                name, kind, parentContext);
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
        public void Test<TActOutput>(
            Action<TInput> arrange,
            Func<TInput, TActOutput> act,
            Action<TInput, TActOutput> assert,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TActOutput : allows ref struct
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
            input.Assert(
                actOutput,
                assert,
                name, kind, parentContext);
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
        public void Test<TArrangeOutput>(
            Func<TInput, TArrangeOutput> arrange,
            Action<TInput, TArrangeOutput> act,
            Action<TInput> assert,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TArrangeOutput : allows ref struct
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
            input.Assert(
                assert,
                name, kind, parentContext);
        }
    }
}