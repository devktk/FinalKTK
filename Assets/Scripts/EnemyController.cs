using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EnemyController : MonoBehaviour
{
    public float health;
    public float maxhealth;
    public Animator anim;
    public Image hpBar;
    public TMP_Text hpText;

    public float attackTime = 2f;
    public PlayerController playerController;
    public ProjectileSpawner spawner;
    public bool isAlive = true;
    public UIManager manager;
    public GameObject particlePrefab;
    public Coroutine attackRoutine;

    private void Start()
    {
        health = maxhealth;
        hpText.text = health.ToString();
        
        attackRoutine = StartCoroutine(AttackAnim());
    }
    public void Hurt()
    {
        health -= 20;
        health = Mathf.Clamp(health, 0, maxhealth);
        hpBar.fillAmount = health / maxhealth;
        hpText.text = health.ToString();
        if (health <= 0)
        {
            StopCoroutine(attackRoutine);
            anim.Play("Death");
            isAlive = false;
            manager.gameMusic.SetActive(false);
        }
        else
        {
            anim.Play("Hurt");
        }
        GameObject vfx = Instantiate(particlePrefab, new Vector3(7f, -1.15f, 0), Quaternion.identity);
        Destroy(vfx, 1f);
    }

    public void ReturnToIdle()
    {
        anim.Play("Idle");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("DamageArea"))
        {
            Hurt();
        }
    }
    public IEnumerator AttackAnim()
    {
        while (playerController.isAlive && isAlive)
        {
            float coolDown = Random.Range(0.5f, 1.5f);
            yield return new WaitForSeconds(coolDown);
    
        anim.Play("Attack");
        }
    }

    public void Spawn()
    {
        Instantiate(spawner.projectilePrefab, new Vector3(5f, Random.Range(spawner.minHeight, spawner.maxHeight), 0), Quaternion.identity);
    }

    public void FreezeTime()
    {
        Time.timeScale = 0f;
    }

}
