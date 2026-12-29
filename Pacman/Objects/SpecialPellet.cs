using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PacMan
{
    public class SpecialPellet : Pellet
    {
        public override int Points => 50;

        public SpecialPellet(Vector2 position, Texture2D pixel) : base(position, 12, pixel)
        {
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(PixelTexture, Bounds, Color.White);
        }
    }
}