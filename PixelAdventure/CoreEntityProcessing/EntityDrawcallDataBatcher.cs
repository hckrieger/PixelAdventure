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

		public EntityDrawcallDataBatcher(DataCache<Texture2D> textureCache)
		{
			entityManager = new EntityManager();
			this.textureCache = textureCache;
		}

		//public void Update()
		//{

		//	for (int i = 0; i < entityManager.GetEntities().Count; i++)
		//	{
		//		var entity = entityManager.GetEntities()[i];
				

		//	}
		//}


		public void Render(SpriteBatch spriteBatch)
		{

			foreach (var entity in entityManager.GetEntities())
			{
				if (entity.EntityCategory == Entity.Category.Neither)
					return;

				if (entity.EntityCategory == Entity.Category.Renderable)
				{
					var id = entity.Id;

					spriteBatch.Draw(
						textureCache.GetData(MainData.SpriteData.TextureString[id]),
						MainData.TransformData.Position[id],
						MainData.SpriteData.SourceRectangle[id],
						MainData.SpriteData.Color[id],
						MainData.TransformData.Rotation[id],
						MainData.SpriteData.Origin[id],
						MainData.TransformData.Scale[id],
						MainData.SpriteData.SpriteEffects[id],
						MainData.SpriteData.LayerDepth[id]
					);
				}
			}
		}
	}
}
