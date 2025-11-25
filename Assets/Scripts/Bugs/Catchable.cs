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
    public NetworkVariable<bool> WasCaught = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
        );
    public NetworkVariable<bool> Fled = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
        );

    bool hasPlayer;
    PlayerController player;
    float fleeTimer = 0;
    public float timeBeforeFlee;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeBeforeFlee = Random.Range(timerMin, timerMax);
        WasCaught.OnValueChanged += RunCatchVisuals;
        Fled.OnValueChanged += RunFleeVisuals;
    }

    public void Initialize(Bug setBug, int rarity, float minTime, float maxTime, BugSpawner spawner)
    {
        bug = setBug;
        parentSpawner = spawner;
        timerMin = minTime;
        timerMax = maxTime;
        bug.rarity = rarity;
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

        if (fleeTimer >= timeBeforeFlee && canCatch && !Fled.Value)
        {
            SignalVisualsServerRpc(false);
            canCatch = false;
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
        if (!WasCaught.Value)
        {
            canCatch = false;
            SignalVisualsServerRpc(true);
            StartCoroutine(CatchRoutine());
        }
    }

    private IEnumerator FleeRoutine()
    {
        yield return new WaitForSeconds(catchParticles.main.duration);
        DestroyBugServerRpc();
    }

    private IEnumerator CatchRoutine()
    {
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

    void RunCatchVisuals(bool oldVal, bool newVal)
    {
        if (newVal)
        {
            Debug.Log("Caught " + bug.name + "!");
            catchParticles.Play();
            GetComponent<SpriteRenderer>().enabled = false;
        }
    }
    void RunFleeVisuals(bool oldVal, bool newVal)
    {
        if (newVal)
        {
            Debug.Log("Flew away!");
            fleeParticles.SetActive(true);
            GetComponent<SpriteRenderer>().enabled = false;
        }
    }

    [ServerRpc(RequireOwnership = false)]
    public void SignalVisualsServerRpc(bool catchSuccess)
    {
        if (!WasCaught.Value && catchSuccess)
        {
            WasCaught.Value = true;
        }
        else if (!Fled.Value && !catchSuccess)
        {
            Fled.Value = true;
        }

        parentSpawner.hasBug = false;
    }

    [ServerRpc(RequireOwnership = false)]
    public void SendDataToClientServerRpc(ulong clientId)
    {
        Debug.Log("sending data");
        SendStateClientRpc(bug.bugId, bug.rarity, transform.position, fleeTimer, new ClientRpcParams
        {
            Send = new ClientRpcSendParams { TargetClientIds = new[] { clientId } },
        });
    }

    [ClientRpc]
    void SendStateClientRpc(int bugId, int rarity, Vector3 pos, float _fleeTimer, ClientRpcParams rpcParams = default)
    {
        Debug.Log("Update bug");
        Bug bugReference = Library.instance.bugs[bugId];
        bug = (Bug)ScriptableObject.CreateInstance(typeof(Bug));
        bug.name = bugReference.name;
        bug.icon = bugReference.icon;
        bug.rarity = rarity;
        bug.desc = bugReference.desc;
        bug.minFleeTime = bugReference.minFleeTime;
        bug.maxFleeTime = bugReference.maxFleeTime;
        bug.bugId = bugReference.bugId;

        GetComponent<SpriteRenderer>().sprite = bug.icon;
        transform.position = pos;
        fleeTimer = _fleeTimer;
    }
}
