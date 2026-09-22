using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TestD : MonoBehaviour
{
    private Stack<Action> _actionStack = new(); // 되감기 힌트

    private Dictionary<GameObject, int> dict = new();
    private Dictionary<string, int> dict2 = new();
    private Dictionary<string, GameObject> dict3 = new();

    private HashSet<float> _hashSet = new();

    [SerializeField] private GameObject _player;
    [SerializeField] private GameObject _turret;   

    private void Start()
    {
        _hashSet.Add(5f);
        _hashSet.Add(3.5f);
        _hashSet.Add(2.6f);
        _hashSet.Add(90.5f);

        if(_hashSet.Contains(5f))
        {
            Debug.Log("5f 들어있음");
        }

        Debug.Log(_hashSet.Count);

        

        //dict3.Add("aaa", new GameObject());

        //dict2.Add("희희", 10);
        //dict2.Add("하하", 20);
        //dict2.Add("호호", 30);
        //dict2.Add("허허", 40);

        //Debug.Log(dict2["희희"]);
        //Debug.Log(dict2["하하"]);


        // 키 값이 GameObject일 때
        //dict[_player] = 5;
        ////dict.Add(_player, 10); // 중복 키 추가시도시 에러 발생

        //dict.Add(_turret, 99);

        //if (dict.ContainsKey(_player))
        //{
        //    Debug.Log(dict[_player]);
        //}

        //int result;
        //Debug.Log(dict.TryGetValue(_player, out result));
        //Debug.Log(result);

        //// 키 조회하고 추가하기
        ////if(!dict.ContainsKey(_player))
        ////{
        ////    dict[_player] = 10;
        ////}
        ////else
        ////{
        ////    Debug.Log("키 중복");
        ////}

        //// TryAdd 사용하기
        ////if (dict.TryAdd(_player,10))
        ////{
        ////    Debug.Log("10 추가 성공");
        ////}
        ////else
        ////{
        ////    Debug.Log("10 추가 실패");
        ////}


        //Debug.Log(dict[_player]);
    }
}
