using Microsoft.AspNetCore.Mvc;
using NumberGuessAPI.Data;
using NumberGuessAPI.Model;

namespace NumberGuessAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuessController: ControllerBase
    {
        private readonly GameDbContext _context;
        public GuessController(GameDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult Guess([FromBody] int userGuess)
        {
            GameState game = _context.GameStates.First();

            //  increase guess count every attempt
            game.GuessCount++;

            string response;

            if (userGuess < game.CurrentNumber)
            {
                response = "Too low";
            }
            else if (userGuess > game.CurrentNumber)
            {
                response = "Too high";
            }
            else
            {
                response = $"You guessed it in {game.GuessCount} guesses!";

                // reset game
                Random random = new Random();
                game.CurrentNumber = random.Next(1, 101);
                game.GuessCount = 0; // reset counter
            }

            _context.SaveChanges();

            return Ok(response);
        }
    }
}
