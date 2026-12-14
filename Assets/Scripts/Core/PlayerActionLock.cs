public static class PlayerActionLock
{
    public enum LockReason { PauseMenu, CaveIntro, Cutscene, MissionComplete }

    private static bool pauseMenuLocked;
    private static bool caveIntroLocked;
    private static bool cutsceneLocked;
    private static bool missionCompleteLocked;

    public static bool IsLocked =>
        pauseMenuLocked || caveIntroLocked || cutsceneLocked || missionCompleteLocked;

    public static void SetLock(LockReason reason, bool locked)
    {
        switch (reason)
        {
            case LockReason.PauseMenu: pauseMenuLocked = locked; break;
            case LockReason.CaveIntro: caveIntroLocked = locked; break;
            case LockReason.Cutscene: cutsceneLocked = locked; break;
            case LockReason.MissionComplete: missionCompleteLocked = locked; break;
        }
    }

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        pauseMenuLocked = false;
        caveIntroLocked = false;
        cutsceneLocked = false;
        missionCompleteLocked = false;
    }
}