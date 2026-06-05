using Microsoft.Xna.Framework;
using PixelAdventure.CoreEntityProcessing.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace PixelAdventure.CoreEntityProcessing
{

	public class EntityManager
	{
		private List<Entity> entities;
		public EntityDrawcallDataBatcher entityDrawCallBatcher { get; set; }

		public EntityManager()
		{

		}
		public List<Entity> GetEntities()
		{
			return entities;
		}

		public void AddEntity(Entity entity, TransformDataInstance? transformDataInstance = null, RenderableDataInstance? spriteRenderDataInstance = null)
		{
			int id = entity.Id;
			entity.EntityCategory = Entity.Category.Neither;
			if (transformDataInstance.HasValue)
			{
				entity.EntityCategory = Entity.Category.UpdatableOnly;
				MainData.TransformData.Position[id] = transformDataInstance.Value.Position;
				MainData.TransformData.Rotation[id] = transformDataInstance.Value.Rotation;
				MainData.TransformData.Scale[id] = transformDataInstance.Value.Scale;
				MainData.TransformData.Active[id] = transformDataInstance.Value.Active;

			} else
			{
				MainData.TransformData.Position[id] = Vector2.Zero;
				MainData.TransformData.Rotation[id] = 0;
				MainData.TransformData.Scale[id] = 1;
				MainData.TransformData.Active[id] = false;
			}

			if (spriteRenderDataInstance.HasValue)
			{
				entity.EntityCategory = Entity.Category.Renderable;
				MainData.SpriteData.TextureString[id] = spriteRenderDataInstance.Value.TextureString;
				MainData.SpriteData.SourceRectangle[id] = spriteRenderDataInstance.Value.SourceRectangle;
				MainData.SpriteData.Color[id] = spriteRenderDataInstance.Value.Color;
				MainData.SpriteData.Origin[id] = spriteRenderDataInstance.Value.Origin;
				MainData.SpriteData.SpriteEffects[id] = spriteRenderDataInstance.Value.SpriteEffects;
				MainData.SpriteData.LayerDepth[id] = spriteRenderDataInstance.Value.LayerDepth;
				MainData.SpriteData.Visible[id] = spriteRenderDataInstance.Value.Visible;
			} else
			{
				MainData.SpriteData.TextureString[id] = string.Empty;
				MainData.SpriteData.SourceRectangle[id] = Rectangle.Empty;
				MainData.SpriteData.Color[id] = default;
				MainData.SpriteData.Origin[id] = Vector2.Zero;
				MainData.SpriteData.SpriteEffects[id] = default;
				MainData.SpriteData.LayerDepth[id] = default;
				MainData.SpriteData.Visible[id] = false;
			}

			entities.Add(entity);
		}

		public void RemoveEntity(Entity entity)
		{ 
			entities.Remove(entity);
		}	

		public Entity GetEntity(int id)
		{
			if (entities.FirstOrDefault(e => e.Id == id) is Entity entity)
			{
				return entity;
			}
			else
			{
				throw new Exception($"Entity with id {id} not found.");
			}
		}

		


	}

	public class Entity
	{
		private static int nextId = 0;

		public int Id { get; private set; } = nextId++;

		public enum Category
		{
			UpdatableOnly,
			Renderable,
			Neither
		}

		public Category EntityCategory { get; set; }


	}

	public class  MainComponentAccessor
	{
		public MainComponentAccessor()
		{
			
		}
	}
}
