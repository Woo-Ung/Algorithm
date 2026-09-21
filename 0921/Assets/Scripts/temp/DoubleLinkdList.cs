using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class DoubleLinkdList<T>
{
    private DLLNode<T> head;

    public void Add(DLLNode<T> newNode)
    {
        if(head == null)
        {
            head = newNode;
        }

        else
        {
            DLLNode<T> current = head;

            while(current != null && current.pNext != null)
            {
                current = current.pNext;
            }

            current.pNext = newNode;
            newNode.pPrev = current;
            newNode.pNext = null;
        }
    }

    public void AddAfter(DLLNode<T> current, DLLNode<T> newNode)
    {
        if(head == null || current == null || newNode == null)
        {
            throw new InvalidOperationException(); // 작업 수행에 부적합 할 때 강제로 오류발생 코드
        }

        newNode.pNext = current.pNext;
        current.pNext.pPrev = newNode;
        newNode.pPrev = current;
        current.pNext = newNode;
    }

}
