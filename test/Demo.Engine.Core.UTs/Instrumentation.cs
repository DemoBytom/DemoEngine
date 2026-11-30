// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics;

namespace Demo.Engine.Core.UTs;

internal static class Instrumentation
{
    public static ActivitySource ActivitySource { get; } = new(
        name: "Demo.Engine.Core.UTs.Services");
}