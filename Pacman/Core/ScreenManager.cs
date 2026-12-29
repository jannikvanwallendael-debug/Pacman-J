
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PacMan
{
    public class ScreenManager
    {
        public GameScreen CurrentScreen { get; private set; }

        public ScreenManager(GameScreen startScreen)
        {
            CurrentScreen = startScreen;
        }
        public void ChangeScreen(GameScreen screen)
        {
            CurrentScreen = screen;
        }
        public void Update(GameTime gameTime)
        {
            CurrentScreen.Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            CurrentScreen.Draw(spriteBatch);
        }
    }
}
