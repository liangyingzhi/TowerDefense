using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waypoints : MonoBehaviour
{
    public static Waypoints Instance { get; private set; }     //单例模式
    // Start is called before the first frame update
    private List<Transform> waypointList;
    private void Awake()
    {
        // 单例安全检查
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Init();
    }
  
    private void Init()
    {

        //通过GetComponentsInChildren接收子集元素组成的数组
        Transform[] transforms = transform.GetComponentsInChildren<Transform>();
        //创建列表，把数组元素传递过去
        waypointList = new List<Transform>(transforms);
        //把母集元素删掉，母集为空元素
        waypointList.RemoveAt(0);
    }
    public int GetLength()    //判断终点
       {
        return waypointList.Count;
        }

     public Vector3 GetWaypoint(int index)    //给出下一个点的位置（x,y,z）
       {
        return waypointList[index].position;
        }

}
