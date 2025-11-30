using System.Xml.Serialization;
using Unity.Netcode;
using UnityEditor.PackageManager;
using UnityEngine;

public class PlayerSpawner : NetworkBehaviour
{
    // This script spawns the host as prefab 1 and the client as prefab 2
    public GameObject playerPrefab1;
    public GameObject playerPrefab2;

    public override void OnNetworkSpawn()
    {
        if (!IsHost) return; // only let the host spawn players
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnect;
    }

    private void OnClientConnect(ulong clientID)
    {
        if (clientID == NetworkManager.ServerClientId)
        {
            // Host: spawn prefab 1
            GameObject instance = Instantiate(playerPrefab1);
            instance.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientID);
        }
        else
        {
            // Client: spawn prefab 2
            GameObject instance = Instantiate(playerPrefab2);
            instance.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientID);
        }
    }
}
