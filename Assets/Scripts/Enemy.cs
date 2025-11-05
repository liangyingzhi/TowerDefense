using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private int pointIndex = 0;
    private Vector3 targetPosition = Vector3.zero;
    public float speed = 4;
    private bool isDead = false; // 添加死亡标记

    void Start()
    {
        targetPosition = Waypoints.Instance.GetWaypoint(pointIndex);
    }

    void Update()
    {
        if (isDead) return; //如果已死亡，不执行任何操作
        // 关键修改：添加 Space.World 参数
        transform.Translate((targetPosition - transform.position).normalized * speed * Time.deltaTime, Space.World);

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            MoveNextPoint();
        }
    }

    private void MoveNextPoint()
    {
        pointIndex++;
        if (pointIndex >= (Waypoints.Instance.GetLength() ))
        {
            Die(); 
            return;
        }
        targetPosition = Waypoints.Instance.GetWaypoint(pointIndex);
    }

    void Die()
    {
        if (isDead) return; //  防止重复调用

        isDead = true; //  标记为已死亡
        if (EnemySpawner.Instance != null)//添加的安全检查
        {
            EnemySpawner.Instance.DecreateEnemyCount();
        }
        Destroy(gameObject);
    }
}
