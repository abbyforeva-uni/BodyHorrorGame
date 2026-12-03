using UnityEngine.SceneManagement;

public static class SceneFlow
{
    public const string Start = "Start";
    public const string Map = "Map";
    public const string Combat = "Combat";
    public const string Reward = "Reward";  

    public static void LoadStart() => SceneManager.LoadScene(Start);
    public static void LoadMap() => SceneManager.LoadScene(Map);
    public static void LoadCombat() => SceneManager.LoadScene(Combat);
    public static void LoadReward() => SceneManager.LoadScene(Reward);
}