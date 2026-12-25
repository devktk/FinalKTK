using System.Collections;
using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float minHeight = -2.5f;
    public float maxHeight = 0.5f;
    public Animator anim;
    public EnemyController enemy;
    public PlayerController player;
    public Coroutine spawnRoutine;
    public float projectileSpawnTime;

    private void Start()
    {
        spawnRoutine = StartCoroutine(SpawnProjectile());
    }

    private IEnumerator SpawnProjectile()
    {
        while (true)
        {
            
            yield return new WaitForSeconds(projectileSpawnTime);
            anim.Play("Projectile_Fly");
        }
    }

}
