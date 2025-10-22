using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wordle.Data;
using Wordle.Models;

namespace Wordle.Controllers
{
    public class GameController : Controller
    {
        private readonly WordleContext _context;

        public GameController(WordleContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Play()
        {
            var currentWord = HttpContext.Session.GetString("CurrentWord");
            var wordId = HttpContext.Session.GetInt32("WordId");

            if (string.IsNullOrEmpty(currentWord))
            {
                var wordCount = await _context.Words.CountAsync();
                if (wordCount == 0)
                {
                    return NotFound("Er zijn geen woorden beschikbaar.");
                }

                var randomWord = await _context.Words
                    .OrderBy(w => Guid.NewGuid())
                    .FirstOrDefaultAsync();

                if (randomWord != null)
                {
                    HttpContext.Session.SetString("CurrentWord", randomWord.Letters);
                    HttpContext.Session.SetInt32("WordId", randomWord.Id);
                    
                    ViewBag.CurrentWord = randomWord.Letters;
                    ViewBag.WordId = randomWord.Id;
                }
            }
            else
            {
                ViewBag.CurrentWord = currentWord;
                ViewBag.WordId = wordId;
            }

            var guessesJson = HttpContext.Session.GetString("Guesses");
            ViewBag.Guesses = string.IsNullOrEmpty(guessesJson) ? new List<string>() : System.Text.Json.JsonSerializer.Deserialize<List<string>>(guessesJson);

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GuessWord(string guess)
        {
            guess = guess?.ToUpper() ?? string.Empty;

            if (string.IsNullOrEmpty(guess) || guess.Length != 5 || !guess.All(char.IsLetter))
            {
                TempData["Error"] = "Voer exact 5 letters in.";
                return RedirectToAction(nameof(Play));
            }

            var currentWord = HttpContext.Session.GetString("CurrentWord");
            var wordId = HttpContext.Session.GetInt32("WordId");

            if (string.IsNullOrEmpty(currentWord))
            {
                return RedirectToAction(nameof(Play));
            }

            var guessesJson = HttpContext.Session.GetString("Guesses");
            var guesses = string.IsNullOrEmpty(guessesJson) ? new List<string>() : System.Text.Json.JsonSerializer.Deserialize<List<string>>(guessesJson) ?? new List<string>();

            guesses.Add(guess);
            HttpContext.Session.SetString("Guesses", System.Text.Json.JsonSerializer.Serialize(guesses));

            bool isCorrect = guess.Equals(currentWord, StringComparison.OrdinalIgnoreCase);

            if (isCorrect)
            {
                if (wordId.HasValue)
                {
                    var word = await _context.Words.FindAsync(wordId.Value);
                    if (word != null)
                    {
                        word.TimesGuessed++;
                        await _context.SaveChangesAsync();
                    }
                }

                TempData["Success"] = $"Gefeliciteerd! Je hebt het woord '{currentWord}' geraden in {guesses.Count} pogingen!";
            }
            else if (guesses.Count >= 6)
            {
                TempData["Error"] = $"Helaas, je hebt alle 6 pogingen gebruikt. Het woord was '{currentWord}'.";
            }

            return RedirectToAction(nameof(Play));
        }

        public IActionResult NewGame()
        {
            HttpContext.Session.Remove("CurrentWord");
            HttpContext.Session.Remove("WordId");
            HttpContext.Session.Remove("Guesses");
            
            return RedirectToAction(nameof(Play));
        }
    }
}

