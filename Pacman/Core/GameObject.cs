using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PacMan
{
    public abstract class GameObject
    {
        public Vector2 Position { get; set; }
        public bool IsActive { get; set; }

        public int Width { get; set; }
        public int Height { get; set; }

        public Rectangle Bounds
        {
            get
            {
                return new Rectangle((int)Position.X, (int)Position.Y, Width, Height);
            }
        }

        public bool IsCollidingWith(GameObject other)
        {
            return Bounds.Intersects(other.Bounds);
        }

        public GameObject(Vector2 position, int width, int height)
        {
            Position = position;
            Width = width;
            Height = height;
            IsActive = true;
        }

        public abstract void Update(GameTime gameTime);
        public abstract void Draw(SpriteBatch spriteBatch);
    }
}
