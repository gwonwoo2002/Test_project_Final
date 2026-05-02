using UnityEngine;

// 끝방 입구 오브젝트에 부착.
// Collider IsTrigger 체크 필요.
// monsterRespawn 필드에 MonsterRespawn 오브젝트 연결.
public class EndRoomTrigger : MonoBehaviour
{
    public MonsterRespawn monsterRespawn;

    private bool triggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (!triggered && other.CompareTag("Player"))
        {
            triggered = true;
            monsterRespawn?.TriggerRespawn();
            Debug.Log("[EndRoomTrigger] Player entered end room - 10초 후 리스폰");
        }
    }

    // 끝방에서 나가면 다시 트리거 가능하도록 리셋
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            triggered = false;
    }
}
