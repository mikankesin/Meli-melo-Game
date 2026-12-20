using FishNet;
using UnityEngine;

public class AizawaTest : MonoBehaviour
{
    [SerializeField]
    private GameObject _playerPrefab;

    public void SpawnPlayer()
    {
        Debug.Log($"ClientState: {InstanceFinder.ClientManager.Connection.IsValid}, IsClientInitialized: {EOSObjectGenerator.Instance.IsClientInitialized}");
        Debug.Log($"ClientId: {InstanceFinder.ClientManager.Connection.ClientId}");
        Debug.Log($"IsAuthenticated: {InstanceFinder.ClientManager.Connection.IsAuthenticated}");
        Debug.Log($"SceneName: {EOSObjectGenerator.Instance.gameObject.scene.name}");
        EOSObjectGenerator.Instance.SpawnByClient(0);
    }
}
