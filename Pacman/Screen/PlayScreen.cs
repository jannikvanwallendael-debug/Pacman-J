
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
        private Texture2D _gameOverTexture;

        private Maze _maze;
        private Player _player;
        private List<Ghost> _ghosts;

        private int _score;
        private int _lives = 3;

        private float _frightenedTimer;
        private const float FrightenedDuration = 8f;

        private Vector2 _playerStart;

        private readonly float[] _ghostScatterTimers =
        {
    50f,
    62.5f,
    75f,
    87.5f
};

        private readonly float[] _ghostScatterRemaining =
        {
    0f,
    0f,
    0f,
    0f
};

        private const float ScatterDuration = 5f;

        public PlayScreen(ScreenManager screenManager, SpriteFont font, Texture2D pacman, Texture2D ghosts, Texture2D pixel, Texture2D mazePathTexture, Texture2D gameOverTexture)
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
    new Ghost(
        _maze.GetTilePosition(9, 8, 24, 24),
        _ghostTexture,
        0,
        _maze.GetTilePosition(1, 1, 24, 24)),

    new Ghost(
        _maze.GetTilePosition(8, 9, 24, 24),
        _ghostTexture,
        1,
        _maze.GetTilePosition(17, 1, 24, 24)),

    new Ghost(
        _maze.GetTilePosition(9, 9, 24, 24),
        _ghostTexture,
        2,
        _maze.GetTilePosition(1, 19, 24, 24)),

    new Ghost(
        _maze.GetTilePosition(10, 9, 24, 24),
        _ghostTexture,
        3,
        _maze.GetTilePosition(17, 19, 24, 24))
};
            _gameOverTexture = gameOverTexture;
        }

        public override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                _screenManager.ChangeScreen(new StartScreen(_screenManager, _font, _pacmanTexture, _ghostTexture, _pixel, _mazePathTexture, _gameOverTexture));

                return;
            }

            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            _player.Update(gameTime, _maze);

            if (_frightenedTimer > 0f)
            {
                _frightenedTimer -= deltaTime;

                if (_frightenedTimer < 0f)
                    _frightenedTimer = 0f;
            }

            for (int i = 0; i < _ghosts.Count; i++)
            {
                if (_ghostScatterRemaining[i] > 0f)
                {
                    _ghostScatterRemaining[i] -= deltaTime;
                }
                else
                {
                    _ghostScatterTimers[i] -= deltaTime;

                    if (_ghostScatterTimers[i] <= 0f)
                    {
                        _ghostScatterRemaining[i] = ScatterDuration;
                        _ghostScatterTimers[i] = 50f;
                    }
                }

                bool scheduledScatter =
                    _ghostScatterRemaining[i] > 0f;

                _ghosts[i].Move(
                    gameTime,
                    _player,
                    _maze,
                    _ghosts[0],
                    _frightenedTimer > 0f,
                    scheduledScatter);
            }

            CollectPellets();
            if (_maze.Pellets.All(pellet => !pellet.IsActive))
            {
                _screenManager.ChangeScreen(
                    new WinScreen(_screenManager, _font, _pacmanTexture,
                        _ghostTexture, _pixel, _mazePathTexture,
                        _gameOverTexture, _score));
                return;
            }
            CheckGhostCollisions();
            CheckGhostCollisions();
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
                    {
                        _frightenedTimer = FrightenedDuration;

                        foreach (Ghost ghost in _ghosts)
                        {
                            ghost.BecomeFrightenedAgain();
                        }
                    }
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
                    if (_frightenedTimer > 0f && ghost.CanBeFrightened)
                    {
                        ghost.Eat();
                        _score += 200;
                    }
                    else
                    {
                        _lives--;

                        if (_lives <= 0)
                        {
                            _screenManager.ChangeScreen(
                                new GameOverScreen(
                                    _screenManager,
                                    _font,
                                    _pacmanTexture,
                                    _ghostTexture,
                                    _pixel,
                                    _mazePathTexture,
                                    _gameOverTexture,
                                    _score,
                                    "YOU DIED!"));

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

            bool frightenedBlink =
                _frightenedTimer <= 2f &&
                ((int)(_frightenedTimer * 10f) % 2 == 0);

            foreach (Ghost ghost in _ghosts)
            {
                bool showFrightened =
                    _frightenedTimer > 0f &&
                    !ghost.IsEaten &&
                    ghost.CanBeFrightened;

                if (showFrightened && (!frightenedBlink || ghost.IsImmuneToFrightened))
                {
                    ghost.DrawFrightened(spriteBatch);
                }
                else
                {
                    ghost.Draw(spriteBatch);
                }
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
