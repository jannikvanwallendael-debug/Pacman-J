
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PacMan
{
    public class Wall : GameObject
    {
        private Texture2D _texture;

        public Wall(Vector2 position, int size, Texture2D texture) : base(position, size, size)
        {
            _texture = texture;
        }

        public override void Update(GameTime gameTime)
        {
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, Bounds, Color.DarkBlue);
        }
    }
}
