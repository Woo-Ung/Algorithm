using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LinkedList
{
    public Node head;

    public void AddFront(int value)
    {
        Node newNode = new Node(value);
        newNode.pNext = head;
        head = newNode;
    }

    public void AddEnd(int data)
    {
        Node newNode = new Node(data);

        if(head == null)
        {
            head = newNode;
            return;
        }

        Node lastNode = GetLastNode();
        lastNode.pNext = newNode;
    }

    private Node GetLastNode()
    {
        Node temp = head;
        while (temp.pNext != null)
        {
            temp = temp.pNext;
        }

        return temp;
    }

    public void DeleteNodeByKey(int key)
    {
        Node temp = head;
        Node prev = null;

        if(temp != null && temp.value == key)
        {
            head = temp.pNext;
            return;
        }

        while (temp != null && temp.value != key)
        {
            prev = temp;
            temp = temp.pNext;
        }

        if(temp == null)
        {
            return;
        }

        prev.pNext = temp.pNext;
    }

    public void PrintAllNodes()
    {
        Node current = head;
        while(current != null)
        {
            Debug.Log(current.value);
            current = current.pNext;
        }
    }

}
