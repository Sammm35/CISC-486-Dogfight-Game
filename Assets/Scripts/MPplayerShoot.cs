using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class MPplayerShoot : NetworkBehaviour
{
    public float bulletSpeed;
    float fireRate;

    public Transform bulletSpawnTransform;
    public GameObject bulletPrefab;
    public MPplayerControl pc;
    [SerializeField] private AudioClip shoot;

    public override void OnNetworkSpawn()
    {
        pc = GetComponent<MPplayerControl>();
    }

    void Update()
    {
        if (!IsOwner) return;
        if (Input.GetKeyDown(KeyCode.Z) && pc.crashed == 0)    // Press Z to shoot if not crashed
        {
            ShootServerRpc();
        }
    }

    [ServerRpc]
    void ShootServerRpc(ServerRpcParams rpcParams = default)    // spawns in a bullet and gives it momentum
    {
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnTransform.position, bulletSpawnTransform.rotation);
        bullet.GetComponent<NetworkObject>().Spawn(); // network spawn
        bullet.GetComponent<Rigidbody>().AddForce(bulletSpawnTransform.forward*bulletSpeed, ForceMode.Impulse);
        PlaySoundClientRpc();
    }

    [ClientRpc]
    void PlaySoundClientRpc()   // play the shoot sound effect for both players
    {
        AudioSource.PlayClipAtPoint(shoot, bulletSpawnTransform.position, 1);
    }
}
