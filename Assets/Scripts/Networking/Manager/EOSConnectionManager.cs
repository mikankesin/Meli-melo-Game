using Epic.OnlineServices.Auth;
using PlayEveryWare.EpicOnlineServices;

/// <summary>
/// EOSへの接続処理を行うクラス
/// </summary>
public static class EOSConnectionManager
{
    /// <summary>
    /// エピックアカウント認証でログインする
    /// </summary>
    public static void ConnectByAuth()
    {
        EOSManager.Instance.StartLoginWithLoginTypeAndToken(
            LoginCredentialType.AccountPortal,
            null,
            "Player",
            EOSCallbacks.OnLoginCompleteByAuth
        );
    }

    /// <summary>
    /// デバイスIDでログインする
    /// </summary>
    public static void ConnectByDeviceId()
    {
        EOSManager.Instance.StartConnectLoginWithDeviceToken(
            "Player",
            EOSCallbacks.OnLoginCompleteByDeviceId
        );
    }
}
