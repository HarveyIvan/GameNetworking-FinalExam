using Photon.Pun;
using UnityEngine;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class KillBuff : MonoBehaviourPun
{
    [Header("Buff Settings")]
    public int killsForBuff = 3;
    public int healthPerBuff = 50;

    [Header("Win Condition")]
    public int killsToWin = 12;

    private int killCount = 0;
    private int tiersGranted = 0;  

    [PunRPC]
    public void AddKill()
    {
        killCount++;

        
        int tiersNow = (killsForBuff > 0) ? (killCount / killsForBuff) : 0;
        if (tiersNow > tiersGranted)
        {
            tiersGranted = tiersNow;
            photonView.RPC("ApplyHealthBuff", RpcTarget.All, healthPerBuff);
        }

        
        if (killCount >= killsToWin)
        {
            
            if (PhotonNetwork.IsMasterClient)
            {
                var props = new Hashtable
                {
                    { "GameOver", true },
                    { "Winner", photonView.OwnerActorNr }  
                };
                PhotonNetwork.CurrentRoom.SetCustomProperties(props);
            }
        }
    }
}
