// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Demo.Test.Tools.FunctionalTestFramework.TestSteps;

internal static class ArrangeAsyncExtensions
{
    extension<TInput>(TInput input)
    {
        internal async ValueTask<TArrangeOutput> ArrangeAsync<TArrangeOutput>(
            Func<TInput, CancellationToken, ValueTask<TArrangeOutput>> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            using var act = Instrumentation.Arrange(
                name: name,
                kind: kind,
                parentContext: parentContext);
            return await action(input, cancellationToken);
        }

        internal async ValueTask<TArrangeOutput> ArrangeAsync<TParameterData, TArrangeOutput>(
            TParameterData parameterData,
            Func<TInput, TParameterData, CancellationToken, ValueTask<TArrangeOutput>> action,
            [CallerMemberName] string name = InstrumentationExtensions.UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null,
            CancellationToken cancellationToken = default)
        {
            using var act = Instrumentation.Arrange(
                name: name,
                kind: kind,
                parentContext: parentContext);
            return await action(input, parameterData, cancellationToken);
        }
    }
}