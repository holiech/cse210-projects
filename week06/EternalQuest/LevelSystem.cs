public class LevelSystem
{
    public string GetLevel(int score)
    {
        if (score >= 5000)
            return "Level 5 - Eternal Hero";

        if (score >= 3000)
            return "Level 4 - Disciple";

        if (score >= 1500)
            return "Level 3 - Mentor";

        if (score >= 500)
            return "Level 2 - Explorer";

        return "Level 1 - Beginner";
    }
}