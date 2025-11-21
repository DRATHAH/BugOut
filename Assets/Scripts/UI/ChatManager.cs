using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ChatManager : NetworkBehaviour
{
    #region Singleton
    public static ChatManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than one instance of Chat Manager found!");
            return;
        }
        instance = this;
    }

    #endregion

    public InputActionReference enterButton;
    public TMP_InputField chatField;
    public PlayerInput player;
    public Transform chatLog;
    public GameObject messagePrefab;
    public float maxHeight = 136;

    bool isChatOpen = false;

    private void Start()
    {
        // Subscribe these methods to the enter button being pressed
        enterButton.action.performed += ToggleChat;
        enterButton.action.performed += SendChat;

        // Formats the chat log in case there are any messages already
        LayoutRebuilder.ForceRebuildLayoutImmediate(chatLog.GetComponent<RectTransform>());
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

                if (!IsServer)
                {
                    // If player is not the host, send the message to the server
                    SendServerNewChatMessageServerRpc(message);
                }
                else
                {
                    SpawnNewChatMessageClientRpc(message); // Send text to the client
                }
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
        Debug.Log("select");

        // Activates and selects the input field upon pressing enter, so the player can start typing
        chatField.ActivateInputField();
        chatField.Select();
    }

    public void CloseChat()
    {
        Debug.Log("close");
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
        GameObject msg = Instantiate(messagePrefab, chatLog);
        TMP_Text msgText = msg.GetComponent<TMP_Text>();
        msgText.text = msgToSend;
        LayoutRebuilder.ForceRebuildLayoutImmediate(chatLog.GetComponent<RectTransform>()); // reformats the chat log to account for the new message
    }

    [ServerRpc(RequireOwnership = false)]
    void SendServerNewChatMessageServerRpc(string msgToSend)
    {
        // Once the client sends their chat message to the server, have the server send it to all clients
        SpawnNewChatMessageClientRpc(msgToSend);
    }
}
