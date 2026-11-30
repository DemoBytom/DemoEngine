// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Demo.Engine.Core.UTs.FunctionalTestFramework.TestSteps;

internal static class AssertExtensions
{
    extension<TInput>(TInput input)
        where TInput : allows ref struct
    {
        internal void Assert(
            Action<TInput> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
        {
            using var act = Instrumentation.Assert(
                name: name,
                kind: kind,
                parentContext: parentContext);
            action(input);
        }

        internal void Assert<TAssertInput>(
            TAssertInput assertInput,
            Action<TInput, TAssertInput> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TAssertInput : allows ref struct
        {
            using var act = Instrumentation.Assert(
                name: name,
                kind: kind,
                parentContext: parentContext);
            action(input, assertInput);
        }
    }
}