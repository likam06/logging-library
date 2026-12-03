public interface Queue<T>
{
    void Enqueue(T item);
    T Dequeue();
    int Size();
    bool IsEmpty();
    bool IsFull();
}