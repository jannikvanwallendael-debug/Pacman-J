
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;

namespace PacMan
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private ScreenManager _screenManager;
        private Texture2D _gameOverTexture;
        private Texture2D _pacmanTexture;
        private Texture2D _ghostTexture;
        private Texture2D _pixel;
        private Texture2D _mazePathTexture;

        private SpriteFont _font;
        private Song _backgroundMusic;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);

            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = 1600;
            _graphics.PreferredBackBufferHeight = 1200;
        }

        protected override void Initialize()
        {
            Window.Title = "Pac-Man";

            base.Initialize();
        }


        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _gameOverTexture = Content.Load<Texture2D>("gameOver");
            _backgroundMusic = Content.Load<Song>("Background music");
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Play(_backgroundMusic);

            _pacmanTexture = Content.Load<Texture2D>("cedric");
            _ghostTexture = Content.Load<Texture2D>("ghosts");
            _mazePathTexture = Content.Load<Texture2D>("mazepath");
            _font = Content.Load<SpriteFont>("Default");

            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });

            _screenManager = new ScreenManager(null);

            _screenManager.ChangeScreen(new StartScreen(_screenManager, _font, _pacmanTexture, _ghostTexture, _pixel, _mazePathTexture, _gameOverTexture));
        }

        protected override void Update(GameTime gameTime)
        {
            _screenManager.Update(gameTime);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: Matrix.CreateScale(2f));

            _screenManager.Draw(_spriteBatch);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
