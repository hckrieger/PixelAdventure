using System;
using System.Collections.Generic;
using System.Text;

namespace PixelAdventure.CoreEntityProcessing
{
	public class Entity
	{
		private static int nextId = 0;

		public int Id { get; private set; } = nextId++;
	}
}
