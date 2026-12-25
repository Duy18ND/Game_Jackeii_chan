namespace HacHo
{
    /// <summary>Where each village boy wants to go (SPEC_M2 section 4.3).</summary>
    public static class MudBallVillagerAI
    {
        /// <param name="index">0 = first villager (goes for the ball), 1 = second (blocks).</param>
        public static float TargetX(int index, MudBallHolder holder, float ballX, float playerX,
            float selfX, float holeDistance)
        {
            float playerHole = holeDistance;
            float villagerHole = -holeDistance;

            switch (holder)
            {
                case MudBallHolder.None:
                    return index == 0 ? ballX : (ballX + playerHole) * 0.5f;
                case MudBallHolder.Player:
                    return index == 0 ? playerX : (playerX + playerHole) * 0.5f;
                case MudBallHolder.VillagerOne:
                    return index == 0 ? villagerHole : (ballX + playerX) * 0.5f;
                case MudBallHolder.VillagerTwo:
                    return index == 1 ? villagerHole : (ballX + playerX) * 0.5f;
                default:
                    // Ball is respawning: walk back towards the middle.
                    return index == 0 ? 0f : playerHole * 0.5f;
            }
        }
    }
}
