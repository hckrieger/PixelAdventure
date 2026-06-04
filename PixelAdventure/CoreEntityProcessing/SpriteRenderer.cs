using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;

namespace PixelAdventure.CoreEntityProcessing
{
	public class SpriteRenderer
	{

		public SpriteRenderer() { }

		public void Render(SpriteBatch spriteBatch)
		{
			// Here you would implement the actual rendering logic using the SpriteRendering component of the entity.
			// This is a placeholder to show where the rendering code would go.
			
			for (int i = 0; i < objectRegistrar.Count; i++)
			{
				foreach (var entity in objectRegistrar[i])
				{
					if (entity.Visible)
						entity.Draw(spriteBatch);
				}
			}
		}
	}
}
