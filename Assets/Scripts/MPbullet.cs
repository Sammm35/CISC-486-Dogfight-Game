using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class MPbullet : NetworkBehaviour
{
    public MPlivesController lives;
    public float lifeTime = 3;

    private void Start()
    {
        if (lives == null)
            lives = FindFirstObjectByType<MPlivesController>();
    }

    void Update()
    {
        if (!IsServer) return;

        lifeTime -= Time.deltaTime;
        if (lifeTime < 0)
        {
            SafeDespawn();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsServer) return;
        int layerNumber = other.gameObject.layer;
        //Enemy is layer 8, player is layer 6
        if (layerNumber == 6) { lives.hit(0, transform.position); }
        if (layerNumber == 8) { lives.hit(1, transform.position); }

        SafeDespawn();
    }
    void SafeDespawn()
    {
        if (!IsServer) return;             // only server can despawn
        if (NetworkObject != null && NetworkObject.IsSpawned)
            NetworkObject.Despawn();
    }
}
