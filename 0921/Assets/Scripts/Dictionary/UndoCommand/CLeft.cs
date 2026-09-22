using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CLeft : MonoBehaviour, ICommand
{
    public void Execute(int value)
    {
        transform.position += Vector3.left * value;
    }
}
