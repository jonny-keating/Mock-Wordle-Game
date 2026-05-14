/*****************************************************************************
* Class File Name: GameCore.cs
* Project:         CS364_Project7
* Author:          Jonny Keating & Carter Whitaker
* Date Created:    04/30/2025
* Description:     This file handles setting up the core of the game.
*****************************************************************************/

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// This GameCore class defines functionalities for a Wordle style game.
/// </summary>
public class GameCore {

	// Constants
    public const int WORD_SIZE = 5; // Size of all words in the game
    public const int MAX_GUESSES = 6;

	// Fields
    public HashSet<string> WordList { get; private set; }

    public GameCore(string filePath) {

		WordList = new HashSet<string>();

		try {

			using (StreamReader reader = new StreamReader(filePath)) {

				// Gets the words from the file and add them to the game word list (_wordList)
				while (!reader.EndOfStream) {

					var line = reader.ReadLine();
					var words = line.Split(',');

					foreach (var word in words) {

						if (word.Trim().Length == WORD_SIZE) {

                            WordList.Add(word.Trim());
                        }
						else {

							throw new Exception("Error: All words provided by the CSV file must be 5 letters in length. Ensure file follows game rules before trying again.");
						}
					}
				}
			}
		}
		// Catches file handling errors
		catch (IOException ex) {

			Console.WriteLine("An error occurred reading in the file.");
		}
	}
}
