using UnityEngine;

/// <summary>
/// EOSのセッション管理処理を行わせるコンポーネント
/// </summary>
public class EOSSessionController : MonoBehaviour
{
    //暫定。テスト用に入力できるようにしてる。
    [SerializeField]
    private string _puid;

    /// <summary>
    /// ホストとして部屋を立てる
    /// </summary>
    public void JoinHost()
    {
        EOSSessionManager.StartRoom();
    }

    /// <summary>
    /// クライアントとして部屋に合流する
    /// </summary>
    public void JoinClient()
    {
        EOSSessionManager.JoinRoom(_puid);
    }
}
