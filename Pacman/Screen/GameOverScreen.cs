
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace PacMan
{
    public class GameOverScreen : GameScreen
    {
        private ScreenManager _screenManager;
        private SpriteFont _font;
        private Texture2D _gameOverTexture;
        private Texture2D _pacman;
        private Texture2D _ghosts;
        private Texture2D _pixel;
        private Texture2D _mazePathTexture;

        private int _score;
        private string _message;
        private string _enteredName = "";
        private bool _enteringName;
        private Keys[] _previousKeys = Array.Empty<Keys>();

        public GameOverScreen(ScreenManager screenManager, SpriteFont font, Texture2D pacman, Texture2D ghosts,
               Texture2D pixel, Texture2D mazePathTexture, Texture2D gameOverTexture, int score, string message)
        {
            _screenManager = screenManager;
            _font = font;

            _pacman = pacman;
            _ghosts = ghosts;
            _pixel = pixel;
            _mazePathTexture = mazePathTexture;
            _gameOverTexture = gameOverTexture;
            _score = score;
            _message = message;
            _enteringName = HighScoreManager.IsHighScore(_score);
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState keyboard = Keyboard.GetState();
            Keys[] currentKeys = keyboard.GetPressedKeys();

            if (_enteringName)
            {
                if (IsNewKey(currentKeys, Keys.Back))
                {
                    if (_enteredName.Length > 0)
                        _enteredName = _enteredName[..^1];
                }

                foreach (Keys key in currentKeys)
                {
                    if (!IsNewKey(currentKeys, key))
                        continue;

                    if (_enteredName.Length < 12)
                    {
                        char? character = GetCharacter(key, keyboard);
                        if (character.HasValue)
                            _enteredName += character.Value;
                    }
                }

                if (IsNewKey(currentKeys, Keys.Enter))
                {
                    HighScoreManager.Add(_enteredName, _score);
                    _enteringName = false;
                }
            }
            else
            {
                if (IsNewKey(currentKeys, Keys.Enter))
                {
                    _screenManager.ChangeScreen(new PlayScreen(_screenManager, _font, _pacman, _ghosts, _pixel, _mazePathTexture, _gameOverTexture));
                }

                if (IsNewKey(currentKeys, Keys.Escape))
                {
                    _screenManager.ChangeScreen(new StartScreen(_screenManager, _font, _pacman, _ghosts, _pixel, _mazePathTexture, _gameOverTexture));
                }
            }

            _previousKeys = currentKeys;
        }

        private bool IsNewKey(Keys[] currentKeys, Keys key)
        {
            return Array.IndexOf(currentKeys, key) >= 0 &&
                   Array.IndexOf(_previousKeys, key) < 0;
        }

        private static char? GetCharacter(Keys key, KeyboardState keyboard)
        {
            bool uppercase = keyboard.IsKeyDown(Keys.LeftShift) ||
                            keyboard.IsKeyDown(Keys.RightShift);

            if (key >= Keys.A && key <= Keys.Z)
            {
                char character = (char)('A' + (key - Keys.A));
                return uppercase ? character : char.ToLowerInvariant(character);
            }

            if (key >= Keys.D0 && key <= Keys.D9)
                return (char)('0' + (key - Keys.D0));

            if (key >= Keys.NumPad0 && key <= Keys.NumPad9)
                return (char)('0' + (key - Keys.NumPad0));

            if (key == Keys.Space)
                return ' ';

            return null;
        }

        private void DrawHighScores(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawString(_font, "HIGH SCORES", new Vector2(315, 335), Color.Yellow);

            if (HighScoreManager.Entries.Count == 0)
            {
                spriteBatch.DrawString(_font, "No scores yet", new Vector2(315, 365), Color.Gray);
                return;
            }

            for (int i = 0; i < HighScoreManager.Entries.Count; i++)
            {
                HighScoreEntry entry = HighScoreManager.Entries[i];
                string line = $"{i + 1}. {entry.Name,-12} {entry.Score,6}  {entry.Date:yyyy-MM-dd}";
                spriteBatch.DrawString(_font, line, new Vector2(215, 365 + i * 18), Color.White);
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (_message == "YOU DIED!")
            {
                spriteBatch.Draw(
                    _gameOverTexture,
                    new Rectangle(0, 0, 800, 600),
                    Color.White);
            }
            else
            {
                spriteBatch.DrawString(
                    _font,
                    _message,
                    new Vector2(330, 200),
                    Color.Yellow,
                    0f,
                    Vector2.Zero,
                    2f,
                    SpriteEffects.None,
                    0f);
            }

            spriteBatch.DrawString(
                _font,
                "FINAL SCORE: " + _score,
                new Vector2(315, 300),
                Color.White);

            if (_enteringName)
            {
                spriteBatch.DrawString(_font, "NEW HIGH SCORE! ENTER YOUR NAME", new Vector2(205, 340), Color.Yellow);
                spriteBatch.DrawString(_font, _enteredName + "_", new Vector2(330, 370), Color.White);
                spriteBatch.DrawString(_font, "PRESS ENTER TO SAVE", new Vector2(275, 400), Color.White);
            }
            else
            {
                DrawHighScores(spriteBatch);

                spriteBatch.DrawString(
                    _font,
                    "PRESS ENTER TO PLAY AGAIN",
                    new Vector2(250, 540),
                    Color.White);

                spriteBatch.DrawString(
                    _font,
                    "PRESS ESCAPE FOR MENU",
                    new Vector2(275, 565),
                    Color.White);
            }
        }
    }
}
