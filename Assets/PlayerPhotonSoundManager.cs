using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class PlayerPhotonSoundManager : MonoBehaviour
{
    public AudioSource gunshootSource;
    public AudioClip[] allGunShootSFX;

    public void PlayShootSFX(int index)
    {
        GetComponent<PhotonView>().RPC("PlayShootSFX_RPC", RpcTarget.All, index);
    }

    [PunRPC]
    public void PlayShootSFX_RPC(int index)
    {
        gunshootSource.clip = allGunShootSFX[index];
        gunshootSource.pitch = UnityEngine.Random.Range(0.7f, 1.2f);
        gunshootSource.volume = UnityEngine.Random.Range(0.2f, 0.35f);

        gunshootSource.Play();

    }
}
