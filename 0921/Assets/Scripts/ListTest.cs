using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class ListTest : MonoBehaviour
{
    List<string> list = new List<string>();
    LinkedList<string> list2 = new LinkedList<string>();

    private void Start()
    {        
        list.Add("a");
    
        list.Add("b");
       
        list.Add("c");
       
        list.Add("d");
        
        list.Add("e");
       
        list2.AddLast("a");
       
        list2.AddLast("b");
        
        list2.AddLast("c");
        
        list2.AddLast("d");
        
        list2.AddLast("e");

        Debug.Log(list[2]);

        LinkedListNode<string> current = list2.First;
        for (int i = 0; i < 2; i++)
        {            
            current = current.Next;   
        }
        Debug.Log(current.Value);
    }
}
