using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance {  get; private set; }

    public Transform startPoint;
    public List<Wave> waveList;

    private int enemyCount = 0;

    private void Awake()
    {
        Instance= this;
    }
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("开始生成敌人...");
        Debug.Log($"waveList数量: {waveList.Count}");

        for (int i = 0; i < waveList.Count; i++)
        {
            Debug.Log($"Wave {i}: enemyPrefab = {(waveList[i].enemyPrefab != null ? "有效" : "NULL!")}");
        }
        StartCoroutine(SpawnEnemy());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnEnemy()
    {
        foreach (Wave wave in waveList)
        {
            for (int i = 0; i < wave.count; i++)
            {
                // 仅添加这一行安全检查
                if (wave.enemyPrefab == null) continue;

                GameObject.Instantiate(wave.enemyPrefab, startPoint.position, Quaternion.identity);
                enemyCount++;
                if (i != wave.count - 1)
                {
                    yield return new WaitForSeconds(wave.rate);
                }
            }

            //  修改这里：添加协程安全退出检查
            while (enemyCount > 0 && this != null)
            {
                yield return null;
            }

            //  添加这一行：如果spawner被销毁就退出
            if (this == null) yield break;
        }
        yield return null;
    }

    public void DecreateEnemyCount()
    {
        if(enemyCount>0)
        {
            enemyCount--;
        }
    }
}
