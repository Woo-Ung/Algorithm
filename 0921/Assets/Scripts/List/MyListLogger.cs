using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyListLogger : MonoBehaviour
{
    private void Start()
    {
        RunOperations();
    }

    private void RunOperations()
    {
        MyList<string> monsters = new MyList<string>();

        // 슬라임을 Add하고 LogStep("슬라임 넣기", monsters)를 부릅니다.
        monsters.Add("슬라임");
        LogStep("슬라임 넣기", monsters);
        // 고블린을 Add하고 LogStep("고블린 넣기", monsters)를 부릅니다.
        monsters.Add("고블린");
        LogStep("고블린 넣기", monsters);
        // 오크를 Add하고 LogStep("오크 넣기", monsters)를 부릅니다.  
        monsters.Add("오크");
        LogStep("오크 넣기", monsters);
        // 트롤을 Add하고 LogStep("트롤 넣기", monsters)를 부릅니다.  
        monsters.Add("트롤");
        LogStep("트롤 넣기", monsters);
        // 드래곤을 Add하고 LogStep("드래곤 넣기", monsters)를 부릅니다.  
        monsters.Add("드래곤");
        LogStep("드래곤 넣기", monsters);
        // 1번 자리에 늑대를 Insert하고 LogStep("1번 자리에 늑대 넣기", monsters)를 부릅니다.
        monsters.Insert(1, "늑대");
        LogStep("1번 자리에 늑대 넣기", monsters);
        // 오크의 번호를 IndexOf로 찾아 LogIndex("오크 찾기", 찾은 번호)를 부릅니다.          
        LogIndex("오크 찾기", monsters.IndexOf("오크"));
        // 리치가 들어 있는지 Contains로 확인해 LogBool("리치가 들어 있는가", 확인한 값)을 부릅니다.
        LogBool("리치가 들어 있는가", monsters.Contains("리치"));
        // 고블린을 Remove하고 LogBool("고블린 지우기", 돌려받은 값)을 부릅니다.  
        LogBool("고블린 지우기", monsters.Remove("고블린"));
        // 이어서 LogStep("고블린 지운 뒤", monsters)를 부릅니다.
        LogStep("고블린 지운 뒤", monsters);
        // 0번 자리를 RemoveAt하고 LogStep("0번 자리 지우기", monsters)를 부릅니다.  
        monsters.RemoveAt(0);
        LogStep("0번 자리 지우기", monsters);
        // Clear로 비우고 LogStep("비우기", monsters)를 부릅니다.  
        monsters.Clear();
        LogStep("비우기", monsters);
    }

    private void LogStep(string label, MyList<string> monsters)
    {
        Debug.Log($"MyListLogger: {label} / 개수 {monsters.Count} / 칸 수 {monsters.Capacity} / 내용 {monsters.ToText()}");
    }

    private void LogIndex(string label, int index)
    {
        Debug.Log($"MyListLogger: {label} / 번호 {index}");
    }

    private void LogBool(string label, bool value)
    {
        Debug.Log($"MyListLogger: {label} / 결과 {value}");
    }
}

// 선택 과제
//1.
//Capacity: 0
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:11)

//Capacity: 4
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:13)

//Capacity: 4
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:15)

//Capacity: 4
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:17)

//Capacity: 4
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:19)

//Capacity: 8
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:21)

//Capacity: 8
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:23)

//Capacity: 8
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:25)

//Capacity: 8
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:27)

//Capacity: 16
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:29)

//Capacity: 16
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:31)

// 0일 때 4로 늘어나고, 4에서 8, 8에서 16으로 늘어나 MyList<T>의 두 배 규칙과 같습니다.

//2.
//Count: 0 // Capacity : 8
//UnityEngine.Debug:Log(object)
//ListTest: Start()(at Assets / Scripts / ListTest.cs:23)

//Count: 0 // Capacity : 8
//UnityEngine.Debug:Log(object)
//MyListLogger: RunOperations()(at Assets / Scripts / MyListLogger.cs:28)
//MyListLogger: Start()(at Assets / Scripts / MyListLogger.cs:9)

// 결과가 같습니다.

//3.
//LinkedListNode<string> current = list2.First;
//for (int i = 0; i < 2; i++)
//{
//    current = current.Next;
//}
//Debug.Log(current.Value);

// LinkedList<string>에서는 리스트의 맨 처음 값을 변수로 저장한뒤 for문으로 .Next를 통해 인덱스만큼 이동했습니다.
// List는 Index가 존재하는 반면, LinkedList에는 index가 존재하지 않기 때문입니다.