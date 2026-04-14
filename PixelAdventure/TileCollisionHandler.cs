using Microsoft.Xna.Framework;
using Reusable;
using System;
using System.Collections.Generic;
using System.Text;

namespace PixelAdventure
{
	public class TileCollisionHandler
	{
		private TiledMap tilemap;
		public TileCollisionHandler(TiledMap tilemap)
		{
			this.tilemap = tilemap;
		}

		public void Update(GameTime gameTime, Rectangle boundingBox, ref Vector2 position, ref Vector2 previousPosition, ref Vector2 velocity, ref bool isGrounded)
		{
			Rectangle bbox = boundingBox;
			Point topLeftTile = GetTileCoordinates(new Vector2(bbox.Left, bbox.Top)) - new Point(1, 1);
			Point bottomRightTile = GetTileCoordinates(new Vector2(bbox.Right, bbox.Bottom)) + new Point(1, 1);




			for (int y = topLeftTile.Y; y <= bottomRightTile.Y; y++)
			{
				for (int x = topLeftTile.X; x <= bottomRightTile.X; x++)


				{

					foreach (var layer in tilemap.Layers)
					{
						if (layer.Type != "tilelayer")
							continue;

						if (layer.Properties == null)
							continue;


						string collisionType = layer.Properties.GetValue<string>("CollisionType");

						Vector2 tilePosition = new Vector2(x * tilemap.TileWidth, y * tilemap.TileHeight);



						Rectangle tileBounds = new Rectangle((int)tilePosition.X, (int)tilePosition.Y, tilemap.TileWidth, tilemap.TileHeight);

						if (!tileBounds.Intersects(bbox))
							continue;



						if (collisionType != "Impassable")
							continue;

						if (layer.Data[Utils.CoordinateToIndex(x, y, tilemap.Width)] == 0)
							continue;


						Rectangle overlap = Utils.CalculateIntersection(bbox, tileBounds);


						if (overlap.Width < overlap.Height)
						{
							if ((velocity.X >= 0 && bbox.Center.X < tileBounds.Left) ||
								(velocity.X <= 0 && bbox.Center.X > tileBounds.Right))
							{
								position = new Vector2(previousPosition.X, position.Y);
								velocity.X = 0;
							}


						}
						else
						{
							if (velocity.Y >= 0 && bbox.Center.Y < tileBounds.Top && overlap.Width > 2)
							{


								isGrounded = true;
								velocity.Y = 0;
								position = new Vector2(position.X, tileBounds.Top);

							}
							else if (velocity.Y <= 0 && bbox.Center.Y > tileBounds.Bottom && overlap.Height > 2)
							{
								position = new Vector2(position.X, previousPosition.Y);
								velocity.Y = 0;
							}


						}

					}

				}
			}
		}

		public Point GetTileCoordinates(Vector2 position)
		{
			return new Point((int)Math.Floor(position.X / tilemap.TileWidth), (int)Math.Floor(position.Y / tilemap.TileHeight));
		}
	}


}
