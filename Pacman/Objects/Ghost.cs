
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace PacMan
{
    public class Ghost : GameObject
    {
        private Texture2D _texture;
        private Vector2 _startPosition;
        private Vector2 _direction;

        private float _speed = 95f;

        private bool _hasChosenAtCurrentTile;

        public int ColorFrame { get; private set; }
        public bool IsEaten { get; private set; }

        public Ghost(Vector2 position, Texture2D texture, int colorFrame) : base(position, 24, 24)
        {
            _texture = texture;
            _startPosition = position;
            ColorFrame = colorFrame;
        }

        public void Eat()
        {
            IsEaten = true;
            _direction = Vector2.Zero;
        }

        public void Reset()
        {
            Position = _startPosition;
            _direction = Vector2.Zero;
            IsEaten = false;
            _hasChosenAtCurrentTile = false;
        }

        public override void Update(GameTime gameTime)
        {
        }

        public void Move(GameTime gameTime, Player player, Maze maze, bool frightened)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (IsEaten)
            {
                MoveToSpawn(gameTime);
                return;
            }

            if (maze.IsAtTileCenter(Position, Width, Height) && !_hasChosenAtCurrentTile)
            {
                Position = maze.SnapToGrid(Position, Width, Height);

                ChooseDirection(player, maze, frightened);

                _hasChosenAtCurrentTile = true;
            }

            if (_direction != Vector2.Zero)
            {
                Vector2 oldPosition = Position;

                Position += _direction * _speed * deltaTime;

                if (!maze.CanMove(Bounds))
                {
                    Position = oldPosition;
                    _direction = Vector2.Zero;
                    _hasChosenAtCurrentTile = false;
                }
            }

            if (!maze.IsAtTileCenter(Position, Width, Height))
                _hasChosenAtCurrentTile = false;
        }

        private void MoveToSpawn(GameTime gameTime)
        {
            const float EatenSpeed = 180f;

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            Vector2 toSpawn = _startPosition - Position;
            float distance = toSpawn.Length();

            if (distance <= EatenSpeed * deltaTime)
            {
                // Snap exactly to the ghost spawn position.
                Position = _startPosition;
                Reset();
                return;
            }

            Vector2 direction = Vector2.Normalize(toSpawn);

            // Eyes can travel directly through the maze back to the spawn.
            Position += direction * EatenSpeed * deltaTime;
        }
        private void ChooseDirection(Player player, Maze maze, bool frightened)
        {
            List<Vector2> possibleDirections = new List<Vector2>
                {
                    new Vector2(0, -1),
                    new Vector2(0, 1),
                    new Vector2(-1, 0),
                    new Vector2(1, 0)
                };

            List<Vector2> validDirections = new List<Vector2>();

            foreach (Vector2 direction in possibleDirections)
            {
                Rectangle nextBounds = new Rectangle((int)(Position.X + direction.X * 2), (int)(Position.Y + direction.Y * 2), Width, Height);

                if (maze.CanMove(nextBounds))
                    validDirections.Add(direction);
            }

            if (validDirections.Count > 1)
            {
                // Prevent ghosts from immediately reversing unless necessary.
                validDirections.Remove(-_direction);
            }

            if (validDirections.Count == 0)
            {
                _direction = Vector2.Zero;
                return;
            }

            // Frightened ghosts choose random paths.
            if (frightened)
            {
                _direction = validDirections[Random.Shared.Next(validDirections.Count)];
                return;
            }

            // Ghost with ColorFrame 2 moves randomly.
            if (ColorFrame == 2)
            {
                _direction = validDirections[Random.Shared.Next(validDirections.Count)];
                return;
            }

            Vector2 playerCenter = player.Position + new Vector2(player.Width / 2f, player.Height / 2f);

            Vector2 targetPosition;

            switch (ColorFrame)
            {
                case 0:
                    // Directly chase the player.
                    targetPosition = playerCenter;
                    break;

                case 1:
                    // Aim slightly to the right of the player.
                    targetPosition = playerCenter + new Vector2(96, 0);
                    break;

                case 3:
                    // Aim slightly to the left of the player.
                    targetPosition = playerCenter + new Vector2(-96, 0);
                    break;

                default:
                    targetPosition = playerCenter;
                    break;
            }

            Vector2 bestDirection = validDirections[0];
            float bestDistance = float.MaxValue;

            foreach (Vector2 direction in validDirections)
            {
                Vector2 nextPosition = Position + direction * 24f;

                Vector2 ghostCenter = nextPosition + new Vector2(Width / 2f, Height / 2f);

                float distance = Vector2.DistanceSquared(ghostCenter, targetPosition);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestDirection = direction;
                }
            }

            _direction = bestDirection;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            int frame = IsEaten ? 4 : ColorFrame;

            Rectangle source = new Rectangle( frame * 15, 0, 15, _texture.Height);

            spriteBatch.Draw(_texture, Bounds, source, Color.White);
        }

        public void DrawFrightened(SpriteBatch spriteBatch)
        {
            if (IsEaten)
            {
                Draw(spriteBatch);
                return;
            }

            Rectangle source = new Rectangle(5 * 15, 0, 15, _texture.Height);

            spriteBatch.Draw(_texture, Bounds, source, Color.White);
        }
    }
}
