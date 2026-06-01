using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Reusable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PixelAdventure
{
	public class Fruit : InteractiveGameEntity, IBoundingBoxCollider
	{
		private AnimationHandler fruitAnimationHandler;
		public Rectangle BoundingBox => new Rectangle((int)Position.X - 6, (int)Position.Y - 8, 11, 14);

		public Fruit(string name, Vector2 position, DataCache<Texture2D> textureCache, string textureKey) : base(textureCache, textureKey)
		{
			Name = name;
			LocalPosition = position;
			SourceRectangle = new Rectangle(0, 0, 32, 32);
			Origin = new Vector2(16, 16);
			fruitAnimationHandler = new AnimationHandler();
			var fruitAnimation = new Animation(name, new Point(32, 32), .075f, Enumerable.Range(0, 16).ToArray());
			fruitAnimationHandler.InitializeAnimation(name, fruitAnimation);

			fruitAnimationHandler.SetAnimation(name);
		}


		public override void Update(GameTime gameTime)
		{
			base.Update(gameTime, fruitAnimationHandler);


		}


	}
}
