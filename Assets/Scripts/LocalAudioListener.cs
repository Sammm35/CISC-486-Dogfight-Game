using UnityEngine;
using Unity.Netcode;
public class LocalAudioListener : NetworkBehaviour
{
    public AudioListener listener;
    void Start()
    {
        if (!IsOwner)
        {
            listener.enabled = false;
        }
    }
}
