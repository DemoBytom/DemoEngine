// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using Demo.Engine.Observability.Abstractions;

namespace Demo.Test.Tools;

[Instrumentation<Instrumentation>(
    name: "Demo.Test.Tools",
    sourceName: "Demo.Test.Tools")]
internal sealed partial class Instrumentation
        : IInstrumentation
{
}