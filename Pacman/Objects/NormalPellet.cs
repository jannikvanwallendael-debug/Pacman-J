using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PacMan
{
    public class NormalPellet : Pellet
    {
        public override int Points => 10;

        public NormalPellet(Vector2 position, Texture2D pixel) : base(position, 6, pixel)
        {
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(PixelTexture, Bounds, Color.Wheat);
        }
    }
}