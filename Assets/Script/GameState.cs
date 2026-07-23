public static class GameState
{
    public static PlayerMain Player;
    public static ShieldMain Shield;

    public static bool GameEnd = false;

    public static double elapsedTime = 0.0;

    public static int HitCount = 0;
    public static int EnemyKilled = 0;
    public static int UpgradeBought = 0;

    public static void Clear()
    {
        Player = null;
        Shield = null;

        GameEnd = false;

        HitCount = 0;
        EnemyKilled = 0;
        UpgradeBought = 0;
    }
}