using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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
		private int numberOfEntities;
		public TransformData TransformDataSet;
		public RenderableData SpriteDataSet;
		public EntityManager(int numberOfEntities)
		{
			TransformDataSet = new TransformData(numberOfEntities);
			SpriteDataSet = new RenderableData(numberOfEntities);
		}
		public List<Entity> GetEntities()
		{
			return entities;
		}

		public void AddEntity(Entity entity, TransformDataInstance? transformDataInstance = null, RenderableDataInstance? spriteRenderDataInstance = null)
		{
			int id = entity.Id;
			entity.TransformDataSet = TransformDataSet;
			entity.SpriteDataSet = SpriteDataSet;

			entity.TransformData = transformDataInstance ?? new TransformDataInstance
			{
				Position = Vector2.Zero,
				Rotation = 0f,
				Scale = 1,
				Active = true
			};

			entity.SpriteData = spriteRenderDataInstance ?? new RenderableDataInstance
			{
				TextureString = string.Empty,
				SourceRectangle = Rectangle.Empty,
				Color = Color.White,
				Origin = Vector2.Zero,
				SpriteEffects = SpriteEffects.None,
				LayerDepth = 0f,
				Visible = true
			};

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
		public TransformData TransformDataSet;
		public RenderableData SpriteDataSet;
		public TransformDataInstance TransformData
		{
			get
			{
				return new TransformDataInstance
				{
					Position = TransformDataSet.Position[Id],
					Rotation = TransformDataSet.Rotation[Id],
					Scale = TransformDataSet.Scale[Id],
					Active = TransformDataSet.Active[Id]
				};
			}

			set
			{

				

				TransformDataSet.Position[Id] = value.Position;
				TransformDataSet.Rotation[Id] = value.Rotation;
				TransformDataSet.Scale[Id] = value.Scale;
				TransformDataSet.Active[Id] = value.Active;
			}
		}

		public RenderableDataInstance SpriteData
		{
			get
			{
				return new RenderableDataInstance
				{
					TextureString = SpriteDataSet.TextureString[Id],
					SourceRectangle = SpriteDataSet.SourceRectangle[Id],
					Color = SpriteDataSet.Color[Id],
					Origin = SpriteDataSet.Origin[Id],
					SpriteEffects = SpriteDataSet.SpriteEffects[Id],
					LayerDepth = SpriteDataSet.LayerDepth[Id],
					Visible = SpriteDataSet.Visible[Id]
				};
			}
			set
			{
				SpriteDataSet.TextureString[Id] = value.TextureString;
				SpriteDataSet.SourceRectangle[Id] = value.SourceRectangle;
				SpriteDataSet.Color[Id] = value.Color;
				SpriteDataSet.Origin[Id] = value.Origin;
				SpriteDataSet.SpriteEffects[Id] = value.SpriteEffects;
				SpriteDataSet.LayerDepth[Id] = value.LayerDepth;
				SpriteDataSet.Visible[Id] = value.Visible;
			}
		}
		public int Id { get; private set; } = nextId++;




	}





}
