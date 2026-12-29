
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
        }

        public override void Update(GameTime gameTime)
        {
            KeyboardState keyboard = Keyboard.GetState();

            if (keyboard.IsKeyDown(Keys.Enter))
            {
                _screenManager.ChangeScreen(new PlayScreen(_screenManager, _font, _pacman, _ghosts, _pixel, _mazePathTexture, _gameOverTexture));
            }

            if (keyboard.IsKeyDown(Keys.Escape))
            {
                _screenManager.ChangeScreen(new StartScreen(_screenManager, _font, _pacman, _ghosts, _pixel, _mazePathTexture, _gameOverTexture));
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

            spriteBatch.DrawString(
                _font,
                "PRESS ENTER TO PLAY AGAIN",
                new Vector2(250, 380),
                Color.White);

            spriteBatch.DrawString(
                _font,
                "PRESS ESCAPE FOR MENU",
                new Vector2(275, 420),
                Color.White);
        }
    }
}
