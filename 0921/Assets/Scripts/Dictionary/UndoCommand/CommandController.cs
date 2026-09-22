using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CommandController : MonoBehaviour
{
    [SerializeField]private int _moveValue;
    [SerializeField] private ICommand _cForward => GetComponent<CForward>();
    [SerializeField] private ICommand _cBackward => GetComponent<CBackward>();
    [SerializeField] private ICommand _cRight => GetComponent<CRight>();
    [SerializeField] private ICommand _cLeft => GetComponent<CLeft>();    

    private Stack<ICommand> _moveStack = new();
    private ICommand _moveAction;

    //private Stack<Action> _moveStack = new();
    //private event Action _moveAction;

    private KeyCode _undo => KeyCode.Z;

    //private void OnEnable()
    //{
    //    BindMoveEvent();
    //}

    //private void OnDisable()
    //{
    //    UnbindMoveEvent();
    //}

    //private void BindMoveEvent()
    //{
    //    _moveAction += InputC;
    //    _moveAction += Undo;
    //}

    //private void UnbindMoveEvent()
    //{
    //    _moveAction -= InputC;
    //    _moveAction -= Undo;
    //}

    private void Update()
    {
        InputUndo();
        InputC();
    }

    private void InputC()
    {
       if (Input.GetKeyDown(KeyCode.W))
       {
           InputCommand(_cForward);
           return;
       }
       else if (Input.GetKeyDown(KeyCode.S))
       {
           InputCommand(_cBackward);
           return;
       }
       else if (Input.GetKeyDown(KeyCode.A))
       {
           InputCommand(_cLeft);
           return;
       }
       else if (Input.GetKeyDown(KeyCode.D))
       {
           InputCommand(_cRight);
           return;
       }
    }

    private void InputCommand(ICommand _command)
    {
        ICommand move = _command;
        move.Execute(_moveValue);
        //_moveStack.Push(_moveAction);
        _moveStack.Push(move);
    }

    private void InputUndo()
    {
        if(!Input.GetKeyDown(_undo))
        {
            return;
        }
        Undo();
    }

    private void Undo()
    {
        if(_moveStack.Count < 1)
        {
            Debug.Log("되돌릴 행동이 없습니다!");
            return;
        }

        ICommand moveUndo = _moveStack.Pop();
        moveUndo.Execute(-_moveValue);
    }
}