using UnityEngine;

/// <summary>
/// 敌人：朝防守目标移动，碰到目标时对目标造成伤害。
/// 在 Unity 里：建一个 3D 物体（如 Cube），挂上这个脚本；加 Collider（勾选 Is Trigger）；加 Rigidbody 并勾选 Is Kinematic；
/// 在 Inspector 里把「防守目标」拖到 target 上。
/// </summary>
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class Enemy : MonoBehaviour
{
    [Header("目标")]
    [Tooltip("要攻击的防守目标，从 Hierarchy 里把 DefenseTarget 所在物体拖到这里")]
    public DefenseTarget target;

    [Header("移动")]
    [Tooltip("移动速度")]
    public float moveSpeed = 3f;

    [Header("伤害")]
    [Tooltip("碰到目标时，每次造成的伤害")]
    public float damagePerHit = 10f;

    [Tooltip("碰到目标后，隔多少秒再造成一次伤害（避免一帧扣很多次）")]
    public float damageInterval = 0.5f;

    private float _lastDamageTime = -999f;
    private bool _loggedNoTarget;

    private void Start()
    {
        // 设为 Kinematic，敌人只靠脚本移动，不被物理撞飞
        var rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    private void Update()
    {
        if (target == null)
        {
            // 只打印一次，方便排查「敌人不动」
            if (!_loggedNoTarget)
            {
                Debug.LogWarning("[Enemy] 没有设置 Target，敌人不会移动！请在 SpawnPoint 的 Simple Wave Spawner 里把「Defense Target」拖上去。", this);
                _loggedNoTarget = true;
            }
            return;
        }
        if (target.IsDead) return;

        // 朝目标移动
        Vector3 dir = (target.transform.position - transform.position);
        dir.y = 0f;
        float distance = dir.magnitude;
        if (distance < 0.01f)
        {
            if (!_loggedNoTarget)
            {
                Debug.LogWarning("[Enemy] 敌人和防守目标几乎在同一位置，无法移动。请把 Hierarchy 里 SpawnPoint 拖远一些（例如 X=8）。", this);
                _loggedNoTarget = true;
            }
            return;
        }
        dir /= distance;
        transform.position += dir * (moveSpeed * Time.deltaTime);
    }

    /// <summary>
    /// 与防守目标碰撞时由 Unity 自动调用。需要在目标物体上也有 Collider，且至少一方勾选 Is Trigger 时用 OnTriggerStay。
    /// 若不用 Trigger，用 OnCollisionStay，并在下面把 OnTriggerStay 换成 OnCollisionStay。
    /// </summary>
    private void OnTriggerStay(Collider other)
    {
        if (target == null || target.IsDead) return;

        var defense = other.GetComponent<DefenseTarget>();
        if (defense == null) return;

        if (Time.time - _lastDamageTime < damageInterval) return;
        _lastDamageTime = Time.time;
        defense.TakeDamage(damagePerHit);
    }
}
