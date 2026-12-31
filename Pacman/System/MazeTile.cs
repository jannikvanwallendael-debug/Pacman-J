using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PacMan
{
    public abstract class MazeTile : GameObject
    {
        private readonly Texture2D _texture;
        private readonly Rectangle _sourceBounds;

        protected MazeTile(Vector2 position, int size, Texture2D texture, Rectangle sourceBounds)
            : base(position, size, size)
        {
            _texture = texture;
            _sourceBounds = sourceBounds;
        }

        public override void Update(GameTime gameTime)
        {
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, Bounds, _sourceBounds, Color.White);
        }
    }
}
