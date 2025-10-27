using System.Collections;
using UnityEngine;
using Photon.Pun;
using UnityEngine.SceneManagement;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class RoomManager : MonoBehaviourPunCallbacks
{
    public static RoomManager Instance;

    [Header("Player")]
    public GameObject player;            
    public Transform[] spawnPoints;      

    [Header("UI")]
    public GameObject roomCam;           
    public GameObject nameUI;            
    public GameObject connectingUI;

    [Header("Room Join Settings")]
    public string roomNameToJoin = "test";

    [HideInInspector]
    public int kills = 0;
    [HideInInspector]
    public int deaths = 0; 
    private string nickname = "unnamed";

    void Awake()
    {
        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
    }

    
    public void ChangeNickName(string _name)
    {
        nickname = _name;
    }

    
    public void JoinRoomButtonPressed()
    {
        Debug.Log("Connecting.");
        PhotonNetwork.JoinOrCreateRoom(roomNameToJoin, null, null);

        
        nameUI.SetActive(false);
        connectingUI.SetActive(true);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("We're connected and in a room!");

        
        if (roomCam != null)
            roomCam.SetActive(false);

        SpawnPlayer();
    }

    public void SpawnPlayer()
    {

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];


        GameObject _player = PhotonNetwork.Instantiate(
            player.name,
            spawnPoint.position,
            Quaternion.identity
        );


        PlayerSetup setup = _player.GetComponent<PlayerSetup>();
        if (setup != null)
        {
            setup.IsLocalPlayer();
        }


        Health hp = _player.GetComponent<Health>();
        if (hp != null)
        {
            hp.IsLocalPlayer = true;
        }


        PhotonView pv = _player.GetComponent<PhotonView>();
        if (pv != null)
        {
            pv.RPC("SetNickname", RpcTarget.AllBuffered, nickname);
        }
        PhotonNetwork.LocalPlayer.NickName = nickname;
    }
    
    public void SetHatches()
    {
        try
        {
            Hashtable hash = PhotonNetwork.LocalPlayer.CustomProperties;
            hash["kills"] = kills;
            hash["deaths"] = deaths;

            PhotonNetwork.LocalPlayer.SetCustomProperties(hash);

        }
        catch
        {
            
        }
    }

    
    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        if (propertiesThatChanged == null) return;

        if (propertiesThatChanged.ContainsKey("GameOver"))
        {
            bool gameOver = (bool)propertiesThatChanged["GameOver"];
            if (gameOver)
            {
                
                if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey("Winner"))
                {
                    int winnerActorNumber = (int)PhotonNetwork.CurrentRoom.CustomProperties["Winner"];
                    var winnerPlayer = PhotonNetwork.CurrentRoom.GetPlayer(winnerActorNumber);
                    if (winnerPlayer != null)
                    {
                        Debug.Log("[MATCH END] Winner: " + winnerPlayer.NickName);
                    }
                }

                
                StartCoroutine(GoToMatchEndScene());
            }
        }
    }

    private IEnumerator GoToMatchEndScene()
    {
        
        yield return new WaitForSeconds(2f);

        
        if (PhotonNetwork.InRoom)
            PhotonNetwork.LeaveRoom();

        
        yield return new WaitUntil(() => !PhotonNetwork.InRoom);

        SceneManager.LoadScene("MatchEnd");
    }

    
    public override void OnLeftRoom()
    {
        
    }
}
