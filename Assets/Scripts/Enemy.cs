using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    private EnemyCounter enemyCounter;
    
    public int health = 100;

    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;
    public GameObject weaponFlash;
    public float bloom;
    public float fireRate;
    private float lastShotTime = 0f;

    public Material hitMat;

    public AudioClip shootingSFX;

    private Rigidbody rb;
    private Renderer rend;
    private Material originalMaterial;

    //настройки AI 
    public float attackDistance = 5f;

    private NavMeshAgent agent;

    private Transform playerTransform;
    public float maxVisionDistance = 20f;

    void Start()
    {
        enemyCounter = FindAnyObjectByType<EnemyCounter>();
        enemyCounter.RegisterEnemy();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rend = GetComponent<Renderer>();
        originalMaterial = rend.material;

        agent = GetComponent<NavMeshAgent>();
        playerTransform = GameObject.FindWithTag("Player").transform;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (health > 0 && collision.gameObject.CompareTag("Damage"))
        {
            health -= 10;

            if (health <= 0)
            {
                Die();
            }
            else
            {
                StartCoroutine(Blink());
            }
        }
    }

    void Die()
    {
        enemyCounter.EnemyKilled();
        Destroy(gameObject);
    }

    IEnumerator Blink()
    {
        rend.material = hitMat;
        yield return new WaitForSeconds(0.1f);
        rend.material = originalMaterial;
    }

    private void Update()
    {
        if (Time.timeScale == 0 || health <= 0) return;

        Vector3 direction = playerTransform.position - transform.position;
        bool attack = direction.magnitude <= attackDistance &&
            Physics.Raycast(transform.position, direction, out RaycastHit hit, maxVisionDistance) &&
            hit.transform == playerTransform;

        if (agent.isOnNavMesh)
        {
            if (attack) agent.ResetPath();
            else agent.SetDestination(playerTransform.position);
        }

        rb.linearVelocity = Vector3.zero;
        transform.LookAt(new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z));
        if (attack) Shoot();
    }

    private void Shoot()
    {
        if(Time.time > lastShotTime + fireRate)
        {
            Vector3 directionToPlayer = playerTransform.position - transform.position;
            directionToPlayer.Normalize();

            Quaternion bulletRotation = Quaternion.LookRotation(directionToPlayer);

            float maxInaccuracy = 10f;
            float currentInaccuracy = bloom * maxInaccuracy;
            float randomJaw = Random.Range(-currentInaccuracy, currentInaccuracy);
            float randomPitch = Random.Range(-currentInaccuracy, currentInaccuracy);

            bulletRotation *= Quaternion.Euler(randomPitch, randomJaw + 90, 0f);

            AudioManager.Instance.PlaySFX(shootingSFX, 0.5f);

            Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletRotation);
            Instantiate(weaponFlash, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
            lastShotTime = Time.time;
        }
    }
}
