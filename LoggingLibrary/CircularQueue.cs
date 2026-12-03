using System;

public class CircularQueue<T> : Queue<T>
{
    private readonly T[] items;
    private int front = 0;
    private int rear = 0;
    private int count = 0;

    public CircularQueue(int capacity)
    {
        if (capacity <= 0)
        {
            throw new ArgumentException("Capacity must be positive");
        }

        items = new T[capacity];
    }

    //adds an item to the queue
    public void Enqueue(T item)
    {
        if (IsFull())
        {
            throw new QueueFullException("Queue is full");
        }

        items[rear] = item;
        rear = (rear + 1) % items.Length;
        count++;
    }

    //removes the first item
    public T Dequeue()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Queue is empty");
        }

        T item = items[front];
        items[front] = default!;
        front = (front + 1) % items.Length;
        count--;

        return item;
    }

    public int Size()
    {
        return count;
    }

    public bool IsEmpty()
    {
        return count == 0;
    }

    public bool IsFull()
    {
        return count == items.Length;
    }
}