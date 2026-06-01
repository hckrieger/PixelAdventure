using System;
using System.Collections.Generic;
using System.Text;

namespace PixelAdventure
{
	public class CollisionEventArgs : EventArgs
	{
		public InteractiveGameEntity entity1, entity2;
		public CollisionEventArgs(InteractiveGameEntity entity1, InteractiveGameEntity entity2)
		{
			this.entity1 = entity1;
			this.entity2 = entity2;
		}
	}
}
