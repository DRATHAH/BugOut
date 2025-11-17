using System.Collections;
using UnityEngine;

public class Catchable : MonoBehaviour
{
    public Bug bug;
    [Tooltip("The fastest timeb efore a bug can fly away if the player is near")]
    public float timerMin = 2f;
    [Tooltip("The longest time before a bug can fly away if the player is near")]
    public float timerMax = 5f;
    public ParticleSystem catchParticles;
    public bool canCatch = true;

    bool hasPlayer;
    PlayerController player;
    float fleeTimer = 0;
    public float timeBeforeFlee;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
            Debug.Log("Flew away!");
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.root.GetComponent<PlayerController>())
        {
            hasPlayer = true;
            player = collision.transform.root.GetComponent<PlayerController>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.root.GetComponent<PlayerController>())
        {
            hasPlayer = false;
            player = null;
            fleeTimer = 0;
        }
    }

    public void Catch()
    {
        canCatch = false;
        StartCoroutine(CatchRoutine());
    }

    private IEnumerator CatchRoutine()
    {
        catchParticles.Play();
        GetComponent<SpriteRenderer>().enabled = false;
        Debug.Log("Caught " + bug.name + "!");
        yield return new WaitForSeconds(catchParticles.main.duration);
        Destroy(gameObject);
    }
}
