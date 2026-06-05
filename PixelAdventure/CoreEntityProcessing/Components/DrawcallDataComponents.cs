using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace PixelAdventure.CoreEntityProcessing.Components
{

	public static class MainData
	{
		public static TransformData TransformData = new TransformData();
		public static RenderableData SpriteData = new RenderableData();
	}
	public struct TransformData
	{
		public Vector2[] Position;
		public float[] Rotation;
		public int[] Scale;
		public bool[] Active;
	}

	public struct RenderableData
	{
		public string[] TextureString;
		public Rectangle[] SourceRectangle;
		public Color[] Color;
		public Vector2[] Origin;
		public SpriteEffects[] SpriteEffects;
		public float[] LayerDepth;
		public bool[] Visible;
	}

	public struct TransformDataInstance
	{
		public Vector2 Position;
		public float Rotation;
		public int Scale;
		public bool Active;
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
	}
}
