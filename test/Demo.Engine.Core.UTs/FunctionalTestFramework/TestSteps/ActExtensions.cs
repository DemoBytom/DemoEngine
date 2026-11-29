// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Demo.Engine.Core.UTs.FunctionalTestFramework.TestSteps;

internal static class ActExtensions
{
    extension<TInput>(TInput input)
        where TInput : allows ref struct
    {
        internal TOutput Act<TOutput>(
            Func<TInput, TOutput> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TOutput : allows ref struct
        {
            using var act = Instrumentation.Act(
                name: name,
                kind: kind,
                parentContext: parentContext);
            return action(input);
        }

        internal void Act(
            Action<TInput> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
        {
            using var act = Instrumentation.Act(
                name: name,
                kind: kind,
                parentContext: parentContext);
            action(input);
        }

        internal void Act<TActInput>(
            TActInput actInput,
            Action<TInput, TActInput> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TActInput : allows ref struct
        {
            using var act = Instrumentation.Act(
                name: name,
                kind: kind,
                parentContext: parentContext);
            action(input, actInput);
        }

        internal TActOutput Act<TActInput, TActOutput>(
            TActInput actInput,
            Func<TInput, TActInput, TActOutput> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TActInput : allows ref struct
            where TActOutput : allows ref struct
        {
            using var act = Instrumentation.Act(
                name: name,
                kind: kind,
                parentContext: parentContext);
            return action(input, actInput);
        }
    }
}