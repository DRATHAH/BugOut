using Unity.Netcode;
using UnityEngine;

public class CameraBrain : NetworkBehaviour
{
    #region Singleton
    private static CameraBrain _singleton;
    public static CameraBrain instance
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
                Debug.Log($"{nameof(CameraBrain)} instance already exists, destoying duplicate");
                Destroy(value.gameObject);
            }
        }
    }

    private void Awake()
    {
        instance = this;
    }
#endregion
}
