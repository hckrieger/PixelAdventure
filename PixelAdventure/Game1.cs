using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PixelAdventure.CoreEntityProcessing;
using PixelAdventure.CoreEntityProcessing.Components;
using Reusable;
using Reusable.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text.Json;
using System.Threading;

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
        private Dictionary<string, List<Entity>> objectRegistrar = new Dictionary<string, List<Entity>>();    
		
        private DataCache<Texture2D> textureCache;
        Player player;
        private InputManager inputManager;
		public event EventHandler<CollisionEventArgs> CollisionEventHandler;
		private HUD HUD;

		List<InteractiveGameEntity> entitiesToRemove = new List<InteractiveGameEntity>();

		private EntityDrawcallDataBatcher entityDrawcallDataBatcher;
		private EntityManager entityManager;

		public enum InteractiveObjectName
		{
			Player
		}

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
            inputManager = new InputManager(displayManager, InputManager.BindingType.Platformer);
			
			
            displayManager.SetWindowSize(new Point(384, 216), 3);
			displayManager.ToggleFullScreen();

			CollisionEventHandler += (sender, e) => CollectFruit(e);
			

			var cameraBounds = new Rectangle(0, 0, displayManager.InternalResolution.X, displayManager.InternalResolution.Y);
			var worldBounds = new Rectangle(0, 0, tileMapManager.TiledMap.WorldPixelWidth, tileMapManager.TiledMap.WorldPixelHeight);
			cameraManager = new CameraManager(cameraBounds, worldBounds);
			HUD = new HUD(textureCache, cameraManager);

			entityManager = new EntityManager(25);
			entityDrawcallDataBatcher = new EntityDrawcallDataBatcher(entityManager, textureCache);

			tileMapManager.ForEachObject((layer, obj) =>
            {

				if (!objectRegistrar.ContainsKey(layer.Name))
					objectRegistrar[layer.Name] = new List<Entity>();
				

				switch (obj.Name)
				{
					//case "Player":
     //                   textureCache.AddData("playerIdle", Content.Load<Texture2D>("Main Characters/Ninja Frog/Idle (32x32)"));
     //                   textureCache.AddData("playerRun", Content.Load<Texture2D>("Main Characters/Ninja Frog/Run (32x32)"));
     //                   textureCache.AddData("playerJump", Content.Load<Texture2D>("Main Characters/Ninja Frog/Jump (32x32)"));
					//	textureCache.AddData("playerDoubleJump", Content.Load<Texture2D>("Main Characters/Ninja Frog/Double Jump (32x32)"));
					//	textureCache.AddData("playerFall", Content.Load<Texture2D>("Main Characters/Ninja Frog/Fall (32x32)"));
						
					//	player = new Player(obj, textureCache, "playerIdle", tileMapManager, inputManager.Binding, cameraManager);
					//	objectRegistrar[layer.Name].Add(player);
					//	break;
					
					//case "Fruit":
					//	string type = obj.Properties.GetValue<string>("FruitType").ToString();
					//	textureCache.AddData(type, Content.Load<Texture2D>($"Items/Fruits/{type}"));
					//	objectRegistrar[layer.Name].Add(new Fruit(type, new Vector2(obj.X, obj.Y), textureCache, type));
					//	break;

					case "End":
						textureCache.AddData(obj.Name, Content.Load<Texture2D>("Items/Checkpoints/End/End (Idle)"));
						//InteractiveGameEntity endEntity = new InteractiveGameEntity(textureCache, obj.Name);
						//objectRegistrar[layer.Name].Add(endEntity);

						TransformDataInstance transform = new TransformDataInstance
						{
							Position = new Vector2(obj.X, obj.Y),
							Rotation = 0f,
							Scale = 1,
							Active = true
						};

						RenderableDataInstance renderable = new RenderableDataInstance
						{
							TextureString = obj.Name,
							SourceRectangle = new Rectangle(0, 0, 64, 64),
							Color = Color.White,
							LayerDepth = 0.5f,
							SpriteEffects = SpriteEffects.None
						};

						cameraManager.Location = transform.Position;

						entityManager.AddEntity(new Entity(entityManager), transform, renderable);
						break;

				}

			});

			textureCache.AddData("letters", Content.Load<Texture2D>("Fonts/all_8x8"));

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
			//foreach (List<InteractiveGameEntity> interactiveEntityList in objectRegistrar.Values)
			//{
			//	foreach (var interactiveGameEntity in interactiveEntityList)
			//	{

			//		interactiveGameEntity.Update(gameTime);
			//	}
			//}


			//foreach (List<InteractiveGameEntity> interactiveEntityList in objectRegistrar.Values)
			//	foreach (List<InteractiveGameEntity> otherInteractiveEntityList in objectRegistrar.Values)
			//		InvokeCollision(interactiveEntityList, otherInteractiveEntityList);

			base.Update(gameTime);



			//if (entitiesToRemove.Count == 0)
			//	return;

			//	foreach (var layer in objectRegistrar.Values)
			//	{
			//		foreach (var entity in layer)
			//		{
			//			if (entitiesToRemove.Contains(entity))
			//			{
			//				layer.Remove(entity);
			//				break; 
			//			}
			//		}
			//	}

			//	entitiesToRemove.Clear();


			
        }


		private void InvokeCollision(List<InteractiveGameEntity> entityObjects, List<InteractiveGameEntity> otherEntityObjects)
		{
			foreach (InteractiveGameEntity interactiveGameEntity in entityObjects)
			{
				foreach (InteractiveGameEntity otherInteractiveGameEntity in otherEntityObjects)
				{
					if (interactiveGameEntity == otherInteractiveGameEntity)
						continue;

					if (interactiveGameEntity is IBoundingBoxCollider collider1 &&
						otherInteractiveGameEntity is IBoundingBoxCollider collider2 &&
						collider1.BoundingBox.Intersects(collider2.BoundingBox))
					{
						CollisionEventHandler?.Invoke(this, new CollisionEventArgs(interactiveGameEntity, otherInteractiveGameEntity));
					}
				}


			}
		}

		public void CollectFruit(CollisionEventArgs e)
		{
			if (e.entity1.GetType() == typeof(Fruit) && e.entity2.GetType() == typeof(Player))
			{
				switch (e.entity1.Name)
				{
					case "Cherries":
						HUD.AddScore(50);
						break;
					case "Strawberry":
						HUD.AddScore(100);
						break;
					case "Orange":
						HUD.AddScore(150);
						break;
					default:
						HUD.AddScore(75);
						break;
				}


				entitiesToRemove.Add(e.entity1);
			}
		}
		


		protected override void Draw(GameTime gameTime)
        {
			_graphics.GraphicsDevice.SetRenderTarget(displayManager.RenderTarget);

			_spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: cameraManager.TransformMatrix);
			tileMapManager.Draw(_spriteBatch);
			
			//foreach (List<InteractiveGameEntity> interactiveEntityList in objectRegistrar.Values)
			//{
			//	foreach (var interactiveGameEntity in interactiveEntityList)
			//	{
			//		interactiveGameEntity.Draw(_spriteBatch);
			//	}
			//}
			
			entityDrawcallDataBatcher.Render(_spriteBatch);

			_spriteBatch.End();

			_spriteBatch.Begin(samplerState: SamplerState.PointClamp);
			HUD.Draw(_spriteBatch);
			_spriteBatch.End();

			_graphics.GraphicsDevice.SetRenderTarget(null);


			_spriteBatch.Begin(samplerState: SamplerState.PointClamp);
			_spriteBatch.Draw(displayManager.RenderTarget, displayManager.AdjustedViewport, Color.White);
			_spriteBatch.End();

			//displayManager.DrawRenderTarget(_spriteBatch, () =>
			//         {

			//	// TODO: Add your drawing code here

			//	tileMapManager.Draw(_spriteBatch);
			//	HUD.Draw(_spriteBatch);
			//	foreach (List<InteractiveGameEntity> interactiveEntityList in objectRegistrar.Values)
			//	{
			//		foreach (var interactiveGameEntity in interactiveEntityList)
			//		{
			//			interactiveGameEntity.Draw(_spriteBatch);
			//		}
			//	}

			//	//   _spriteBatch.Draw(Content.Load<Texture2D>("Jump (32x32)"), new Vector2(64, 160), Color.White);
			//}, cameraManager.TransformMatrix);





			base.Draw(gameTime);
        }




	}

}
