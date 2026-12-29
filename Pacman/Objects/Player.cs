using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace PacMan
{
    public class Player : GameObject
    {
        private readonly Texture2D _texture;

        private const float Speed = 110f;

        private Vector2 _direction = Vector2.Zero;
        private Vector2 _requestedDirection = Vector2.Zero;
        private Vector2 _facingDirection = Vector2.UnitX;
        public Vector2 FacingDirection => _facingDirection;

        private float _animationTimer;
        private int _frame;

        private KeyboardState _previousKeyboardState;

        public Player(Vector2 position, Texture2D texture) : base(position, 18, 18)
        {
            _texture = texture;
        }

        public override void Update(GameTime gameTime)
        {
        }

        public void Update(GameTime gameTime, Maze maze)
        {
            ReadInput();

            if (maze.IsAtTileCenter(Position, Width, Height))
            {
                Position = maze.SnapToGrid(Position, Width, Height);

                UpdateDirection(maze);
            }

            if (_direction != Vector2.Zero)
            {
                Move(gameTime, maze);
            }
            else
            {
                _frame = 0;
                _animationTimer = 0f;
            }
        }

        private void UpdateDirection(Maze maze)
        {
            // Change direction only when the requested path is open.
            if (CanMoveInDirection(maze, _requestedDirection))
            {
                _direction = _requestedDirection;
                _facingDirection = _direction;
                return;
            }

            // If the current direction is blocked, stop at the wall.
            if (_direction != Vector2.Zero && !CanMoveInDirection(maze, _direction))
            {
                _direction = Vector2.Zero;
            }
        }

        private void ReadInput()
        {
            KeyboardState keyboard = Keyboard.GetState();

            Vector2 direction = GetNewInputDirection(keyboard);

            if (direction != Vector2.Zero)
                _requestedDirection = direction;

            _previousKeyboardState = keyboard;
        }

        private Vector2 GetNewInputDirection(KeyboardState keyboard)
        {
            if (IsNewKeyPress(keyboard, Keys.Left) || IsNewKeyPress(keyboard, Keys.Q))
            {
                return new Vector2(-1, 0);
            }

            if (IsNewKeyPress(keyboard, Keys.Right) || IsNewKeyPress(keyboard, Keys.D))
            {
                return new Vector2(1, 0);
            }

            if (IsNewKeyPress(keyboard, Keys.Up) || IsNewKeyPress(keyboard, Keys.Z))
            {
                return new Vector2(0, -1);
            }

            if (IsNewKeyPress(keyboard, Keys.Down) || IsNewKeyPress(keyboard, Keys.S))
            {
                return new Vector2(0, 1);
            }

            return Vector2.Zero;
        }

        private bool IsNewKeyPress(KeyboardState keyboard, Keys key)
        {
            return keyboard.IsKeyDown(key) && !_previousKeyboardState.IsKeyDown(key);
        }

        private bool CanMoveInDirection(Maze maze, Vector2 direction)
        {
            if (direction == Vector2.Zero)
                return false;

            Vector2 testPosition = Position + direction * 2f;

            Rectangle testBounds = new Rectangle((int)testPosition.X, (int)testPosition.Y, Width, Height);

            return maze.CanMove(testBounds);
        }

        private void Move(GameTime gameTime, Maze maze)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            float distance = Speed * deltaTime;

            Vector2 nextPosition = Position + _direction * distance;

            Rectangle nextBounds = new Rectangle((int)nextPosition.X, (int)nextPosition.Y, Width, Height);

            if (maze.CanMove(nextBounds))
            {
                Position = nextPosition;

                Vector2 teleportedPosition = Position;

                if (maze.TryTeleport(
                        ref teleportedPosition,
                        Width,
                        Height,
                        _direction))
                {
                    Position = teleportedPosition;
                }
            }
            else
            {
                // Stop exactly on the current tile.
                Position = maze.SnapToGrid(Position, Width, Height);

                _direction = Vector2.Zero;
                _requestedDirection = Vector2.Zero;
            }

            _animationTimer += deltaTime;

            if (_animationTimer >= 0.12f)
            {
                _frame = (_frame + 1) % 2;
                _animationTimer = 0f;
            }
        }

        public void Reset(Vector2 position)
        {
            Position = position;
            _direction = Vector2.Zero;
            _requestedDirection = Vector2.Zero;
            _facingDirection = Vector2.UnitX;
            _frame = 0;
            _animationTimer = 0f;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            int frameWidth = _texture.Width / 2;

            Rectangle source = new Rectangle(_frame * frameWidth, 0, frameWidth, _texture.Height);

            float rotation = 0f;
            SpriteEffects spriteEffects = SpriteEffects.None;

            if (_facingDirection == new Vector2(-1, 0))
            {
                // Mirror the image instead of rotating it upside down.
                spriteEffects = SpriteEffects.FlipHorizontally;
            }
            else if (_facingDirection == new Vector2(0, -1))
            {
                rotation = -MathHelper.PiOver2;
            }
            else if (_facingDirection == new Vector2(0, 1))
            {
                rotation = MathHelper.PiOver2;
            }

            Vector2 center = Position + new Vector2(Width / 2f, Height / 2f);

            Vector2 origin = new Vector2(source.Width / 2f, source.Height / 2f);

            const float TextureScale = 1.4f;

            Vector2 scale = new Vector2(Width * TextureScale / source.Width, Height * TextureScale / source.Height);

            spriteBatch.Draw(_texture, center, source, Color.White, rotation, origin, scale, spriteEffects, 0f);
        }
    }
}