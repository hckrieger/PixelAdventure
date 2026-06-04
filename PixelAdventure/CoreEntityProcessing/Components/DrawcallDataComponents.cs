using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace PixelAdventure.CoreEntityProcessing.Components
{
	public ref struct Transfrom
	{
		public Vector2[] Position;
		public Vector2[] Rotation;
		public Vector2[] Scale;
	}

	public ref struct SpriteRenderer
	{
		public string[] TextureString;
		public Rectangle[] SourceRectangle;
		public Color[] Color;
		public Vector2[] Origin;
		public SpriteEffects[] SpriteEffects;
		public float[] LayerDepth;
	}
}
