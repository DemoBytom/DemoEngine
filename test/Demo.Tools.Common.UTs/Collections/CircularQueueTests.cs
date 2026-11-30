// Copyright © Michał Dembski and contributors.
// Distributed under MIT license. See LICENSE file in the root for more information.

using System.Diagnostics.CodeAnalysis;
using Demo.Test.Tools;
using Demo.Tools.Common.Collections;
using TUnit.Assertions.Should;
using TUnit.Assertions.Should.Extensions;

namespace Demo.Tools.Common.UTs.Collections;

public class CircularQueueTests
{
    [Test]
    [UnitTest]
    public async Task Enqueue_Enqueue_1()
    {
        var circQueue = new CircularQueue<int>(2);
        circQueue.Enqueue(123);
        await circQueue.Count.Should().BeEqualTo(1);

        var buffer = new int[2];
        circQueue.CopyTo(buffer, 0);
        await buffer[0].Should().BeEqualTo(123);
        await buffer[1].Should().BeEqualTo(0);
    }

    [Test]
    [UnitTest]
    public async Task Enqueue_Enqueue_2()
    {
        var circQueue = new CircularQueue<int>(2);
        circQueue.Enqueue(123);
        circQueue.Enqueue(456);
        await circQueue.Count.Should().BeEqualTo(2);

        var buffer = new int[2];
        circQueue.CopyTo(buffer, 0);
        await buffer[0].Should().BeEqualTo(123);
        await buffer[1].Should().BeEqualTo(456);
    }

    [Test]
    [UnitTest]
    public async Task Enqueue_Enqueue_3()
    {
        var circQueue = new CircularQueue<int>(2);
        circQueue.Enqueue(123);
        circQueue.Enqueue(456);
        circQueue.Enqueue(789);
        await circQueue.Count.Should().BeEqualTo(2);

        var buffer = new int[2];
        circQueue.CopyTo(buffer, 0);
        await buffer[0].Should().BeEqualTo(456);
        await buffer[1].Should().BeEqualTo(789);
    }

    [Test]
    [UnitTest]
    public async Task Enqueue_Dequeue_1()
    {
        var circQueue = new CircularQueue<int>(2);
        circQueue.Enqueue(123);
        circQueue.Enqueue(456);
        circQueue.Enqueue(789);
        var dequeued = circQueue.Dequeue();

        await circQueue.Count.Should().BeEqualTo(1);
        await dequeued.Should().BeEqualTo(456);
        var buffer = new int[2];
        circQueue.CopyTo(buffer, 0);
        await buffer[0].Should().BeEqualTo(789);
        await buffer[1].Should().BeEqualTo(0);
    }

    [Test]
    [UnitTest]
    public async Task Enqueue_3_Dequeue_1_Then_Enqueue_1()
    {
        var circQueue = new CircularQueue<int>(2);
        circQueue.Enqueue(123);
        circQueue.Enqueue(456);
        circQueue.Enqueue(789);
        var dequeued = circQueue.Dequeue();
        circQueue.Enqueue(159);

        await circQueue.Count.Should().BeEqualTo(2);
        await dequeued.Should().BeEqualTo(456);
        var buffer = new int[2];
        circQueue.CopyTo(buffer, 0);
        await buffer[0].Should().BeEqualTo(789);
        await buffer[1].Should().BeEqualTo(159);
    }

    [Test]
    [UnitTest]
    public async Task Dequeue_Empty_Throws_Exception()
    {
        var circQueue = new CircularQueue<int>(2);

        Action act = () => circQueue.Dequeue();
        await act.Should().ThrowExactly<InvalidOperationException>();

        await circQueue.Count.Should().BeEqualTo(0);
        var buffer = new int[2];
        circQueue.CopyTo(buffer, 0);
        await buffer[0].Should().BeEqualTo(0);
        await buffer[1].Should().BeEqualTo(0);
    }

    [Test]
    [UnitTest]
    public async Task Dequeue_TryDequeue_On_Empty_Should_Not_Throw_Error()
    {
        var circQueue = new CircularQueue<int>(2);
        var peeked = circQueue.TryDequeue(out var result);

        await peeked.Should().BeFalse();
        await result.Should().BeDefault();

        await circQueue.Count.Should().BeEqualTo(0);
        var buffer = new int[2];
        circQueue.CopyTo(buffer, 0);
        await buffer[0].Should().BeEqualTo(0);
        await buffer[1].Should().BeEqualTo(0);
    }

    [Test]
    [UnitTest]
    public async Task Enqueue2_Peek()
    {
        var circQueue = new CircularQueue<int>(2);
        circQueue.Enqueue(123);
        circQueue.Enqueue(456);
        circQueue.Enqueue(789);
        var peaked = circQueue.Peek();

        await circQueue.Count.Should().BeEqualTo(2);
        await peaked.Should().BeEqualTo(456);
        var buffer = new int[2];
        circQueue.CopyTo(buffer, 0);
        await buffer[0].Should().BeEqualTo(456);
        await buffer[1].Should().BeEqualTo(789);
    }

    [Test]
    [UnitTest]
    public async Task Enqueue2_Peek_Peek()
    {
        var circQueue = new CircularQueue<int>(2);
        circQueue.Enqueue(123);
        circQueue.Enqueue(456);
        circQueue.Enqueue(789);
        var peaked1 = circQueue.Peek();
        var peaked2 = circQueue.Peek();

        await circQueue.Count.Should().BeEqualTo(2);
        await peaked1.Should().BeEqualTo(456);
        await peaked2.Should().BeEqualTo(456);

        var buffer = new int[2];
        circQueue.CopyTo(buffer, 0);
        await buffer[0].Should().BeEqualTo(456);
        await buffer[1].Should().BeEqualTo(789);
    }

    [Test]
    [UnitTest]
    [SuppressMessage(
        "Performance",
        "CA1806:Do not ignore method results",
        Justification = "Test method testing the constructor creations")]
    public async Task Constructor_negative_capacity()
    {
        Action circQueue = () => new CircularQueue<int>(-2);
        await circQueue.Should().ThrowExactly<InvalidOperationException>();
    }

    [Test]
    [UnitTest]
    public async Task Queue_Peek_On_Emplty_Throws_Error()
    {
        var circQueue = new CircularQueue<int>(2);
        Action peek = () => circQueue.Peek();

        await peek.Should().ThrowExactly<InvalidOperationException>();

        await circQueue.Count.Should().BeEqualTo(0);
        var buffer = new int[2];
        circQueue.CopyTo(buffer, 0);
        await buffer[0].Should().BeEqualTo(0);
        await buffer[1].Should().BeEqualTo(0);
    }

    [Test]
    [UnitTest]
    public async Task Queue_TryPeek_On_Empty_Should_Not_Throw_Error()
    {
        var circQueue = new CircularQueue<int>(2);
        var peeked = circQueue.TryPeek(out var result);

        await peeked.Should().BeFalse();
        await result.Should().BeDefault();

        await circQueue.Count.Should().BeEqualTo(0);
        var buffer = new int[2];
        circQueue.CopyTo(buffer, 0);
        await buffer[0].Should().BeEqualTo(0);
        await buffer[1].Should().BeEqualTo(0);
    }
}