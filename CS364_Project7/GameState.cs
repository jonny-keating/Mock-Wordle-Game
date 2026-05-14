/*****************************************************************************
* Class File Name: GameState.cs
* Project:         CS364_Project7
* Author:          Jonny Keating & Carter Whitaker
* Date Created:    04/30/2025
* Description:     This file handles the state functionality of the game.
*****************************************************************************/

using System;
using System.IO;
using System.Numerics;
using System.Security.Cryptography.Pkcs;
using System.Windows.Automation;
using System.Windows.Markup;


// Class: Defines the logic for the wordle gameplay
public class GameState {

    // Constants
	public const int NumberOfKeys = 26; // Keys on the keyboard
    
    // Fields
    private string   _targetWord;
    private bool     _gameOver;
    private int      _guessCount;

    // New Game
    public GameState(HashSet<string> wordList) { 

        GameOver   = false;
        GameWon    = false;
        GuessCount = 1;
        GenerateTargetWord(wordList);
    }

    // Property: Guess Count
    public int GuessCount  {

        get         { return _guessCount; }
        private set { _guessCount = value; }
    }

    // Property: Target Word
    public string TargetWord {

        get         { return _targetWord; }
        private set { _targetWord = value; }
    }

    // Property: Game Status
    public bool GameOver {

        get { return _gameOver; }
        set { _gameOver = value; }
    }

    public bool GameWon { get; set; }

    // Function: Generate the target word
    public void GenerateTargetWord(HashSet<string> wordList) {

        var targetList = wordList.ToList(); // Indexible list

        // Randomly select a word in the list to be the Target
        Random random   = new Random();
        int randomIndex = random.Next(targetList.Count);
        TargetWord      = targetList[randomIndex];
    }

    // Function: Compares the guess word to the target word and returns 
    //           the guess word as a list of Letter objects containing
    //           match data.
    public List<Letter> GuessHandler (string guess) {

        // Increment guess count
        if(GuessCount < GameCore.MAX_GUESSES) {

            GuessCount++;
        }
        else {

            GameOver = true;
        }

        var results       = new List<Letter>();   // Result list of Letters and their info
        var targetLetters = TargetWord.ToCharArray();
        var guessLetters  = guess.ToCharArray();
        int correctCount  = 0;                    // Count of correct letter guesses

        // Create and initialize result list, match type set to default
        for (int i = 0; i < guessLetters.Length; i++) {

			results.Add(new Letter() {

				TheLetter = guessLetters[i],
				Match     = MatchType.None,
			});
		}

		// Maintain a count of letters in the target word
		var targetLetterCount = new Dictionary<char, int>();
		foreach (char c in targetLetters) {

			if (!targetLetterCount.ContainsKey(c)) {

				targetLetterCount[c] = 1;
            }
			else {

                targetLetterCount[c]++;
			}
		}

		// Note all correct letters in the guess and update the count list
		for (int i = 0; i < guessLetters.Length; i++) {

            if (guessLetters[i] == targetLetters[i]) {

				results[i].Match = MatchType.Exact;
                correctCount++;
				targetLetterCount[guessLetters[i]]--;
            }
        }

        // If all guess letters are correct, the game is over. Return the letters
        if (correctCount == GameCore.WORD_SIZE) {

            GameOver = true;
            GameWon = true;
            return results;
        }

		// Note all partial matches, skipping letters that have already been processed
		for (int i = 0; i < guessLetters.Length; i++) {

            if (results[i].Match == MatchType.Exact) {

				continue;
			}
            if (targetLetterCount.ContainsKey(guessLetters[i]) && targetLetterCount[guessLetters[i]] > 0) {

				results[i].Match = MatchType.Partial;
				targetLetterCount[guessLetters[i]]--;
			}
		}

		return results;
    }
}

// Enum: Defines the type of match a letter is
public enum MatchType {

    NoType,
    None,
    Partial,
    Exact
}

// Class: A letter and data
public class Letter {

	public char      TheLetter { get; set; }
	public MatchType Match     { get; set; }
}