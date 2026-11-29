// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Demo.Engine.Core.UTs;

internal static class Instrumentation
{
    private const string UNDEFINED = "undefined";

    public static ActivitySource ActivitySource { get; } = new(
        name: "Demo.Engine.Core.UTs.Services");

    extension<TInput>(TInput input)
    {
        public async Task<TOutput> Act<TOutput>(
            Func<TInput, Task<TOutput>> action,
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
        {
            using var act = Act(
                name: name,
                kind: kind,
                parentContext: parentContext);
            return await action(input);
        }

        public async Task TestAsync<TArrangeOutput, TActOutput>(
            Func<TInput, TArrangeOutput> arrange,
            Func<TInput, TArrangeOutput, Task<TActOutput>> act,
            Action<TInput, TActOutput> assert,
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
        {
            // Arrange
            var arrangeOutput = input.Arrange(
                arrange,
                name, kind, parentContext);

            // Act
            var actOutput = await input.Act(
                arrangeOutput,
                act,
                name, kind, parentContext);

            // Assert
            input.Assert(
                actOutput,
                assert,
                name, kind, parentContext);
        }
    }

    extension<TInput>(TInput input)
        where TInput : allows ref struct
    {
        public TOutput Arrange<TOutput>(
            Func<TInput, TOutput> action,
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TOutput : allows ref struct
        {
            using var act = Arrange(
                name: name,
                kind: kind,
                parentContext: parentContext);
            return action(input);
        }

        public void Arrange(
            Action<TInput> action,
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
        {
            using var act = Arrange(
                name: name,
                kind: kind,
                parentContext: parentContext);
            action(input);
        }

        public TOutput Act<TOutput>(
            Func<TInput, TOutput> action,
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TOutput : allows ref struct
        {
            using var act = Act(
                name: name,
                kind: kind,
                parentContext: parentContext);
            return action(input);
        }

        public void Act(
            Action<TInput> action,
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
        {
            using var act = Act(
                name: name,
                kind: kind,
                parentContext: parentContext);
            action(input);
        }

        public void Act<TActInput>(
            TActInput actInput,
            Action<TInput, TActInput> action,
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TActInput : allows ref struct
        {
            using var act = Act(
                name: name,
                kind: kind,
                parentContext: parentContext);
            action(input, actInput);
        }

        private TActOutput Act<TActInput, TActOutput>(
            TActInput actInput,
            Func<TInput, TActInput, TActOutput> action,
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TActInput : allows ref struct
            where TActOutput : allows ref struct
        {
            using var act = Act(
                name: name,
                kind: kind,
                parentContext: parentContext);
            return action(input, actInput);
        }

        public void Assert(
            Action<TInput> action,
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
        {
            using var act = Assert(
                name: name,
                kind: kind,
                parentContext: parentContext);
            action(input);
        }

        private void Assert<TAssertInput>(
            TAssertInput assertInput,
            Action<TInput, TAssertInput> action,
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            where TAssertInput : allows ref struct
        {
            using var act = Assert(
                name: name,
                kind: kind,
                parentContext: parentContext);
            action(input, assertInput);
        }

        public void Test<TArrangeOutput, TActOutput>(
            Func<TInput, TArrangeOutput> arrange,
            Func<TInput, TArrangeOutput, TActOutput> act,
            Action<TInput, TActOutput> assert,
            [CallerMemberName] string name = UNDEFINED,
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

        public void Test<TActOutput>(
            Action<TInput> arrange,
            Func<TInput, TActOutput> act,
            Action<TInput, TActOutput> assert,
            [CallerMemberName] string name = UNDEFINED,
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

        public void Test<TArrangeOutput>(
            Func<TInput, TArrangeOutput> arrange,
            Action<TInput, TArrangeOutput> act,
            Action<TInput> assert,
            [CallerMemberName] string name = UNDEFINED,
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

    extension(Instrumentation)
    {
        public static Activity? Arrange(
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            => ActivitySource.Arrange(
                name: name,
                kind: kind,
                parentContext: parentContext);

        public static Activity? Act(
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            => ActivitySource.Act(
                name: name,
                kind: kind,
                parentContext: parentContext);

        public static Activity? Assert(
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            => ActivitySource.Assert(
                name: name,
                kind: kind,
                parentContext: parentContext);
    }

    extension(ActivitySource activitySource)
    {
        public Activity? Arrange(
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            => activitySource
                .CreateActivity(
                    name: $"Arrange: {name}",
                    kind: kind,
                    parentContext: parentContext ?? default)?
                .Start();

        public Activity? Act(
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            => activitySource
                .CreateActivity(
                    name: $"Act: {name}",
                    kind: kind,
                    parentContext: parentContext ?? default)?
                .Start();

        public Activity? Assert(
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            => activitySource
                .CreateActivity(
                    name: $"Assert: {name}",
                    kind: kind,
                    parentContext: parentContext ?? default)?
                .Start();
    }
}