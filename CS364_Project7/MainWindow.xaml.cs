/*****************************************************************************
* File Name:       MainWindow.xaml.cs
* Project:         CS364_Project7
* Author:          Jonny Keating & Carter Whitaker
* Date Created:    04/30/2025
* Description:     This file handles the UI component of the KeyWord game by
*                  handling game status and user interaction/input.
*****************************************************************************/

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CS364_Project7 {

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window {

        // Constants
        const int AMT_OF_SQUARES = 30;

        // Fields
        Border[] allLetters = new Border[AMT_OF_SQUARES];
        Border[] currentRow = new Border[GameCore.WORD_SIZE];
        Dictionary<string, Border> keyboard;
        GameCore gameCore;
        GameState gameState;
        int wordStart    = 0;
        int currentIndex = 0;
        string guess;

        // New Window
        public MainWindow() {

            InitializeComponent();

            allLetters = Guesses.Children.Cast<Border>().ToArray();
            keyboard   = UIKeyboard.Children.Cast<Grid>().SelectMany(keyboardRow => keyboardRow.Children.Cast<Border>()).ToDictionary(border => border.Name);

            GetCurrentRow();

            gameCore   = new GameCore(@"../../../WordleWords.txt");
            gameState  = new GameState(gameCore.WordList);
            guess = String.Empty;
        }

        // Function: Display when a word is not in the word list
        public async void DisplayInGameMessage()
        {
            WordMessage.Visibility = Visibility.Visible;

            // Animation
            var fadeIn = new DoubleAnimation
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };

            WordMessage.BeginAnimation(UIElement.OpacityProperty, fadeIn);

            await Task.Delay(1000);

            var fadeOut = new DoubleAnimation
            {
                From = 1,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };

            fadeOut.Completed += (s, e) => WordMessage.Visibility = Visibility.Collapsed;

            WordMessage.BeginAnimation(UIElement.OpacityProperty, fadeOut);
        }

        // Function: Display when the game is won
        public async void WinLetterJump() {

            for (int i = 0; i < GameCore.WORD_SIZE; i++) {

                var tile = currentRow[i];

                // Set up transform
                TranslateTransform transform = new TranslateTransform();
                tile.RenderTransform = transform;
                tile.RenderTransformOrigin = new Point(0.5, 0.5);

                // Jump Animation
                DoubleAnimation jump = new DoubleAnimation {

                    From = 0,
                    To   = -30,
                    Duration = TimeSpan.FromMilliseconds(150),
                    AutoReverse = true,
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };

                transform.BeginAnimation(TranslateTransform.YProperty, jump);

                // Wait before next jump
                await Task.Delay(100);
            }
        }
        
        // Function: Fades in and out "Game Over" result message
        public async void DisplayGameOverMessage()
        {
            PopupMessage.Visibility = Visibility.Visible;

            // Animation
            var fadeIn = new DoubleAnimation
            {
                From = 0,
                To   = 1,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };

            PopupMessage.BeginAnimation(UIElement.OpacityProperty, fadeIn);

            await Task.Delay(3000);

            var fadeOut = new DoubleAnimation
            {
                From = 1,
                To   = 0,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };

            fadeOut.Completed += (s, e) => PopupMessage.Visibility = Visibility.Collapsed;

            PopupMessage.BeginAnimation(UIElement.OpacityProperty, fadeOut);
        }

        // Function: Letter Shake Animation
        public void LetterShake() {

            for (int i = 0; i < GameCore.WORD_SIZE; i++) {

                var tile = currentRow[i];
                TranslateTransform shake = new TranslateTransform();

                // Animation
                var ease = new SineEase { EasingMode = EasingMode.EaseInOut };
                tile.RenderTransform = shake;
                tile.RenderTransformOrigin = new Point(0.5, 0.5);
                DoubleAnimationUsingKeyFrames shakeAnimation = new DoubleAnimationUsingKeyFrames();
                shakeAnimation.Duration = TimeSpan.FromMilliseconds(300);

                // Add keyframes to the animation
                shakeAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(-5, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds( 50)), ease));
                shakeAnimation.KeyFrames.Add(new EasingDoubleKeyFrame( 5, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(100)), ease));
                shakeAnimation.KeyFrames.Add(new EasingDoubleKeyFrame(-5, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(150)), ease));
                shakeAnimation.KeyFrames.Add(new EasingDoubleKeyFrame( 5, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(200)), ease));
                shakeAnimation.KeyFrames.Add(new EasingDoubleKeyFrame( 0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(250)), ease));

                shake.BeginAnimation(TranslateTransform.XProperty, shakeAnimation);
            }
        }

        // Function: Letter flip animation on guess
        public async void LetterFlip(List<Letter> results) {

            // Iterate through each letter in the word
            for (int i = 0; i < GameCore.WORD_SIZE; i++) {

                var tile = currentRow[i];
                Letter letterResult = results[i];
                TextBlock textBlock = (TextBlock)tile.Child;

                // Animation
                RotateTransform rotate = new RotateTransform(0);
                tile.RenderTransform = rotate;
                tile.RenderTransformOrigin = new Point(0.5, 0.5);

                DoubleAnimation flipAnimation = new DoubleAnimation {

                    From = 0,
                    To = 360,
                    Duration = TimeSpan.FromMilliseconds(300),
                    EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
                };

                rotate.BeginAnimation(RotateTransform.AngleProperty, flipAnimation);

                // Change color halfway through rotation based on the match type
                await Task.Delay(275);
                switch (letterResult.Match) {

                    case MatchType.None:
                        keyboard[letterResult.TheLetter.ToString()].Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#404040"));
                        tile.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF424242"));
                        tile.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FF424242"));
                        break;

                    case MatchType.Partial:
                        if (((SolidColorBrush)keyboard[letterResult.TheLetter.ToString()].Background).Color != (Color)ColorConverter.ConvertFromString("#ffd11a")) {


                            keyboard[letterResult.TheLetter.ToString()].Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffd11a"));
                        }
                        tile.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffd11a"));
                        tile.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ffd11a"));
                        break;

                    case MatchType.Exact:
                        keyboard[letterResult.TheLetter.ToString()].Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#33cc5a"));
                        tile.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#33cc5a"));
                        tile.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#33cc5a"));
                        break;
                }
                textBlock.Foreground = Brushes.White;

                // Wait before moving to next tile
                await Task.Delay(25);
            }

            // Reset the position in the row
            currentIndex = 0;

            if (!gameState.GameWon && !gameState.GameOver) {

                GetCurrentRow(gameState.GuessCount);
            }
            else {

                if (gameState.GameWon) {

                    PopupMessageT.Text = "YOU WON!";
                    WinLetterJump();
                    DisplayGameOverMessage();
                }
                else {
                    PopupMessageT.Text = "YOU LOST!\nAnswer: " + gameState.TargetWord;
                    DisplayGameOverMessage();
                }
            }
        }


        // Function: Gets the row the user is on based on how many guesses they have made
        public void GetCurrentRow(int currentGuess = 1) {

            wordStart = (currentGuess - 1) * GameCore.WORD_SIZE;

            for (int i = 0; i < GameCore.WORD_SIZE; i++) {

                currentRow[i] = allLetters[wordStart + i];
            }
        }

        // Function: Uses the key pressed on the physical keyboard
        public void KeyPressed(object sender, KeyEventArgs e) {

            if (!gameState.GameOver) {

                UseKey(e.Key.ToString());
            }
        }

        // Function: Uses the key clicked on the UI keyboard
        public void UIKeyPressed(object sender, RoutedEventArgs e) {

            if (!gameState.GameOver) {

                if (((Border)sender).Name == "EnterButton") {

                    UseKey("Return");
                }
                else if (((Border)sender).Name == "BackspaceButton") {

                    UseKey("Back");
                }
                else {

                    UseKey(((TextBlock)((Border)sender).Child).Text);
                }
            }
        }

        // Function: Perform the correct functionality based on the key used
        public void UseKey(String key) {

            List<Letter> results;

            if (key.Length == 1 && char.IsLetter(key[0]) && currentIndex < GameCore.WORD_SIZE) {

                ((TextBlock)currentRow[currentIndex++].Child).Text = key;
            }
            else if (key == "Back" && currentIndex > 0) {

                ((TextBlock)currentRow[--currentIndex].Child).Text = String.Empty;
            }
            else if (key == "Return") {

                if (currentIndex == GameCore.WORD_SIZE) {

                    guess = string.Concat(currentRow.Select(border => ((TextBlock)border.Child).Text));

                    if (!gameCore.WordList.Contains(guess)) {

                        LetterShake();
                        DisplayInGameMessage();
                    }
                    else {

                        results = gameState.GuessHandler(guess);
                        currentIndex = 0;
                        LetterFlip(results);
                    }

                }
                else {

                    LetterShake();
                }
            }
        }

        // Function: Clost the window
        public void CloseGame(object sender, RoutedEventArgs e) {

            this.Close();
        }

        // Function: Clost the game and open a new one
        public void RestartGame(object sender, RoutedEventArgs e) {

            Application.Current.MainWindow = new MainWindow();
            Application.Current.MainWindow.Show();
            this.Close();
        }
    }
}