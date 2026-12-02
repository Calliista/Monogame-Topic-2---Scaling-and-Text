using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Monogame_Topic_2___Scaling_and_Text
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Rectangle window;
        Texture2D circleTexture, rectangleTexture;
        SpriteFont textFont;
        Rectangle yellowrect;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0,0,800,600);
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.ApplyChanges();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            circleTexture = Content.Load<Texture2D>("circle");
            rectangleTexture = Content.Load<Texture2D>("rectangle");
            textFont = Content.Load<SpriteFont>("Textfont");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Aquamarine);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            _spriteBatch.Draw(rectangleTexture, new Rectangle(0, 350, 800, 600), Color.Lavender);

            _spriteBatch.Draw(rectangleTexture, new Rectangle(200, 250, 400, 200), Color.SaddleBrown);

            _spriteBatch.Draw(circleTexture, new Rectangle(200, 350, 400, 200), Color.SaddleBrown);

            _spriteBatch.Draw(circleTexture, new Rectangle(200, 290, 400, 200), Color.Wheat);

            _spriteBatch.Draw(circleTexture, new Rectangle(200, 265, 400, 200), Color.SaddleBrown);

            _spriteBatch.Draw(circleTexture, new Rectangle(200, 220, 400, 200), Color.Wheat);

            _spriteBatch.Draw(circleTexture, new Rectangle(200, 200, 400, 200), Color.SaddleBrown);

            _spriteBatch.Draw(circleTexture, new Rectangle(195, 150, 410, 200), Color.White);

            _spriteBatch.Draw(circleTexture, new Rectangle(230, 160, 340, 150), Color.Wheat);

            _spriteBatch.Draw(rectangleTexture, new Rectangle(290, 150, 25, 80), Color.Gold);
            _spriteBatch.Draw(circleTexture, new Rectangle(290, 220, 25, 20), Color.Gold);
            _spriteBatch.Draw(circleTexture, new Rectangle(290, 140, 25, 20), Color.Yellow);

            _spriteBatch.Draw(rectangleTexture, new Rectangle(490, 150, 25, 80), Color.HotPink);
            _spriteBatch.Draw(circleTexture, new Rectangle(490, 220, 25, 20), Color.HotPink);
            _spriteBatch.Draw(circleTexture, new Rectangle(490, 140, 25, 20), Color.Pink);

            _spriteBatch.Draw(rectangleTexture, new Rectangle(390, 130, 25, 80), Color.CornflowerBlue);
            _spriteBatch.Draw(circleTexture, new Rectangle(390, 200, 25, 20), Color.CornflowerBlue);
            _spriteBatch.Draw(circleTexture, new Rectangle(390, 120, 25, 20), Color.LightBlue);

            _spriteBatch.DrawString(textFont, "3", new Vector2(390, 230), Color.CornflowerBlue);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
