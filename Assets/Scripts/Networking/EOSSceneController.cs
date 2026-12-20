using UnityEngine;

/// <summary>
/// EOSのシーン管理処理を行わせるコンポーネント
/// </summary>
public class EOSSceneController : MonoBehaviour
{
    /// <summary>
    /// インゲームシーンへ遷移する
    /// </summary>
    public void LoadInGame()
    {
        EOSUtilManager.LoadScene("InGame");
    }
}
