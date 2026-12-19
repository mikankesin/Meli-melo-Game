using FishNet;
using FishNet.Transporting.FishyEOSPlugin;
using UnityEngine;

/// <summary>
/// EOSのセッション管理処理を行うクラス
/// </summary>
public static class EOSSessionManager
{
    /// <summary>
    /// ホストとして部屋を立てる
    /// </summary>
    public static void StartRoom()
    {
        InstanceFinder.ServerManager.StartConnection();
        InstanceFinder.ClientManager.StartConnection();

        InstanceFinder.ClientManager.OnClientConnectionState += EOSCallbacks.OnChangeClientConnectionState;
    }

    /// <summary>
    /// クライアントとして部屋に合流する
    /// </summary>
    /// <param name="puid">P2P接続先のプレイヤーのPUID</param>
    public static void JoinRoom(string puid)
    {
        if (InstanceFinder.NetworkManager.TransportManager.Transport is FishyEOS transport)
        {
            transport.RemoteProductUserId = puid;
            InstanceFinder.ClientManager.StartConnection();

            InstanceFinder.ClientManager.OnClientConnectionState += EOSCallbacks.OnChangeClientConnectionState;
        }
        else
        {
            Debug.LogError("TransportがFishyEOSではありません。");
        }
    }
}
