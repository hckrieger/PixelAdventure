using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Reusable;
using Reusable.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace PixelAdventure.InteractiveGameEntities
{
	public class Player : InteractiveGameEntity, IBoundingBoxCollider
	{
		

		//public Vector2 Position { get; set; }
		private Texture2D texture;
		private Vector2 velocity;
		//private Rectangle SourceRectangle;
		private bool isGrounded = false;
		private Rectangle localBoundingBox;

		private TiledMap tilemap;
		private bool hasDoubleJumped = false;
		private bool isDoubleJumping = false;

		const float gravity = 900;
		const float maxFallSpeed = 700;
		int collisions;
		//private SpriteEffects spriteEffects;
		private float frameTime;
		private int speed;
		private int jumpVelocity;

		private Dictionary<string, Animation> animations;
		private Animation CurrentAnimation;

		private AnimationHandler playerAnimationHandler;

		private TiledObject data;

		private TileCollisionHandler tileCollisionHandler;
		private CameraManager cameraManager;	

		private Dictionary<InputManager.InputAction, Func<bool>> input;
		public Rectangle BoundingBox
		{
			get
			{
				Rectangle spriteBounds = new Rectangle((int)Position.X - (int)OriginToBottomCenter().X, (int)Position.Y - (int)OriginToBottomCenter().Y, 32, 32);
				spriteBounds.X += 7;
				spriteBounds.Width -= 14;
				spriteBounds.Height += 1;
				return spriteBounds;
			}

		}



		private Vector2 OriginToBottomCenter()
		{
			return new Vector2(SourceRectangle.Width / 2, SourceRectangle.Height);
		}


		private DataCache<Texture2D> textureCache;

		private int screenWidth;


		public Player(TiledObject data, DataCache<Texture2D> textureCache, string textureKey, TilemapManager tilemapManager, Dictionary<InputManager.InputAction, Func<bool>> input, CameraManager cameraManager) : base(textureCache, textureKey)
		{
			Name = data.Name;	
			LocalPosition = new Vector2(data.X, data.Y);
			SourceRectangle = new Rectangle(0, 0, 32, 32);
			Origin = OriginToBottomCenter();
			speed = data.Properties.GetValue<int>("Speed");
			jumpVelocity = data.Properties.GetValue<int>("Jump Velocity");
			this.textureCache = textureCache;
			this.cameraManager = cameraManager;
			screenWidth = cameraManager.CameraBounds.Width;

			tilemap = tilemapManager.TiledMap;

			tileCollisionHandler = new TileCollisionHandler(tilemap);

			this.input = input;
			animations = new Dictionary<string, Animation>();
			playerAnimationHandler = new AnimationHandler();

			var runAnimation = new Animation("playerRun", new Point(32, 32), .03f, Enumerable.Range(0, 11).ToArray());
			playerAnimationHandler.InitializeAnimation(runAnimation.TextureName, runAnimation);

			var idleAnimation = new Animation("playerIdle", new Point(32, 32), .075f, Enumerable.Range(0, 10).ToArray());
			playerAnimationHandler.InitializeAnimation(idleAnimation.TextureName, idleAnimation);

			var jumpAnimation = new Animation("playerJump", new Point(32, 32), 0f, [0]);
			playerAnimationHandler.InitializeAnimation(jumpAnimation.TextureName, jumpAnimation);

			var fallAnimation = new Animation("playerFall", new Point(32, 32), 0f, [0]);
			playerAnimationHandler.InitializeAnimation(fallAnimation.TextureName, fallAnimation);

			var doubleJumpAnimation = new Animation("playerDoubleJump", new Point(32, 32), .05f, Enumerable.Range(0, 5).ToArray(), AnimationType.Once, () => { isDoubleJumping = false; });
			playerAnimationHandler.InitializeAnimation(doubleJumpAnimation.TextureName, doubleJumpAnimation);

			playerAnimationHandler.SetAnimation("playerIdle");
		}



		public override void Update(GameTime gameTime)
		{

			
			Vector2 previousPosition = Position;
			ApplyGravity(gameTime);
			LocalPosition += velocity * (float)gameTime.ElapsedGameTime.TotalSeconds;
			collisions = 0;
			tileCollisionHandler.Update(gameTime, BoundingBox, ref LocalPosition, ref previousPosition, ref velocity, ref isGrounded);
			Vector2 direction;
			SetInputScheme(out direction);

			if (isGrounded)
				hasDoubleJumped = false;




			var halfWidth = cameraManager.CameraBounds.Width * .5f;


			Vector2 moveRightOffset = new Vector2(-70, 0);
			Vector2 moveLeftOffset = new Vector2(70, 0);
			Vector2 targetOffset = SpriteEffects == SpriteEffects.FlipHorizontally ? moveLeftOffset : moveRightOffset;

			cameraManager.ScreenOffset = Vector2.Lerp(cameraManager.ScreenOffset, targetOffset, .025f);
			cameraManager.Location = new Vector2(Position.X, Position.Y);

			// Vector2 lerpedPosition = 




			SetAnimationScheme(direction);

			
			velocity.X = speed * direction.X;

			base.Update(gameTime, playerAnimationHandler);
		}

		private void SetInputScheme(out Vector2 direction)
		{
			if (input[InputManager.InputAction.Jump].Invoke() && isGrounded)
			{
				velocity.Y = -jumpVelocity;
				isGrounded = false;
			}
			else if (input[InputManager.InputAction.Jump].Invoke() && !isGrounded && velocity.Y < -jumpVelocity / 2)
			{
				velocity.Y = -(jumpVelocity / 2);
			}

			if (!isGrounded && !hasDoubleJumped && !isDoubleJumping)
			{
				if (input[InputManager.InputAction.Jump].Invoke() && velocity.Y != -jumpVelocity)
				{
					isDoubleJumping = true;
					hasDoubleJumped = true;
					velocity.Y = -jumpVelocity;
				}

			}

			direction = Vector2.Zero;
			
			if (input[InputManager.InputAction.MoveLeft].Invoke())
			{
				direction = new Vector2(-1, 0);
				SpriteEffects = SpriteEffects.FlipHorizontally;

			}

			else if (input[InputManager.InputAction.MoveRight].Invoke())
			{
				direction = new Vector2(1, 0);
				SpriteEffects = SpriteEffects.None;

			}


		}

		private void SetAnimationScheme(Vector2 direction)
		{
			if (direction.X != 0 && isGrounded)
				playerAnimationHandler.SetAnimation("playerRun");


			if (direction == Vector2.Zero)
				playerAnimationHandler.SetAnimation("playerIdle");


			if (!isGrounded)
			{
				
				if (!isDoubleJumping)
				{
					if (velocity.Y < 0)
					{
						playerAnimationHandler.SetAnimation("playerJump");
					}
					else
					{
						playerAnimationHandler.SetAnimation("playerFall");

					}
				} else 
				{
						playerAnimationHandler.SetAnimation("playerDoubleJump");
				}

			}
		}

		private void ApplyGravity(GameTime gameTime)
		{
			velocity.Y += gravity * (float)gameTime.ElapsedGameTime.TotalSeconds;
			if (velocity.Y > maxFallSpeed)
				velocity.Y = maxFallSpeed;

		}
		

	

	
	

		//public void Draw(SpriteBatch spriteBatch)
		//{
		//	var currentAnimation = playerAnimationHandler.CurrentAnimation;
		//	var sourceRectangle = new Rectangle(currentAnimation.Index * currentAnimation.FrameSize.X, 0, currentAnimation.FrameSize.X, currentAnimation.FrameSize.Y);
		//	spriteBatch.Draw(textureCache.GetData(currentAnimation.TextureName), new Vector2((float)Math.Round(Position.X), (float)Math.Round(Position.Y)), sourceRectangle, Color.White, 0, OriginToBottomCenter(), 1f, spriteEffects, 1f);
		//}
	}
}

	