
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace PacMan
{
    public class PlayScreen : GameScreen
    {
        private ScreenManager _screenManager;
        private SpriteFont _font;

        private Texture2D _pacmanTexture;
        private Texture2D _ghostTexture;
        private Texture2D _pixel;
        private Texture2D _mazePathTexture;

        private Maze _maze;
        private Player _player;
        private List<Ghost> _ghosts;

        private int _score;
        private int _lives = 3;

        private float _frightenedTimer;
        private const float FrightenedDuration = 8f;

        private Vector2 _playerStart;

        public PlayScreen(ScreenManager screenManager, SpriteFont font, Texture2D pacman, Texture2D ghosts, Texture2D pixel, Texture2D mazePathTexture)
        {
            _screenManager = screenManager;
            _font = font;

            _pacmanTexture = pacman;
            _ghostTexture = ghosts;
            _pixel = pixel;
            _mazePathTexture = mazePathTexture;

            _maze = new Maze(_pixel, mazePathTexture, new Vector2(172, 48));

            _playerStart = _maze.GetTilePosition(9, 15, 18, 18);
            _player = new Player(_playerStart, _pacmanTexture);

            _ghosts = new List<Ghost>
            {
                new Ghost(_maze.GetTilePosition(9, 8, 24, 24), _ghostTexture, 0),
                new Ghost(_maze.GetTilePosition(8, 9, 24, 24), _ghostTexture, 1),
                new Ghost(_maze.GetTilePosition(9, 9, 24, 24), _ghostTexture, 2),
                new Ghost(_maze.GetTilePosition(10, 9, 24, 24), _ghostTexture, 3)
            };
        }

        public override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                _screenManager.ChangeScreen(new StartScreen(_screenManager, _font, _pacmanTexture, _ghostTexture, _pixel, _mazePathTexture));

                return;
            }

            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            _player.Update(gameTime, _maze);

            if (_frightenedTimer > 0)
            {
                _frightenedTimer -= deltaTime;

                if (_frightenedTimer < 0)
                    _frightenedTimer = 0;
            }

            foreach (Ghost ghost in _ghosts)
            {
                ghost.Move(gameTime, _player, _maze, _frightenedTimer > 0);
            }

            CollectPellets();
            CheckGhostCollisions();

            if (_maze.Pellets.All(p => !p.IsActive))
            {
                _screenManager.ChangeScreen(new GameOverScreen( _screenManager, _font, _pacmanTexture, _ghostTexture, _pixel, _mazePathTexture, _score, "YOU WIN!"));
            }
        }

        private void CollectPellets()
        {
            foreach (Pellet pellet in _maze.Pellets)
            {
                if (!pellet.IsActive)
                    continue;

                if (_player.Bounds.Intersects(pellet.Bounds))
                {
                    pellet.IsActive = false;
                    _score += pellet.Points;

                    if (pellet is SpecialPellet)
                        _frightenedTimer = FrightenedDuration;
                }
            }
        }

        private void CheckGhostCollisions()
        {
            foreach (Ghost ghost in _ghosts)
            {
                if (ghost.IsEaten)
                    continue;

                if (_player.Bounds.Intersects(ghost.Bounds))
                {
                    if (_frightenedTimer > 0)
                    {
                        ghost.Eat();
                        _score += 200;
                    }
                    else
                    {
                        _lives--;

                        if (_lives <= 0)
                        {
                            _screenManager.ChangeScreen(new GameOverScreen( _screenManager, _font, _pacmanTexture, _ghostTexture, _pixel, _mazePathTexture, _score, "YOU DIED!"));

                            return;
                        }

                        _player.Reset(_playerStart);

                        foreach (Ghost otherGhost in _ghosts)
                            otherGhost.Reset();

                        _frightenedTimer = 0;
                        return;
                    }
                }
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            _maze.Draw(spriteBatch);
            _player.Draw(spriteBatch);

            foreach (Ghost ghost in _ghosts)
            {
                if (_frightenedTimer > 0 && !ghost.IsEaten)
                    ghost.DrawFrightened(spriteBatch);
                else
                    ghost.Draw(spriteBatch);
            }

            spriteBatch.DrawString(_font, "SCORE: " + _score, new Vector2(172, 20), Color.White);

            spriteBatch.DrawString( _font, "LIVES: " + _lives, new Vector2(330, 20), Color.White);

            if (_frightenedTimer > 0)
            {
                spriteBatch.DrawString(_font, "POWER: " + (int)_frightenedTimer, new Vector2(510, 20), Color.LightBlue);
            }
        }
    }
}
