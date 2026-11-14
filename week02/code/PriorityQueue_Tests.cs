using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Add three items with different priorities. The highest priority item is added last.
    // Expected Result: Items are added to the back and dequeued from highest to lowest priority.
    // Defect(s) Found: The queue does not check the last item when finding the highest priority.
    // It also does not remove the item after returning it.
    public void TestPriorityQueue_1()
    {
        var priorityQueue = new PriorityQueue();

        priorityQueue.Enqueue("Apple", 1);
        priorityQueue.Enqueue("Orange", 2);
        priorityQueue.Enqueue("Banana", 3);

        Assert.AreEqual(
            "[Apple (Pri:1), Orange (Pri:2), Banana (Pri:3)]",
            priorityQueue.ToString()
        );

        Assert.AreEqual("Banana", priorityQueue.Dequeue());
        Assert.AreEqual("Orange", priorityQueue.Dequeue());
        Assert.AreEqual("Apple", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Add three items with the same priority.
    // Expected Result: Items should be dequeued in FIFO order.
    // Defect(s) Found: The queue does not preserve FIFO order for items with equal priority
    // because it selects the last item instead of the first.
    public void TestPriorityQueue_2()
    {
        var priorityQueue = new PriorityQueue();

        priorityQueue.Enqueue("First", 5);
        priorityQueue.Enqueue("Second", 5);
        priorityQueue.Enqueue("Third", 5);

        Assert.AreEqual("First", priorityQueue.Dequeue());
        Assert.AreEqual("Second", priorityQueue.Dequeue());
        Assert.AreEqual("Third", priorityQueue.Dequeue());
    }

    [TestMethod]
    // Scenario: Try to dequeue an item from an empty priority queue.
    // Expected Result: An InvalidOperationException with the message "The queue is empty."
    // Defect(s) Found: None. The test should pass because the exception is already implemented correctly.
    public void TestPriorityQueue_Empty()
    {
        var priorityQueue = new PriorityQueue();

        var exception = Assert.ThrowsException<InvalidOperationException>(
            () => priorityQueue.Dequeue()
        );

        Assert.AreEqual("The queue is empty.", exception.Message);
    }
}
