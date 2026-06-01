using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Reusable;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace PixelAdventure
{
	public class InteractiveGameEntity
	{
		protected Vector2 LocalPosition;
		
		protected Vector2 Position
		{
			get => Parent != null ? Parent.Position + LocalPosition : LocalPosition;
		}
		protected float Rotation = 0f;
		protected Vector2 Origin = Vector2.Zero;
		protected string TextureKey;
		private DataCache<Texture2D> textureCache;
		protected Rectangle SourceRectangle;
		protected Color Color = Color.White;
		protected Vector2 Scale = Vector2.One;
		protected SpriteEffects SpriteEffects = SpriteEffects.None;
		protected float LayerDepth = 0.5f;
		public string Name;
		private bool renderable = true;
		private InteractiveGameEntity Parent;

		public bool Visible { get; set; }
		public bool Active { get; set; } = true;

		public InteractiveGameEntity(DataCache<Texture2D> textureCache, string textureKey)
		{
			this.textureCache = textureCache;
			TextureKey = textureKey;

			if (SourceRectangle == Rectangle.Empty)
			{
				SourceRectangle = textureCache.GetData(TextureKey).Bounds;
			}
		}

		public InteractiveGameEntity()
		{
			renderable = false;
		}

		public void AddParent(InteractiveGameEntity entity)
		{
			if (entity != null)
				Parent = entity;
		}

		public void RemoveParent()
		{
			if (Parent != null)
			{
				LocalPosition = Position; // Flatten relative position into local
				Parent = null;
			} else
			{
				Debug.WriteLine("Tried to remove a parent entity where none exists");
			}

		}

		public virtual void Update(GameTime gameTime)
		{

		}

		public virtual void Update(GameTime gameTime, AnimationHandler animationState)
		{
			animationState.Update(gameTime);
			TextureKey = animationState.CurrentAnimation.TextureName;
			SourceRectangle = animationState.AnimationSourceRectangle;
			
		}

		public virtual void Draw(SpriteBatch spriteBatch)
		{
			if (!renderable)
				return;

			 
			var roundPosition = new Vector2((float)Math.Round(Position.X), (float)Math.Round(Position.Y));
			spriteBatch.Draw(textureCache.GetData(TextureKey), roundPosition, SourceRectangle, Color, Rotation, Origin,Scale, SpriteEffects, LayerDepth);
		}
	}



}
