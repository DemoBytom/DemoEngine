// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Demo.Test.Tools.FunctionalTestFramework;

internal static class InstrumentationExtensions
{
    internal const string UNDEFINED = "undefined";

    extension(Instrumentation)
    {
        public static Activity? Arrange(
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            => Instrumentation.ActivitySource.Arrange(
                name: name,
                kind: kind,
                parentContext: parentContext);

        public static Activity? Act(
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            => Instrumentation.ActivitySource.Act(
                name: name,
                kind: kind,
                parentContext: parentContext);

        public static Activity? Assert(
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            => Instrumentation.ActivitySource.Assert(
                name: name,
                kind: kind,
                parentContext: parentContext);

        public static Activity? Finally(
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            => Instrumentation.ActivitySource.Finally(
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

        public Activity? Finally(
            [CallerMemberName] string name = UNDEFINED,
            ActivityKind kind = ActivityKind.Internal,
            ActivityContext? parentContext = null)
            => activitySource
                .CreateActivity(
                    name: $"Finally: {name}",
                    kind: kind,
                    parentContext: parentContext ?? default)?
                .Start();
    }
}