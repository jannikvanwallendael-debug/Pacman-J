using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PacMan
{
    public abstract class Pellet : GameObject
    {
        protected Texture2D PixelTexture { get; }

        public abstract int Points { get; }

        protected Pellet(Vector2 position, int size, Texture2D pixel) : base(position, size, size)
        {
            PixelTexture = pixel;
        }

        public override void Update(GameTime gameTime)
        {
        }
    }
}