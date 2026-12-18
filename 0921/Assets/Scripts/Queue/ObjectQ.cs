using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectQ : MonoBehaviour
{
    private KeyCode _cubeQ => KeyCode.Alpha1;
    private KeyCode _sphereQ => KeyCode.Alpha2;
    private KeyCode _capsuleQ => KeyCode.Alpha3;

    private Queue<GameObject> _qObject;

    private void Update()
    {
        MakingObj();
    }

    private void InputC()
    {
        if(Input.GetKeyDown(_cubeQ))
        {
            AddObject();
        }
        else if (Input.GetKeyDown(_sphereQ))
        {
            AddObject();
        }
        else if (Input.GetKeyDown(_capsuleQ))
        {
            AddObject();
        }
    }

    private void AddObject(GameObject obj)
    {
        _qObject.Enqueue(obj);
    }

    private IEnumerator MakingObj()
    {
        while(_qObject.Count>0)
        {
            yield return new WaitForSeconds();
            Instantiate(_qObject.Dequeue(),transform.position);
        }
    }
}
