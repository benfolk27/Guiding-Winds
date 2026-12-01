using UnityEngine;
using System.Collections;

public class RespawnTimer : MonoBehaviour
{
    public float respawnTime = 10f;

    public void TriggerRespawn(GameObject enemy)
    {
        enemy.SetActive(false);
        StartCoroutine(WaitForRespawn(enemy));
    }
    
    private IEnumerator WaitForRespawn(GameObject enemy)
    {
        yield return new WaitForSeconds(respawnTime);
        enemy.transform.SetPositionAndRotation(transform.position, transform.rotation);
        HealthBar healthBar = enemy.GetComponent<HealthBar>();
        healthBar.slider.value = healthBar.max;
        enemy.SetActive(true);
        enemy.GetComponent<EnemyController>().GoToClosestPatrolPoint();
    }
}
