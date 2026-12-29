using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PacMan
{
    public class Ghost : GameObject
    {
        private readonly Texture2D _texture;
        private readonly Vector2 _startPosition;
        private readonly Vector2 _cornerPosition;

        private Vector2 _direction;
        private float _speed = 95f;
        private bool _hasChosenAtCurrentTile;

        public int ColorFrame { get; private set; }
        public bool IsEaten { get; private set; }
        public bool IsImmuneToFrightened { get; private set; }
        private bool _hasReturnedAfterBeingEaten;
        public bool HasReturnedAfterBeingEaten =>
    _hasReturnedAfterBeingEaten;

        public void BecomeImmuneToFrightened()
        {
            if (_hasReturnedAfterBeingEaten)
                IsImmuneToFrightened = true;
        }

        public void ClearFrightenedImmunity()
        {
            IsImmuneToFrightened = false;
        }
        public bool CanBeFrightened =>
            !IsImmuneToFrightened;
        public Ghost(
            Vector2 position,
            Texture2D texture,
            int colorFrame,
            Vector2 cornerPosition)
            : base(position, 24, 24)
        {
            _texture = texture;
            _startPosition = position;
            _cornerPosition = cornerPosition;
            ColorFrame = colorFrame;
        }

        public Vector2 Center =>
            Position + new Vector2(Width / 2f, Height / 2f);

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
            IsImmuneToFrightened = false;
            _hasReturnedAfterBeingEaten = false;
            _hasChosenAtCurrentTile = false;
        }

        public override void Update(GameTime gameTime)
        {
        }

        public void Move(
            GameTime gameTime,
            Player player,
            Maze maze,
            Ghost ghost1,
            bool frightened,
            bool scheduledScatter)
        {
            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (IsEaten)
            {
                MoveToSpawn(gameTime);
                return;
            }

            bool canUseFrightenedMode =
                frightened && !IsImmuneToFrightened;

            if (maze.IsAtTileCenter(Position, Width, Height)
                && !_hasChosenAtCurrentTile)
            {
                Position = maze.SnapToGrid(Position, Width, Height);

                ChooseDirection(
                    player,
                    maze,
                    ghost1,
                    canUseFrightenedMode,
                    scheduledScatter);

                _hasChosenAtCurrentTile = true;
            }

            // Keep the rest of the existing Move method unchanged.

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
                else
                {
                    Vector2 teleportedPosition = Position;

                    if (maze.TryTeleport(
                            ref teleportedPosition,
                            Width,
                            Height,
                            _direction))
                    {
                        Position = teleportedPosition;
                        _hasChosenAtCurrentTile = false;
                    }
                }
            }

            if (!maze.IsAtTileCenter(Position, Width, Height))
                _hasChosenAtCurrentTile = false;
        }

        private void ChooseDirection(
            Player player,
            Maze maze,
            Ghost ghost1,
            bool frightened,
            bool scheduledScatter)
        {
            List<Vector2> possibleDirections = new()
            {
                new Vector2(0, -1), // Up
                new Vector2(0, 1),  // Down
                new Vector2(-1, 0), // Left
                new Vector2(1, 0)   // Right
            };

            List<Vector2> validDirections = new();

            foreach (Vector2 direction in possibleDirections)
            {
                Rectangle nextBounds = new Rectangle(
                    (int)(Position.X + direction.X * 2),
                    (int)(Position.Y + direction.Y * 2),
                    Width,
                    Height);

                if (maze.CanMove(nextBounds))
                    validDirections.Add(direction);
            }

            if (validDirections.Count > 1)
                validDirections.Remove(-_direction);

            if (validDirections.Count == 0)
            {
                _direction = Vector2.Zero;
                return;
            }

            // Frightened ghosts go to their corner and then prefer
            // clockwise movement, which makes them circle the area.
            if (frightened)
            {
                Vector2 toCorner = _cornerPosition - Center;

                if (toCorner.LengthSquared() > 24f * 24f)
                {
                    _direction = GetDirectionTowards(
                        toCorner,
                        validDirections);

                    return;
                }

                _direction = GetClockwiseDirection(validDirections);
                return;
            }

            // A scheduled scatter has priority over normal chasing.
            if (scheduledScatter)
            {
                _direction = GetDirectionToTarget(
                    _cornerPosition,
                    validDirections);

                return;
            }

            Vector2 targetPosition = GetChaseTarget(player, ghost1);

            _direction = GetDirectionToTarget(
                targetPosition,
                validDirections);
        }

        private Vector2 GetChaseTarget(Player player, Ghost ghost1)
        {
            Vector2 playerCenter =
                player.Position + new Vector2(
                    player.Width / 2f,
                    player.Height / 2f);

            Vector2 facing = player.FacingDirection;

            if (facing == Vector2.Zero)
                facing = Vector2.UnitX;

            switch (ColorFrame)
            {
                case 0:
                    // Ghost 1 directly chases Pac-Man.
                    return playerCenter;

                case 1:
                    // Four tiles in front of Pac-Man.
                    // When facing up, also move four tiles left.
                    if (facing == new Vector2(0, -1))
                    {
                        return playerCenter +
                               new Vector2(-4 * 24, -4 * 24);
                    }

                    return playerCenter + facing * (4 * 24);

                case 2:
                    // Two tiles in front of Pac-Man.
                    // When facing up, also move two tiles left.
                    Vector2 twoTilesAhead;

                    if (facing == new Vector2(0, -1))
                    {
                        twoTilesAhead =
                            playerCenter +
                            new Vector2(-2 * 24, -2 * 24);
                    }
                    else
                    {
                        twoTilesAhead =
                            playerCenter + facing * (2 * 24);
                    }

                    // Continue in the opposite direction from Ghost 1.
                    Vector2 oppositeVector =
                        twoTilesAhead - ghost1.Center;

                    return twoTilesAhead + oppositeVector;

                case 3:
                    // Chase Pac-Man until Pac-Man is within eight tiles.
                    float distanceSquared =
                        Vector2.DistanceSquared(Center, playerCenter);

                    float eightTiles = 8 * 24;

                    if (distanceSquared <= eightTiles * eightTiles)
                        return _cornerPosition;

                    return playerCenter;

                default:
                    return playerCenter;
            }
        }

        private Vector2 GetDirectionToTarget(
            Vector2 target,
            List<Vector2> validDirections)
        {
            Vector2 bestDirection = validDirections[0];
            float bestDistance = float.MaxValue;

            foreach (Vector2 direction in validDirections)
            {
                Vector2 nextPosition =
                    Center + direction * 24f;

                float distance =
                    Vector2.DistanceSquared(nextPosition, target);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestDirection = direction;
                }
            }

            return bestDirection;
        }

        private Vector2 GetDirectionTowards(
            Vector2 targetVector,
            List<Vector2> validDirections)
        {
            Vector2 preferred;

            if (Math.Abs(targetVector.X) > Math.Abs(targetVector.Y))
            {
                preferred = targetVector.X < 0
                    ? new Vector2(-1, 0)
                    : new Vector2(1, 0);
            }
            else
            {
                preferred = targetVector.Y < 0
                    ? new Vector2(0, -1)
                    : new Vector2(0, 1);
            }

            if (validDirections.Contains(preferred))
                return preferred;

            return validDirections[Random.Shared.Next(validDirections.Count)];
        }

        private Vector2 GetClockwiseDirection(
            List<Vector2> validDirections)
        {
            // Clockwise order: right, down, left, up.
            Vector2[] clockwise =
            {
                new Vector2(1, 0),
                new Vector2(0, 1),
                new Vector2(-1, 0),
                new Vector2(0, -1)
            };

            int currentIndex =
                Array.IndexOf(clockwise, _direction);

            for (int i = 1; i <= clockwise.Length; i++)
            {
                Vector2 candidate =
                    clockwise[(currentIndex + i) % clockwise.Length];

                if (validDirections.Contains(candidate))
                    return candidate;
            }

            return validDirections[0];
        }

        private void MoveToSpawn(GameTime gameTime)
        {
            const float EatenSpeed = 180f;

            float deltaTime =
                (float)gameTime.ElapsedGameTime.TotalSeconds;

            Vector2 toSpawn = _startPosition - Position;
            float distance = toSpawn.Length();

            if (distance <= EatenSpeed * deltaTime)
            {
                Position = _startPosition;

                IsEaten = false;
                _hasReturnedAfterBeingEaten = true;
                IsImmuneToFrightened = true;
                _direction = Vector2.Zero;
                _hasChosenAtCurrentTile = false;

                return;
            }

            Position += Vector2.Normalize(toSpawn) *
                        EatenSpeed *
                        deltaTime;
        }
        public void BecomeFrightenedAgain()
        {
            if (_hasReturnedAfterBeingEaten)
            {
                IsImmuneToFrightened = false;
                _hasReturnedAfterBeingEaten = false;
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            int frame = IsEaten ? 4 : ColorFrame;

            Rectangle source =
                new Rectangle(frame * 15, 0, 15, _texture.Height);

            spriteBatch.Draw(_texture, Bounds, source, Color.White);
        }

        public void DrawFrightened(SpriteBatch spriteBatch)
        {
            if (IsEaten)
            {
                Draw(spriteBatch);
                return;
            }

            Rectangle source =
                new Rectangle(5 * 15, 0, 15, _texture.Height);

            spriteBatch.Draw(_texture, Bounds, source, Color.White);
        }
    }
}