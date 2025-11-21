using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class Catchable : NetworkBehaviour
{
    public Bug bug;
    [Tooltip("The fastest timeb efore a bug can fly away if the player is near")]
    public float timerMin = 2f;
    [Tooltip("The longest time before a bug can fly away if the player is near")]
    public float timerMax = 5f;
    public ParticleSystem catchParticles;
    public GameObject fleeParticles;
    public bool canCatch = true;
    public BugSpawner parentSpawner;
    public NetworkVariable<bool> wasCaught = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
        );

    bool hasPlayer;
    PlayerController player;
    float fleeTimer = 0;
    public float timeBeforeFlee;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeBeforeFlee = Random.Range(timerMin, timerMax);
        wasCaught.OnValueChanged += UpdateVisuals;
    }

    public void Initialize(Bug setBug, float minTime, float maxTime, BugSpawner spawner)
    {
        bug = setBug;
        parentSpawner = spawner;
        timerMin = minTime;
        timerMax = maxTime;
        GetComponent<SpriteRenderer>().sprite = bug.icon;

        timeBeforeFlee = Random.Range(timerMin, timerMax);
    }

    // Update is called once per frame
    void Update()
    {
        if (hasPlayer)
        {
            if (player.isSneaking)
            {
                fleeTimer += Time.deltaTime;
            }
            else
            {
                fleeTimer = timeBeforeFlee;
            }
        }

        if (fleeTimer >= timeBeforeFlee && canCatch)
        {
            canCatch = false;
            Debug.Log("Flew away!");
            StartCoroutine(FleeRoutine());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.GetComponent<PlayerController>())
        {
            hasPlayer = true;
            player = collision.transform.GetComponent<PlayerController>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.GetComponent<PlayerController>())
        {
            hasPlayer = false;
            player = null;
            fleeTimer = 0;
        }
    }

    public void Catch()
    {
        if (!wasCaught.Value)
        {
            CaughtServerRpc();
            wasCaught.Value = true;
            canCatch = false;
            StartCoroutine(CatchRoutine());
        }
    }

    private IEnumerator FleeRoutine()
    {
        GetComponent<SpriteRenderer>().enabled = false;
        fleeParticles.SetActive(true);
        Debug.Log("Flew away!");
        yield return new WaitForSeconds(catchParticles.main.duration);
        DestroyBugServerRpc();
    }

    private IEnumerator CatchRoutine()
    {
        Debug.Log("Caught " + bug.name + "!");
        catchParticles.Play();
        GetComponent<SpriteRenderer>().enabled = false;
        yield return new WaitForSeconds(catchParticles.main.duration);
        DestroyBugServerRpc();
    }

    [ServerRpc(RequireOwnership = false)]
    void DestroyBugServerRpc()
    {
        if (parentSpawner)
        {
            parentSpawner.hasBug = false;
        }
        GetComponent<NetworkObject>().Despawn();
    }

    void UpdateVisuals(bool oldVal, bool newVal)
    {
        if (newVal)
        {
            catchParticles.Play();
            GetComponent<SpriteRenderer>().enabled = false;
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void CaughtServerRpc()
    {
        if (!wasCaught.Value)
        {
            wasCaught.Value = true;
        }
    }
}
