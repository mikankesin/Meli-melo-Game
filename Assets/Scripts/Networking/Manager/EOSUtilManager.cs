using FishNet;
using FishNet.Managing.Scened;

/// <summary>
/// EOSの汎用処理を行うクラス
/// </summary>
public static class EOSUtilManager
{
    /// <summary>
    /// 全クライアントでシーンを遷移する
    /// </summary>
    /// <param name="sceneName">遷移先のシーン名</param>
    public static void LoadScene(string sceneName)
    {
        var data = new SceneLoadData(sceneName)
        {
            ReplaceScenes = ReplaceOption.All
        };

        InstanceFinder.SceneManager.LoadGlobalScenes(data);
    }
}
