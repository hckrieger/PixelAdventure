using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Reusable;
using Reusable.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection.Emit;
using System.Text.Json;

namespace PixelAdventure
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private DisplayManager displayManager;
        private TilemapManager tileMapManager;
		private CameraManager cameraManager;
        private Texture2D rectangleTexture;
        private Dictionary<string, List<InteractiveGameEntity>> objectRegistrar = new Dictionary<string, List<InteractiveGameEntity>>();    
        private DataCache<Texture2D> textureCache;
        Player player;
        private InputManager inputManager;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
			
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
			textureCache = new DataCache<Texture2D>();
			tileMapManager = new TilemapManager(Content, "Data/Tilemaps/level.json", textureCache);
            displayManager = new DisplayManager(_graphics);
            inputManager = new InputManager(displayManager);
			
            displayManager.SetWindowSize(new Point(384, 216), 3);
		//	displayManager.ToggleFullScreen();

			var cameraBounds = new Rectangle(0, 0, displayManager.InternalResolution.X, displayManager.InternalResolution.Y);
			var worldBounds = new Rectangle(0, 0, tileMapManager.TiledMap.Width * tileMapManager.TiledMap.TileWidth, tileMapManager.TiledMap.Height * tileMapManager.TiledMap.TileWidth);
			cameraManager = new CameraManager(cameraBounds, worldBounds);
			tileMapManager.ForEachObject((layer, obj) =>
            {

				if (!objectRegistrar.ContainsKey(layer.Name))
					objectRegistrar[layer.Name] = new List<InteractiveGameEntity>();
				

				switch (obj.Name)
				{
					case "Player":
                        textureCache.AddData("playerIdle", Content.Load<Texture2D>("Main Characters/Ninja Frog/Idle (32x32)"));
                        textureCache.AddData("playerRun", Content.Load<Texture2D>("Main Characters/Ninja Frog/Run (32x32)"));
                        textureCache.AddData("playerJump", Content.Load<Texture2D>("Main Characters/Ninja Frog/Jump (32x32)"));
						textureCache.AddData("playerDoubleJump", Content.Load<Texture2D>("Main Characters/Ninja Frog/Double Jump (32x32)"));
						textureCache.AddData("playerFall", Content.Load<Texture2D>("Main Characters/Ninja Frog/Fall (32x32)"));
						
						player = new Player(obj, textureCache, "playerIdle", tileMapManager, inputManager, cameraManager);
						
						objectRegistrar[layer.Name].Add(player);
						break;
					
					case "Strawberry":
							textureCache.AddData(obj.Name, Content.Load<Texture2D>($"Items/Fruits/{obj.Name}"));
						var strawberry = new Fruit(obj.Name, new Vector2(obj.X, obj.Y), textureCache, obj.Name);
						objectRegistrar[layer.Name].Add(strawberry);
						break;
					case "Cherries":
							textureCache.AddData(obj.Name, Content.Load<Texture2D>($"Items/Fruits/{obj.Name}"));
						var cherries = new Fruit(obj.Name, new Vector2(obj.X, obj.Y), textureCache, obj.Name);
						objectRegistrar[layer.Name].Add(cherries);
						break;
					case "Orange":
							textureCache.AddData(obj.Name, Content.Load<Texture2D>($"Items/Fruits/{obj.Name}"));
						var apple = new Fruit(obj.Name, new Vector2(obj.X, obj.Y), textureCache, obj.Name);
						objectRegistrar[layer.Name].Add(apple);
						break;

				}

			});



		}

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

			// TODO: use this.Content to load your game content here

			rectangleTexture = new Texture2D(GraphicsDevice, 100, 100);
			Color[] color = new Color[100 * 100];

			for (int i = 0; i < 100 * 100; i++)
			{
				color[i] = Color.Green;
			}

			rectangleTexture.SetData(color);
		}

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            inputManager.Update();

			// TODO: Add your update logic here
			foreach (List<InteractiveGameEntity> interactiveEntityList in objectRegistrar.Values)
			{
				foreach (var interactiveGameEntity in interactiveEntityList)
				{
					interactiveGameEntity.Update(gameTime);
				}
			}

			Debug.WriteLine(cameraManager.TransformMatrix);

			base.Update(gameTime);
        }



        protected override void Draw(GameTime gameTime)
        {

			
			displayManager.DrawRenderTarget(_spriteBatch, () =>
            {

				// TODO: Add your drawing code here
	
				tileMapManager.Draw(_spriteBatch);

				foreach (List<InteractiveGameEntity> interactiveEntityList in objectRegistrar.Values)
				{
					foreach (var interactiveGameEntity in interactiveEntityList)
					{
						interactiveGameEntity.Draw(_spriteBatch);
					}
				}

				//   _spriteBatch.Draw(Content.Load<Texture2D>("Jump (32x32)"), new Vector2(64, 160), Color.White);
			}, cameraManager.TransformMatrix);



            base.Draw(gameTime);
        }





	}


}
