using System.Collections;
using TMPro;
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

    private void Start()
    {
        health = maxhealth;
        hpText.text = health.ToString();
        
        StartCoroutine(AttackAnim());
    }
    public void Hurt()
    {
        health -= 20;
        health = Mathf.Clamp(health, 0, maxhealth);
        hpBar.fillAmount = health / maxhealth;
        hpText.text = health.ToString();
        if (health <= 0)
        {
            anim.Play("Death");
            isAlive = false;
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

    private IEnumerator AttackAnim()
    {
        anim.Play("Attack");
        yield return new WaitForSeconds(attackTime);
    }

    public void Spawn()
    {
        Instantiate(spawner.projectilePrefab, new Vector3(5f, Random.Range(spawner.minHeight, spawner.maxHeight), 0), Quaternion.identity);
    }

    public void FreezeTime()
    {
        Time.timeScale = 0f;
        manager.gameMusic.SetActive(false);
    }

}
