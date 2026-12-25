using UnityEngine;

public class ProjectileMovement : MonoBehaviour
{
    public float projectileSpeed = 10f;

    private void Start()
    {
        Destroy(gameObject, 2f);
    }
    private void Update()
    {
        transform.position += Vector3.left * projectileSpeed * Time.deltaTime;
    }

    
}
