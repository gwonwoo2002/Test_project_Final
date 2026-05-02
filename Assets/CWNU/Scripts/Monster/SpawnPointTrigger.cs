using UnityEngine;

// 각 SpawnPoint 오브젝트에 부착.
// Collider IsTrigger 체크 필요.
// Player Tag: "Player" 설정 필요.
public class SpawnPointTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            MonsterRespawn.Instance?.SpawnAtRandom();
            DisableAllSpawnPoints();
        }
    }

    void DisableAllSpawnPoints()
    {
        SpawnPointTrigger[] allSpawnPoints = FindObjectsByType<SpawnPointTrigger>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (SpawnPointTrigger sp in allSpawnPoints)
        {
            sp.GetComponent<Collider>().enabled = false;
            sp.enabled = false;
        }
    }
}
