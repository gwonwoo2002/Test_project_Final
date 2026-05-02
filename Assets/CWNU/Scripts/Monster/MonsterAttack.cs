using UnityEngine;

// 몬스터 오브젝트에 부착. Collider는 IsTrigger 체크 필요.
// Player 오브젝트에 Tag: "Player" 설정 필요.
public class MonsterAttack : MonoBehaviour
{
    public float damage = 50f;
    public float attackCooldown = 1.5f;

    private float _cooldownTimer;
    private MonsterAI _ai;

    void Awake()
    {
        _ai = GetComponent<MonsterAI>();
    }

    void Update()
    {
        if (_cooldownTimer > 0f)
            _cooldownTimer -= Time.deltaTime;
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (_cooldownTimer > 0f) return;
        if (_ai == null || _ai.CurrentState != MonsterAI.State.Attack) return;

        PlayerStats.Instance?.TakeHit();
        other.GetComponent<PlayerController>()?.GetStunned(1f);
        _cooldownTimer = attackCooldown;
    }
}
