using UnityEngine;
using System.Collections;

public class BossZoneController : MonoBehaviour
{
    [Header("Settings")]
    public BossGate[] zoneGates; // Danh sách tường chắn
    public GameObject bossPrefab;
    public Transform spawnPoint;
    public float startDelay = 1f;

    [Header("State")]
    private bool isZoneActive = false;
    private GameObject currentBoss;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isZoneActive) return;

        if (other.CompareTag("Player"))
        {
            StartCoroutine(StartBossBattle());
        }
    }

    IEnumerator StartBossBattle()
    {
        isZoneActive = true;

        // 1. Đóng các tường chắn
        if (zoneGates != null)
        {
            foreach (var gate in zoneGates)
            {
                if (gate != null) gate.Close();
            }
        }

        yield return new WaitForSeconds(startDelay);

        // 2. Spawn Boss
        if (bossPrefab != null && spawnPoint != null)
        {
            currentBoss = Instantiate(bossPrefab, spawnPoint.position, Quaternion.identity);
            
            // Đăng ký sự kiện chết
            EnemyBase bossScript = currentBoss.GetComponent<EnemyBase>();
            if (bossScript != null)
            {
                bossScript.OnDeath += HandleBossDefeated;
            }
        }
        else
        {
            Debug.LogError("BossPrefab or SpawnPoint is missing!");
        }
    }

    void HandleBossDefeated()
    {
        StartCoroutine(EndBossBattle());
    }

    IEnumerator EndBossBattle()
    {
        yield return new WaitForSeconds(2f); // Đợi một chút sau khi boss chết

        // 3. Mở các tường chắn
        if (zoneGates != null)
        {
             foreach (var gate in zoneGates)
            {
                if (gate != null) gate.Open();
            }
        }

        // Tắt Script này để không kích hoạt lại
        this.enabled = false;
        GetComponent<Collider2D>().enabled = false;
    }
}
