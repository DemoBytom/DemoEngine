// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Demo.Engine.Core.UTs.FunctionalTestFramework.TestSteps;

internal static class ActAsyncExtensions
{
    extension<TInput>(TInput input)
    {
        internal async ValueTask<TOutput> ActAsync<TOutput>(
            Func<TInput, Task<TOutput>> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            using var act = Instrumentation.Act(
                name: name,
                kind: kind,
                parentContext: parentContext);

            cancellationToken.ThrowIfCancellationRequested();

            return await action(input);
        }

        internal async ValueTask<TActOutput> ActAsync<TActInput, TActOutput>(
            TActInput actInput,
            Func<TInput, TActInput, CancellationToken, ValueTask<TActOutput>> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            using var act = Instrumentation.Act(
                name: name,
                kind: kind,
                parentContext: parentContext);

            cancellationToken.ThrowIfCancellationRequested();

            return await action(input, actInput, cancellationToken);
        }

        internal async ValueTask ActAsync<TActInput>(
            TActInput actInput,
            Func<TInput, TActInput, CancellationToken, ValueTask> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            using var act = Instrumentation.Act(
                name: name,
                kind: kind,
                parentContext: parentContext);

            cancellationToken.ThrowIfCancellationRequested();

            await action(input, actInput, cancellationToken);
        }
    }
}