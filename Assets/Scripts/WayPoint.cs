using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WayPoint : MonoBehaviour
{
    public List<Transform> waypointList;

    // Start is called before the first frame update
    void Start()
    {   //创建列表，获得全部子集元素，包含一个母集元素
        Transform[] transforms = transform.GetComponentsInChildren<Transform>();
        waypointList = new List<Transform>(transforms);
        //把母集元素删掉，母集为空元素
        waypointList.RemoveAt(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
