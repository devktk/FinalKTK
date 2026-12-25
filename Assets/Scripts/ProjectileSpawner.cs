using System.Collections;
using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    public GameObject projectilePrefab;
    public float projectileSpawnTime = 2f;
    public float minHeight = -2.5f;
    public float maxHeight = 0.5f;
    public Animator anim;
    public EnemyController enemy;
    public PlayerController player;
    public Coroutine spawnRoutine;

    private void Start()
    {
        spawnRoutine = StartCoroutine(SpawnProjectile());
    }

    private IEnumerator SpawnProjectile()
    {
        while (true)
        {
                anim.Play("Projectile_Fly");
                yield return new WaitForSeconds(projectileSpawnTime);
        }
    }

}
