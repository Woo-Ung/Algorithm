using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CForward : MonoBehaviour, ICommand
{
    public void Execute(int value)
    {
        transform.position += Vector3.forward * value;
    }
}
