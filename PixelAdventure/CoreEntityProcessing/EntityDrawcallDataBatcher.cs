using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelAdventure.CoreEntityProcessing.Components;
using Reusable;
using System;
using System.Collections.Generic;
using System.Text;

namespace PixelAdventure.CoreEntityProcessing
{
	public class EntityDrawcallDataBatcher
	{
		public EntityManager entityManager;
		private DataCache<Texture2D> textureCache;
		private TransformData TransformData;
		private RenderableData SpriteData;

		public EntityDrawcallDataBatcher(EntityManager entityManager, DataCache<Texture2D> textureCache)
		{
			this.textureCache = textureCache;
			this.entityManager = entityManager;	
			TransformData = entityManager.TransformDataSet;
			SpriteData = entityManager.SpriteDataSet;
		}

		


		public void Render(SpriteBatch spriteBatch)
		{

			foreach (var entity in entityManager.GetEntities())
			{
				
					var id = entity.Id;

					spriteBatch.Draw(
						textureCache.GetData(SpriteData.TextureString[id]),
						TransformData.Position[id],
						SpriteData.SourceRectangle[id],
						SpriteData.Color[id],
						TransformData.Rotation[id],
						SpriteData.Origin[id],
						TransformData.Scale[id],
						SpriteData.SpriteEffects[id],
						SpriteData.LayerDepth[id]
					);
				
			}
		}
	}
}
