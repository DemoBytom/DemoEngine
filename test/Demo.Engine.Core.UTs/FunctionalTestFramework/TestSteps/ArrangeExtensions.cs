// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Demo.Engine.Core.UTs.FunctionalTestFramework.TestSteps;

internal static class ArrangeExtensions
{
    extension<TInput>(TInput input)
        where TInput : allows ref struct
    {
        internal TOutput Arrange<TOutput>(
            Func<TInput, TOutput> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TOutput : allows ref struct
        {
            using var act = Instrumentation.Arrange(
                name: name,
                kind: kind,
                parentContext: parentContext);
            return action(input);
        }

        internal void Arrange(
            Action<TInput> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
        {
            using var act = Instrumentation.Arrange(
                name: name,
                kind: kind,
                parentContext: parentContext);
            action(input);
        }
    }
}