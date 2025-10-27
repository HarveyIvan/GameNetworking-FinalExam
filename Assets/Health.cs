using Photon.Pun;
using TMPro;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int health;
    public bool IsLocalPlayer;
    public TextMeshProUGUI healthText;

    private bool isDead = false;

    [PunRPC]
    public void TakeDamage(int damage, int attackerViewId)
    {
        if (isDead) return;                    

        health -= damage;
        if (healthText) healthText.text = health.ToString();

        if (health <= 0)
        {
            isDead = true;

            
            if (PhotonNetwork.IsMasterClient)
            {
                PhotonView killerView = PhotonView.Find(attackerViewId);
                if (killerView != null)
                    killerView.RPC("AddKill", RpcTarget.All); 
            }

            if (IsLocalPlayer)
            {
                RoomManager.Instance.SpawnPlayer();

                RoomManager.Instance.deaths++;
                RoomManager.Instance.SetHatches();
            }
            Destroy(gameObject);
        }
    }

    [PunRPC]
    public void ApplyHealthBuff(int amount)
    {
        health += amount;
        if (healthText) healthText.text = health.ToString();
    }
}
