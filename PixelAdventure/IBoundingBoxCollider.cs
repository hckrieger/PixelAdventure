using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace PixelAdventure
{
	public interface IBoundingBoxCollider
	{
		public Rectangle BoundingBox { get; }

	}
}
