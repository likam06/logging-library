using System;

public class LinkedQueue<T> : Queue<T>
{
    //represents one element of the queue
    private class Node
    {
        public T Value;
        public Node? Next;

        public Node(T value)
        {
            Value = value;
            Next = null;
        }
    }

    private Node? front;
    private Node? rear;
    private int count = 0;

    public void Enqueue(T item)
    {
        Node node = new Node(item);

        if (rear == null)
        {
            front = node;
            rear = node;
        }
        else
        {
            rear.Next = node;
            rear = node;
        }

        count++;
    }

    public T Dequeue()
    {
        if (front == null)
        {
            throw new InvalidOperationException("Queue is empty");
        }

        T item = front.Value;
        front = front.Next;

        if (front == null)
        {
            rear = null;
        }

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
        return false;
    }
}