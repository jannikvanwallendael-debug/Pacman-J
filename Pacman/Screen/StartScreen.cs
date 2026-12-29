
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace PacMan
{
    public class StartScreen : GameScreen
    {
        private ScreenManager _screenManager;
        private SpriteFont _font;
        private Texture2D _gameOverTexture;
        private Texture2D _pacman;
        private Texture2D _ghosts;
        private Texture2D _pixel;
        private Texture2D _mazePathTexture;

        public StartScreen(ScreenManager screenManager, SpriteFont font, Texture2D pacman, Texture2D ghosts, Texture2D pixel, Texture2D mazePathTexture, Texture2D gameOverTexture)
        {
            _screenManager = screenManager;
            _font = font;
            _pacman = pacman;
            _ghosts = ghosts;
            _pixel = pixel;
            _mazePathTexture = mazePathTexture;
            _gameOverTexture = gameOverTexture;
        }

        public override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Enter))
            {
                _screenManager.ChangeScreen(new PlayScreen(_screenManager, _font, _pacman, _ghosts, _pixel, _mazePathTexture, _gameOverTexture));
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            string title = "PAC-MAN";
            string start = "PRESS ENTER TO START";
            string controls = "MOVE: WASD OR ARROW KEYS";
            string instructions = "COLLECT PELLETS AND AVOID GHOSTS";
            string power = "POWER PELLETS MAKE GHOSTS BLUE!";

            spriteBatch.DrawString(_font, title, new Vector2(310, 170), Color.Yellow, 0, Vector2.Zero, 2f, SpriteEffects.None, 0);

            spriteBatch.DrawString(_font, start, new Vector2(275, 300), Color.White);

            spriteBatch.DrawString(_font, controls, new Vector2(260, 350), Color.White);

            spriteBatch.DrawString(_font, instructions, new Vector2(220, 390), Color.White);

            spriteBatch.DrawString(_font, power, new Vector2(245, 430), Color.LightBlue);

            spriteBatch.Draw(_pacman, new Rectangle(385, 230, 30, 16), new Rectangle(0, 0, 30, 16), Color.White);

            spriteBatch.Draw(_ghosts, new Rectangle(350, 230, 30, 30), new Rectangle(0, 0, 15, 16), Color.White);

            spriteBatch.Draw(_ghosts, new Rectangle(420, 230, 30, 30), new Rectangle(15, 0, 15, 16), Color.White);
        }
    }
}
