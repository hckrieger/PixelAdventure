using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Reusable;
using System;
using System.Collections.Generic;
using System.Text;

namespace PixelAdventure.InteractiveGameEntities
{
	internal class Start : InteractiveGameEntity
	{
		public Start(DataCache<Texture2D> textureCache, string name, Vector2 position) : base(textureCache, name)
		{
			LocalPosition = position;
			Origin = new Vector2(40, 64);
		}
	}
}
