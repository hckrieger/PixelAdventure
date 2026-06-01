using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Reusable;
using Reusable.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace PixelAdventure
{
	internal class HUD
	{
		private int score;
		public int Score
		{
			get => score;

			set
			{
				score = value;
				scoreFont.Text = $"Score: {score.ToString()}";
			}
		}
		private BitmapFont scoreFont;
		private DataCache<Texture2D> textureCache;
		private CameraManager cameraManager;

		public HUD(DataCache<Texture2D> textureCache, CameraManager cameraManager)
		{
			scoreFont = new BitmapFont("", Color.White, Alignment.Left, 1, "Fonts/all_8x8");
			this.textureCache = textureCache;
			Score = 0;
			this.cameraManager = cameraManager;
		}

		public void AddScore(int scoreToAdd)
		{
			Score += scoreToAdd;
		}

		public void ReduceScore(int scoreToReduce)
		{
			Score -= scoreToReduce;
		}



		public void Draw(SpriteBatch spriteBatch)
		{
			scoreFont.Position = new Vector2(10, 10);
			scoreFont.Draw(t => textureCache.GetData(t), spriteBatch);
		}

	}
}
