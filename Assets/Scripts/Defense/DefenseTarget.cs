using UnityEngine;

/// <summary>
/// 防守目标（水晶/基地）。有血量，受到伤害会扣血，血量为 0 时触发失败。
/// 在 Unity 里：建一个空物体或 3D 物体，挂上这个脚本即可。
/// </summary>
public class DefenseTarget : MonoBehaviour
{
    [Header("血量设置")]
    [Tooltip("当前血量")]
    public float currentHealth = 100f;

    [Tooltip("最大血量（用于后续做血条 UI）")]
    public float maxHealth = 100f;

    [Header("调试")]
    [Tooltip("是否在控制台打印受伤/死亡信息")]
    public bool logToConsole = true;

    /// <summary>目标是否已死亡（血量为 0）</summary>
    public bool IsDead => currentHealth <= 0f;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    /// <summary>
    /// 受到伤害时调用。由敌人碰撞或其它脚本调用。
    /// </summary>
    public void TakeDamage(float damage)
    {
        if (IsDead) return;

        currentHealth -= damage;
        if (currentHealth < 0f) currentHealth = 0f;

        if (logToConsole)
            Debug.Log($"[DefenseTarget] 受到伤害 {damage}，剩余血量 {currentHealth}");

        if (IsDead)
            OnDeath();
    }

    /// <summary>
    /// 血量归零时调用。后续可在这里弹出失败 UI、播放音效等。
    /// </summary>
    private void OnDeath()
    {
        if (logToConsole)
            Debug.Log("[DefenseTarget] 防守目标被摧毁，游戏失败！");

        // 后续：触发游戏失败事件、显示失败 UI、停止生成敌人等
        // 暂时先只在控制台输出，方便你测试
    }
}
