using Epic.OnlineServices;
using Epic.OnlineServices.Connect;
using FishNet;
using FishNet.Transporting;
using PlayEveryWare.EpicOnlineServices;
using UnityEngine;

/// <summary>
/// EOSによるコールバックをまとめたクラス
/// </summary>
public static class EOSCallbacks
{
    /// <summary>
    /// エピックアカウントの認証処理が終了した際のコールバック
    /// </summary>
    /// <param name="callbackInfo">ログイン処理結果</param>
    public static void OnLoginCompleteByAuth(Epic.OnlineServices.Auth.LoginCallbackInfo callbackInfo)
    {
        if (callbackInfo.ResultCode == Result.Success)
        {
            Debug.Log($"認証成功");

            EOSManager.Instance.StartConnectLoginWithEpicAccount(
                callbackInfo.LocalUserId,
                OnLoginCompleteByDeviceId
            );
        }
        else if(callbackInfo.ResultCode == Result.InvalidUser)
        {
            Debug.Log($"新規プレイヤー登録を行います");

            var opt = new CreateUserOptions()
            {
                ContinuanceToken = callbackInfo.ContinuanceToken
            };

            EOSManager.Instance.GetEOSConnectInterface().CreateUser(ref opt, null, OnCreateUser);
        }
        else
        {
            Debug.LogError($"認証失敗: リザルトコード: {callbackInfo.ResultCode}");
        }
    }

    /// <summary>
    /// デバイスIDによるログイン処理が終了した際のコールバック
    /// </summary>
    /// <param name="callbackInfo">ログイン処理結果</param>
    public static void OnLoginCompleteByDeviceId(Epic.OnlineServices.Connect.LoginCallbackInfo callbackInfo)
    {
        if (callbackInfo.ResultCode == Result.Success)
        {
            Debug.Log($"ログインに成功しました。PUID: {callbackInfo.LocalUserId}");
        }
        else if(callbackInfo.ResultCode == Result.NotFound || callbackInfo.ResultCode == Result.InvalidUser)
        {
            Debug.Log($"デバイスID生成を行います");

            var opt = new CreateDeviceIdOptions()
            {
                DeviceModel = SystemInfo.deviceModel
            };

            EOSManager.Instance.GetEOSConnectInterface().CreateDeviceId(ref opt, null, OnCreateDeviceId);
        }
        else
        {
            Debug.LogError($"ログインに失敗しました。リザルトコード: {callbackInfo.ResultCode}");
        }
    }

    /// <summary>
    /// 新規ユーザー登録が終了した際のコールバック
    /// </summary>
    /// <param name="callbackInfo">登録処理結果</param>
    private static void OnCreateUser(ref CreateUserCallbackInfo callbackInfo)
    {
        if (callbackInfo.ResultCode == Result.Success)
        {
            Debug.Log($"ログインに成功しました。PUID: {callbackInfo.LocalUserId}");
        }
        else
        {
            Debug.LogError($"新規ユーザー登録失敗: リザルトコード: {callbackInfo.ResultCode}");
        }
    }

    /// <summary>
    /// デバイスID生成が終了した際のコールバック
    /// </summary>
    /// <param name="callbackInfo">生成処理結果</param>
    private static void OnCreateDeviceId(ref CreateDeviceIdCallbackInfo callbackInfo)
    {
        if (callbackInfo.ResultCode == Result.Success || callbackInfo.ResultCode == Result.DuplicateNotAllowed)
        {
            Debug.Log($"デバイスID生成成功");
        }
        else
        {
            Debug.LogError($"デバイスID生成失敗: リザルトコード: {callbackInfo.ResultCode}");
        }
    }

    /// <summary>
    /// セッションへの接続処理が完了した際のコールバック
    /// </summary>
    /// <param name="args">接続処理結果</param>
    public static void OnChangeClientConnectionState(ClientConnectionStateArgs args)
    {
        if(args.ConnectionState == LocalConnectionState.Started)
        {
            Debug.Log("ルームに接続しました。");
        }
        else
        {
            Debug.LogError($"ルーム接続に失敗しました。接続状態: {args.ConnectionState}");
        }

        InstanceFinder.ClientManager.OnClientConnectionState -= OnChangeClientConnectionState;
    }

    /// <summary>
    /// サーバーへの接続処理が完了した際のコールバック
    /// </summary>
    /// <param name="args">接続処理結果</param>
    public static void OnChangeServerConnectionState(ServerConnectionStateArgs args)
    {
        if(args.ConnectionState == LocalConnectionState.Started)
        {
            Debug.Log("サーバーに接続しました。");
        }
        else
        {
            Debug.LogError($"サーバー接続に失敗しました。接続状態: {args.ConnectionState}");
        }

        InstanceFinder.ServerManager.OnServerConnectionState -= OnChangeServerConnectionState;
    }
}
