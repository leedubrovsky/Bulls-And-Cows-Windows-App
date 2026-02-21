using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BullsAndCows
{
    public class GameEventsHandler
    {
        public event Action<eGameStatus, int> GameEnded;
        public event Action<List<eGuessOption>, List<eGuessUnitState>, int> GuessSubmitted;

        protected virtual void OnGameEnded(eGameStatus gameStatus, int guessCount)
        {
            if (GameEnded != null)
            {
                GameEnded(gameStatus, guessCount);
            }
        }

        protected virtual void OnGuessSubmitted(List<eGuessOption> userGuess, List<eGuessUnitState> feedback, int guessNumber)
        {
            if (GuessSubmitted != null)
            {
                GuessSubmitted(userGuess, feedback, guessNumber);
            }
        }

        public void TriggerGameEnded(eGameStatus gameStatus, int guessCount)
        {
            OnGameEnded(gameStatus, guessCount);
        }

        public void TriggerGuessSubmitted(List<eGuessOption> userGuess, List<eGuessUnitState> feedback, int guessNumber)
        {
            OnGuessSubmitted(userGuess, feedback, guessNumber);
        }
    }
}