using UnityEngine;
using Photon.Pun;
using System.Collections;

public class HealthBuff : MonoBehaviourPun
{
    [Header("Buff Settings")]
    public int healAmount = 100;
    public float respawnDelay = 10f;

    private Renderer[] renderers;
    private Collider[] colliders;

    void Awake()
    {
        
        renderers = GetComponentsInChildren<Renderer>(true);
        colliders = GetComponentsInChildren<Collider>(true);
    }

    void OnTriggerEnter(Collider other)
    {
        
        if (!other.CompareTag("Player")) return;

        
        if (!PhotonNetwork.IsMasterClient) return;

        
        PhotonView pv = other.GetComponent<PhotonView>();
        if (pv != null)
        {
            
            pv.RPC("ApplyHealthBuff", RpcTarget.All, healAmount);

            
            StartCoroutine(RespawnRoutine());
        }
    }

    IEnumerator RespawnRoutine()
    {
        
        photonView.RPC("SetActiveState", RpcTarget.All, false);

        
        yield return new WaitForSeconds(respawnDelay);

        
        photonView.RPC("SetActiveState", RpcTarget.All, true);
    }

    [PunRPC]
    void SetActiveState(bool state)
    {
        foreach (var r in renderers)
            r.enabled = state;

        foreach (var c in colliders)
            c.enabled = state;
    }
}
