using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace PixelAdventure.CoreEntityProcessing.Components
{


	public struct TransformData
	{
		public Vector2[] Position;
		public  float[] Rotation;
		public  int[] Scale;
		public  bool[] Active;

		public TransformData(int capacity)
		{
			Position = new Vector2[capacity];
			Rotation = new float[capacity];
			Scale = new int[capacity];
			Active = new bool[capacity];
		}
	}

	public  struct RenderableData
	{
		public  string[] TextureString;
		public  Rectangle[] SourceRectangle;
		public  Color[] Color;
		public  Vector2[] Origin;
		public  SpriteEffects[] SpriteEffects;
		public  float[] LayerDepth;
		public  bool[] Visible;

		public RenderableData(int capacity)
		{
			TextureString = new string[capacity];
			SourceRectangle = new Rectangle[capacity];
			Color = new Color[capacity];
			Origin = new Vector2[capacity];
			SpriteEffects = new SpriteEffects[capacity];
			LayerDepth = new float[capacity];
			Visible = new bool[capacity];
		}
	}

	public struct TransformDataInstance
	{
		public Vector2 Position;
		public float Rotation;
		public int Scale;
		public bool Active;

		public TransformDataInstance()
		{
			Position = Vector2.Zero;
			Rotation = 0f;
			Scale = 1;
			Active = false;
		}
	}

	public struct RenderableDataInstance
	{
		public string TextureString;
		public Rectangle SourceRectangle;
		public Color Color;
		public Vector2 Origin;
		public SpriteEffects SpriteEffects;
		public float LayerDepth;
		public bool Visible;

		public RenderableDataInstance()
		{
			TextureString = string.Empty;
			SourceRectangle = Rectangle.Empty;
			Color = Color.White;
			Origin = Vector2.Zero;
			SpriteEffects = SpriteEffects.None;
			LayerDepth = 1f;
			Visible = false;
		}
	}
}
