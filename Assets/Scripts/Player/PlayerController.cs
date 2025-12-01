using System.Collections.Generic;
using System.Collections;
using Unity.Cinemachine;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : NetworkBehaviour
{
    [Tooltip("Speed at which player normally walks")]
    public float speed = 1;
    [Tooltip("Speed at which player sneaks")]
    public float sneakSpeed = 0.4f;
    [Tooltip("Amount of bugs the player can catch at once")]
    public int bugCatchNum = 1;
    [Tooltip("How far the player will detect obstacles (higher = detects obstacles sooner)")]
    public float collisionOffset = 0.05f;
    [Tooltip("Layer that player will detect obstacles on")]
    public ContactFilter2D movementFilter;
    [Tooltip("Layer that player will detect bugs on")]
    public ContactFilter2D bugFilter;
    public Transform netHitbox;
    [Tooltip("The InputActionReference for the player's mouse")]
    public InputActionReference mouseInput;
    public bool isSneaking = false;

    [SerializeField] private SoundManager soundManager;

    // Multiplayer syncing
    public NetworkVariable<bool> IsFlipped = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
        );
    public NetworkVariable<bool> IsSneaking = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
        );
    public NetworkVariable<int> CurrentScene = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
        );

    Vector2 movementInput;
    Rigidbody2D rb;
    Animator animator;
    SpriteRenderer spriteRenderer;
    List<RaycastHit2D> castCollisions = new List<RaycastHit2D>();

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        netHitbox.gameObject.SetActive(false);

        spriteRenderer.flipX = IsFlipped.Value;
        isSneaking = IsSneaking.Value;
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            gameObject.GetComponent<PlayerInput>().enabled = false;
        }
        else
        {
            RequestSceneChangeServerRpc(SceneManager.GetActiveScene().buildIndex);
            ChatManager.instance.player = gameObject.GetComponent<PlayerInput>();
            PlayerStateManager.instance.PlayerJoin(this, NetworkObjectId);
            UpdateScene();
        }

        IsFlipped.OnValueChanged += UpdateVisual;
        IsSneaking.OnValueChanged += UpdateSneaking;

        base.OnNetworkSpawn();
    }

    public override void OnNetworkDespawn()
    {
        PlayerStateManager.instance.PlayerLeave(this, PlayerStateManager.instance.players.IndexOf(this));

        base.OnNetworkDespawn();
    }

    private void Update()
    {
        if (isSneaking) // Makes the net face the direction of the mouse
        {
            Vector2 mousePos = mouseInput.action.ReadValue<Vector2>(); // Get mouse position variable in InputActions
            Vector3 mouse = Camera.main.ScreenToWorldPoint(mousePos); // Convert position to world coordinates
            float mouseX = mouse.x - netHitbox.position.x;
            float mouseY = mouse.y - netHitbox.position.y;
            float angle = (180 / Mathf.PI) * Mathf.Atan2(mouseY, mouseX); // Get degrees needed to rotate the net to face the cursor
            netHitbox.rotation = Quaternion.Euler(0, 0, angle); // Rotate the net
        }
    }

    private void FixedUpdate()
    {
        if (IsOwner)
        {
            if (isSneaking)
            {
                if (netHitbox.rotation.z >= 0.725 || netHitbox.rotation.z <= -0.725)
                {
                    spriteRenderer.flipX = true;
                    IsFlipped.Value = true;
                }
                else
                {
                    spriteRenderer.flipX = false;
                    IsFlipped.Value = false;
                }
            }

            if (movementInput != Vector2.zero)
            {
                // Set direction to movement direction
                if (movementInput.x > 0 && !isSneaking)
                {
                    spriteRenderer.flipX = false;
                    IsFlipped.Value = false;
                }
                else if (movementInput.x < 0 && !isSneaking)
                {
                    spriteRenderer.flipX = true;
                    IsFlipped.Value = true;
                }


                bool success = TryMove(movementInput);
                if (!success)
                {
                    success = TryMove(new Vector2(movementInput.x, 0)); // Try sliding left/right
                    if (!success)
                    {
                        success = TryMove(new Vector2(0, movementInput.y)); // Try sliding up/down
                    }
                }
                if (IsOwner)
                {
                    animator.SetBool("isMoving", success); // Plays walking animation
                }
            }
            else if (IsOwner)
            {
                animator.SetBool("isMoving", false);
            }
        }
    }

    public void UpdateVisual(bool oldValue, bool newValue)
    {
        if (!IsOwner)
        {
            spriteRenderer.flipX = newValue;
        }
    }
    public void UpdateSneaking(bool oldValue, bool newValue)
    {
        if (!IsOwner)
        {
            isSneaking = newValue;
        }
    }
    public void UpdateScene()
    {
        if (IsOwner)
        {
            Debug.Log("update");
            CinemachineCamera newCam = FindAnyObjectByType<CinemachineCamera>();
            PlayerStateManager.instance.cam = newCam;
            newCam.Follow = transform;

            ChatManager.instance.Initialize();

            if (BugSpawnPosition.instance != null)
            {
                Debug.Log("bug spawn");
                BugSpawnPosition.instance.RequestBugManagerServerRpc(CurrentScene.Value, NetworkObjectId);
            }
        }
    }

    private bool TryMove(Vector2 direction)
    {
        if (direction != Vector2.zero)
        {
            int count = rb.Cast(direction, movementFilter, castCollisions, speed * Time.fixedDeltaTime + collisionOffset); // Makes a raycast to make sure nothing blocks the player in the direction
            if (count == 0)
            {
                if (!isSneaking)
                {
                    rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);
                    animator.SetFloat("runMultiplier", speed / speed);
                }
                else
                {
                    rb.MovePosition(rb.position + direction * sneakSpeed * Time.fixedDeltaTime);
                    animator.SetFloat("runMultiplier", sneakSpeed / speed);
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    void OnMove(InputValue movementValue) // Gets movement information (whether a button is pressed or not)
    {
        movementInput = movementValue.Get<Vector2>();
    }

    void OnCrouch(InputValue sneakButton) // When the crouch button (ctrl) is pressed, slow move speed and show net
    {
        isSneaking = !isSneaking;
        IsSneaking.Value = isSneaking;
        netHitbox.gameObject.SetActive(!netHitbox.gameObject.activeSelf);
    }

    void OnAttack(InputValue catchButton)
    {
        if (isSneaking)
        {
            Debug.Log("swing");
            animator.SetTrigger("netSwing");
            RaycastHit2D[] hit = new RaycastHit2D[1];
            if (netHitbox.GetComponent<CircleCollider2D>().Raycast(netHitbox.right, bugFilter, hit, netHitbox.GetComponent<CircleCollider2D>().radius) > 0)
            {
                Debug.Log(hit[0].transform.gameObject.name);
                if (hit[0].transform.GetComponent<Catchable>())
                {
                    Catchable bugCatch = hit[0].transform.GetComponent<Catchable>();
                    if (bugCatch.canCatch && Inventory.instance.Add(bugCatch.bug))
                    {
                        hit[0].transform.GetComponent<Catchable>().Catch();
                        soundManager.PlaySound(2);
                    }
                }
            }
        }
    }

    [ServerRpc (RequireOwnership = false)]
    public void RequestSceneChangeServerRpc(int sceneIndex)
    {
        Debug.Log("requested");
        CurrentScene.Value = sceneIndex;
    }
}
