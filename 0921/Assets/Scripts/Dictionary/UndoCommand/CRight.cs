using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CRight : MonoBehaviour, ICommand
{    
    public void Execute(int value)
    {
        transform.position += Vector3.right * value;
    }
}
