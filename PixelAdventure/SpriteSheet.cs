using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace PixelAdventure
{
	public class SpriteSheet
	{
		private int index;

		private Point size;
		

		public SpriteSheet(int index, Point size)
		{
			this.index = index;
			this.size = size;
		}

		public Rectangle GetSourceRectangle(int index)
		{
			int rows = index / size.X;
			int cols = index % size.Y;

			return new Rectangle(rows * size.X, cols * size.Y, size.X, size.Y);
		}


		
	}
}
