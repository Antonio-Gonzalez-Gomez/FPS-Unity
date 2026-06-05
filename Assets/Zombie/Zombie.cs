using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Zombie : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float chaseSpeed;
    [SerializeField] float chaseDistance;
    [SerializeField] float health;
    [SerializeField] float idlePeriod;
    [SerializeField] float roamDistance;

    private Vector3 homeLocation;
    private NavMeshAgent nma;
    private Animator animator;
    private EnemyCollider[] colliders;
    void Start()
    {
        homeLocation = transform.position;
        nma = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        colliders = GetComponentsInChildren<EnemyCollider>();
        foreach (EnemyCollider collider in colliders) 
        {
            collider.DamageEvent += OnDamageTake;
        }

        idleTimer = idlePeriod;
        isIdling = true;
        animator.SetBool("IsIdle", true);
    }
    public void OnDamageTake(float damage)
    {
        health -= damage;
        if (health <= 0 )
        {
            //Se desactivan las colisiones para evitar que el cadaver reciba o infrinja daño
            foreach (EnemyCollider collider in colliders)
            {
                Destroy(collider.gameObject);
            }
            nma.isStopped = true;
            animator.SetTrigger("TriggerDeath");
        }
    }

    private float idleTimer;
    private bool isIdling;
    private bool isChasing;
    void Update()
    {
        //Si el enemigo persigue al jugador, se continua la persecucion
        if (isChasing) 
        {
            nma.SetDestination(player.position);
            return;
        }

        float playerDistance = Vector3.Distance(transform.position, player.position);
        if (playerDistance <= chaseDistance)
        {
            isChasing = true;
            nma.speed = chaseSpeed;
            animator.SetTrigger("TriggerChase");
            return;
        }

        if (isIdling)
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0)
            {
                TryRoaming();
            }
        }
        else
        {
            //Se comprueba que se ha llegado al destino antes de entrar en estado idle
            if (nma.pathStatus == NavMeshPathStatus.PathComplete && nma.remainingDistance == 0)
            {
                isIdling = true;
                animator.SetBool("IsIdle", true);
                idleTimer = idlePeriod;
                nma.ResetPath();
            }
        }
    }

    private void TryRoaming()
    {
        //Se busca un punto aleatorio alrededor del spawn original
        float incX = Random.Range(-roamDistance, roamDistance);
        float incY = Random.Range(-roamDistance, roamDistance);
        Vector3 possibleDestination = new Vector3(homeLocation.x + incX, homeLocation.y + incY, homeLocation.z);

        NavMeshPath path = new NavMeshPath();
        if (nma.CalculatePath(possibleDestination, path))
        {
            //Si hay un path valido, se desplaza hasta ahi
            nma.SetDestination(possibleDestination);
            isIdling = false;
            animator.SetBool("IsIdle", false);
        }
        else
        {
            //En caso contrario, se prolonga el estado idle para volver a intentarlo mas tarde
            idleTimer = 0.5f;
        }
    }
}
