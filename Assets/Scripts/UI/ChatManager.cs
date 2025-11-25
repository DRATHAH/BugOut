using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using NUnit.Framework;

public class ChatManager : NetworkBehaviour
{
    #region Singleton
    private static ChatManager _singleton;
    public static ChatManager instance
    {
        get => _singleton;
        private set
        {
            if (_singleton == null)
            {
                _singleton = value;
                DontDestroyOnLoad(value);
            }
            else if (_singleton != value)
            {
                Debug.Log($"{nameof(ChatManager)} instance already exists, destoying duplicate");
                Destroy(value.gameObject);
            }
        }
    }

    private void Awake()
    {
        instance = this;
    }
    #endregion

    public InputActionReference enterButton;
    public TMP_InputField chatField;
    public PlayerInput player;
    public Transform chatLog;
    public GameObject messagePrefab;
    [Tooltip("How tall the message log needs to be before showing the scrollbar")]
    public float showScrollHeight = 150;
    [Tooltip("How tall the message log needs to be before deleting messages")]
    public float maxHeight = 300;
    public ScrollRect scrollView;
    public Scrollbar scrollBar;

    bool isChatOpen = false;
    float currentMessageHeight = 0;
    List<GameObject> chatMessages = new List<GameObject>();

    private void Start()
    {
        // Subscribe these methods to the enter button being pressed
        enterButton.action.performed += ToggleChat;
        enterButton.action.performed += SendChat;

        // Formats the chat log in case there are any messages already
        LayoutRebuilder.ForceRebuildLayoutImmediate(chatLog.GetComponent<RectTransform>());
        scrollView.vertical = false;
        scrollBar.interactable = false;

        if (PlayerStateManager.instance.localPlayer)
        {
            Initialize();
        }
    }

    public override void OnDestroy()
    {
        // Unsubscribe these methods to the enter button being pressed
        enterButton.action.performed -= ToggleChat;
        enterButton.action.performed -= SendChat;
    }

    public void Initialize()
    {
        foreach (GameObject chat in chatMessages)
        {
            // Remove deleted message and subtract its height from the current message height
            currentMessageHeight -= chat.GetComponent<RectTransform>().rect.height;
            GameObject toDestroy = chat;
            Destroy(toDestroy);
        }
        chatMessages.Clear();
    }

    public void SendChat(InputAction.CallbackContext ctx)
    {
        if (chatField.isFocused && isChatOpen)
        {
            // Get the text in the chat box
            if (!chatField.text.Equals(""))
            {
                string message = "";
                if (player)
                {
                    message = "<color=#e8911e>" + player.GetComponent<PlayerController>().NetworkBehaviourId + "</color>: " + chatField.text;
                }
                else
                {
                    message = "<color=#e8911e>Guest</color>: " + chatField.text;
                }

                // Send the message to the server
                SendServerNewChatMessageServerRpc(message);
            }
            chatField.text = "";
            CloseChat();
        }
    }

    void ToggleChat(InputAction.CallbackContext ctx)
    {
        if (!chatField.isFocused && !isChatOpen)
        {
            OpenChat();
        }
    }

    public void OpenChat()
    {
        if (player)  // Disable player movement while typing
        {
            player.enabled = false;
        }
        isChatOpen = true;

        // Activates and selects the input field upon pressing enter, so the player can start typing
        chatField.ActivateInputField();
        chatField.Select();
    }

    public void CloseChat()
    {
        isChatOpen = false;
        if (player) // Allow player to move again
        {
            player.enabled = true;
        }
        StartCoroutine(DeselectChat());
    }

    // Deselects the chat box upon hitting enter
    IEnumerator DeselectChat()
    {
        yield return new WaitForEndOfFrame();
        EventSystem.current.SetSelectedGameObject(null);
    }

    // On the client side, make the actual chat message game object
    [ClientRpc]
    void SpawnNewChatMessageClientRpc(string msgToSend)
    {
        // Create the new message game object
        GameObject msg = Instantiate(messagePrefab, chatLog);
        TMP_Text msgText = msg.GetComponent<TMP_Text>();
        msgText.text = msgToSend;
        chatMessages.Add(msg);

        LayoutRebuilder.ForceRebuildLayoutImmediate(chatLog.GetComponent<RectTransform>()); // reformats the chat log to account for the new message

        currentMessageHeight += msg.GetComponent<RectTransform>().rect.height;

        // Activate the scroll bar once there are enough messages to scroll through
        if (currentMessageHeight > showScrollHeight)
        {
            scrollBar.interactable = true;
            scrollView.vertical = true;
        }

        // Delete the oldest messages if log size exceeds max size
        bool correctHeight = false;
        while (!correctHeight) // Continue this until the chat log is the right height
        {
            if (currentMessageHeight > maxHeight)
            {
                // Remove deleted message and subtract its height from the current message height
                currentMessageHeight -= chatMessages[0].GetComponent<RectTransform>().rect.height;
                GameObject toDestroy = chatMessages[0];
                chatMessages.RemoveAt(0);
                Destroy(toDestroy);
            }
            else
            {
                correctHeight = true;
            }
        }
    }

    [ServerRpc(RequireOwnership = false)]
    void SendServerNewChatMessageServerRpc(string msgToSend)
    {
        // Once the client sends their chat message to the server, have the server send it to all clients
        SpawnNewChatMessageClientRpc(msgToSend);
    }
}
