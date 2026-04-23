namespace NumberGuessAPI.Model
{
    public class GameState
    {
        public int Id { get; set; }
        public int CurrentNumber { get; set; }
        public int GuessCount { get; set; }
    }
}
