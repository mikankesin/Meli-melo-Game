using FishNet.Plugins.FishyEOS.Util;
using UnityEngine;

/// <summary>
/// EOSへの接続処理を実行させるコンポーネント
/// </summary>
public class EOSConnector : MonoBehaviour
{
    /// <summary>
    /// エピックアカウント認証でログインする
    /// </summary>
    public void ConnectByAuth()
    {
        if(EOS.GetManager() != null)
        {
            EOSConnectionManager.ConnectByAuth();
        }
        else
        {
            Debug.Log("EOSの初期化が終わっていません");
        }
    }

    /// <summary>
    /// デバイスIDでログインする
    /// </summary>
    public void ConnectByDeviceId()
    {
        if(EOS.GetManager() != null)
        {
            EOSConnectionManager.ConnectByDeviceId();
        }
        else
        {
            Debug.Log("EOSの初期化が終わっていません");
        }
    }
}
