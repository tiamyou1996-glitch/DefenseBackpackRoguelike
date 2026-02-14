using UnityEngine;

/// <summary>
/// 简单波次生成器：在指定位置生成一波敌人。
/// 把敌人做成 Prefab 后，拖到 enemyPrefab；把防守目标拖到 defenseTarget；在场景里放一个空物体挂本脚本即可。
/// </summary>
public class SimpleWaveSpawner : MonoBehaviour
{
    [Header("引用")]
    [Tooltip("敌人预制体（在 Project 里把带 Enemy 脚本的物体拖成 Prefab，再拖到这里）")]
    public GameObject enemyPrefab;

    [Tooltip("防守目标（挂有 DefenseTarget 的物体）")]
    public DefenseTarget defenseTarget;

    [Header("波次")]
    [Tooltip("这一波生成几个敌人")]
    public int enemyCount = 5;

    [Tooltip("每个敌人之间间隔多少秒生成")]
    public float spawnInterval = 0.8f;

    [Tooltip("是否在游戏开始后自动开始生成")]
    public bool spawnOnStart = true;

    private float _nextSpawnTime;
    private int _spawnedCount;

    private void Start()
    {
        _nextSpawnTime = Time.time;
        _spawnedCount = 0;
        if (!spawnOnStart) _nextSpawnTime = float.MaxValue;
    }

    private void Update()
    {
        if (enemyPrefab == null || defenseTarget == null || defenseTarget.IsDead) return;
        if (_spawnedCount >= enemyCount) return;
        if (Time.time < _nextSpawnTime) return;

        // 在当前位置生成一个敌人
        GameObject go = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        var enemy = go.GetComponent<Enemy>();
        if (enemy != null) enemy.target = defenseTarget;

        _spawnedCount++;
        _nextSpawnTime = Time.time + spawnInterval;
    }
}
