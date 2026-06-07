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
		private List<Entity> entities = new List<Entity>();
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

			entity.TransformInstance = transformDataInstance ?? new TransformDataInstance
			{
				Position = Vector2.Zero,
				Rotation = 0f,
				Scale = 1,
				Active = true
			};

			entity.SpriteRenderInstance = spriteRenderDataInstance ?? new RenderableDataInstance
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
		private EntityManager entityManager; 
		private TransformDataInstance transformInstance;
		public TransformDataInstance TransformInstance
		{
			get
			{
				return new TransformDataInstance
				{
					Position = entityManager.TransformDataSet.Position[Id],
					Rotation = entityManager.TransformDataSet.Rotation[Id],
					Scale = entityManager.TransformDataSet.Scale[Id],
					Active = entityManager.TransformDataSet.Active[Id]
				};
			}

			set
			{

				

				entityManager.TransformDataSet.Position[Id] = value.Position;
				entityManager.TransformDataSet.Rotation[Id] = value.Rotation;
				entityManager.TransformDataSet.Scale[Id] = value.Scale;
				entityManager.TransformDataSet.Active[Id] = value.Active;
			}
		}

		public RenderableDataInstance SpriteRenderInstance
		{
			get
			{
				return new RenderableDataInstance
				{
					TextureString = entityManager.SpriteDataSet.TextureString[Id],
					SourceRectangle = entityManager.SpriteDataSet.SourceRectangle[Id],
					Color = entityManager.SpriteDataSet.Color[Id],
					Origin = entityManager.SpriteDataSet.Origin[Id],
					SpriteEffects = entityManager.SpriteDataSet.SpriteEffects[Id],
					LayerDepth = entityManager.SpriteDataSet.LayerDepth[Id],
					Visible = entityManager.SpriteDataSet.Visible[Id]
				};
			}
			set
			{
				entityManager.SpriteDataSet.TextureString[Id] = value.TextureString;
				entityManager.SpriteDataSet.SourceRectangle[Id] = value.SourceRectangle;
				entityManager.SpriteDataSet.Color[Id] = value.Color;
				entityManager.SpriteDataSet.Origin[Id] = value.Origin;
				entityManager.SpriteDataSet.SpriteEffects[Id] = value.SpriteEffects;
				entityManager.SpriteDataSet.LayerDepth[Id] = value.LayerDepth;
				entityManager.SpriteDataSet.Visible[Id] = value.Visible;
			}
		}
		public int Id { get; private set; } = nextId++;

		public Entity(EntityManager entityManager)
		{
			this.entityManager = entityManager;
		}


	}





}
