using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DLLNode<T>
{
    public T value;
    public DLLNode<T> pPrev;
    public DLLNode<T> pNext;

    public DLLNode(T v, DLLNode<T> prev, DLLNode<T> next)
    {
        value = v;
        pPrev = prev;
        pNext = next;
    }
}
