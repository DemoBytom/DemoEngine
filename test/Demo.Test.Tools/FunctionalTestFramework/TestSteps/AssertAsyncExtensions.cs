// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Demo.Test.Tools.FunctionalTestFramework.TestSteps;

internal static class AssertAsyncExtensions
{
    extension<TInput>(TInput input)
    {
        internal async ValueTask AssertAsync(
            Func<TInput, CancellationToken, ValueTask> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            using var act = Instrumentation.Assert(
                name: name,
                kind: kind,
                parentContext: parentContext);
            await action(input, cancellationToken);
        }

        internal async ValueTask AssertAsync<TAssertInput>(
            TAssertInput assertInput,
            Func<TInput, TAssertInput, CancellationToken, ValueTask> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            using var act = Instrumentation.Assert(
                name: name,
                kind: kind,
                parentContext: parentContext);
            await action(input, assertInput, cancellationToken);
        }

        internal async ValueTask AssertAsync<TParameterData, TAssertInput>(
            TParameterData parameterData,
            TAssertInput assertInput,
            Func<TInput, TParameterData, TAssertInput, CancellationToken, ValueTask> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            using var act = Instrumentation.Assert(
                name: name,
                kind: kind,
                parentContext: parentContext);
            await action(input, parameterData, assertInput, cancellationToken);
        }
    }
}