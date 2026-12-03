using System;

public class ArrayQueue<T> : Queue<T>
{
    private T[] items = new T[4];
    private int count = 0;

    public void Enqueue(T item)
    {
        //increases the array capacity if needed
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }

        items[count] = item;
        count++;
    }

    public T Dequeue()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Queue is empty");
        }

        T item = items[0];

        //moves the remaining elements forward
        for (int i = 0; i < count - 1; i++)
        {
            items[i] = items[i + 1];
        }

        count--;
        items[count] = default!;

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