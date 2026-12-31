
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PacMan
{
    public class Wall : MazeTile
    {
        public Wall(Vector2 position, int size, Texture2D texture, Rectangle sourceBounds)
            : base(position, size, texture, sourceBounds)
        {
        }
    }
}
