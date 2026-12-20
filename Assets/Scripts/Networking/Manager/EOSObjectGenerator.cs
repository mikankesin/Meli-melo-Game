using FishNet;
using FishNet.Connection;
using FishNet.Object;
using UnityEngine;

/// <summary>
/// EOSのオブジェクト生成処理を行うクラス
/// </summary>
public class EOSObjectGenerator : NetworkBehaviour
{
    [SerializeField]
    private SpawnablePrefabs _prefabs;

    public static EOSObjectGenerator Instance { get; private set; }

    void Awake()
    {
        Instance = this;

        if(!_prefabs)
        {
            Debug.LogError("生成可能オブジェクトが登録されていません");
        }
    }

    /// <summary>
    /// クライアント全体にオブジェクト生成を同期する
    /// </summary>
    /// <param name="prefabIndex">プレハブのインデックス</param>
    [Server]
    private void Spawn(int prefabIndex)
    {
        InstanceFinder.ServerManager.Spawn(Instantiate(_prefabs.Prefabs[prefabIndex]));
    }

    /// <summary>
    /// クライアント全体にオブジェクト生成を同期し、操作権限を特定のクライアントに渡す
    /// </summary>
    /// <param name="prefabIndex">プレハブのインデックス</param>
    /// <param name="owner">操作権限を持つクライアント</param>
    [Server]
    private void SpawnWithOwner(int prefabIndex, NetworkConnection owner = null)
    {
        InstanceFinder.ServerManager.Spawn(Instantiate(_prefabs.Prefabs[prefabIndex]), owner);
    }

    /// <summary>
    /// クライアントから操作権限とオブジェクト生成を依頼する
    /// </summary>
    /// <param name="prefabIndex">プレハブのインデックス</param>
    /// <param name="sender">送信元のクライアント</param>
    [ServerRpc(RequireOwnership = false)]
    private void SpawnFromClient(int prefabIndex, NetworkConnection sender = null)
    {
        SpawnWithOwner(prefabIndex, sender);
    }

    /// <summary>
    /// クライアントからオブジェクト生成を依頼する
    /// </summary>
    /// <param name="prefabIndex">プレハブのインデックス</param>
    [ServerRpc(RequireOwnership = false)]
    private void SpawnRequest(int prefabIndex)
    {
        Spawn(prefabIndex);
    }

    /// <summary>
    /// サーバーが操作権限を持つオブジェクトを生成する
    /// </summary>
    /// <param name="prefabIndex">プレハブのインデックス</param>
    public void SpawnByServer(int prefabIndex)
    {
        if(IsServerInitialized)
        {
            Spawn(prefabIndex);
        }
        else
        {
            SpawnRequest(prefabIndex);
        }
    }

    /// <summary>
    /// クライアントが操作権限を持つオブジェクトを生成する
    /// </summary>
    /// <param name="prefabIndex">プレハブのインデックス</param>
    public void SpawnByClient(int prefabIndex)
    {
        if(IsServerInitialized)
        {
            SpawnWithOwner(prefabIndex);
        }
        else
        {
            SpawnFromClient(prefabIndex);
        }
    }
}
