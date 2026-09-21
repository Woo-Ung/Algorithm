using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node
{
    public int value;
    public Node pNext;

    public Node(int v)
    {
        value = v;
        pNext = null;
    }
}
