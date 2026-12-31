using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PacMan
{
    public sealed class PortalTile : MazeTile
    {
        public PortalTile(Vector2 position, Texture2D texture, Rectangle sourceBounds)
            : base(position, 24, texture, sourceBounds)
        {
        }
    }
}
