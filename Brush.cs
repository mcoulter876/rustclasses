using System;
using UnityEngine;

namespace Painting
{
	// Token: 0x020013CD RID: 5069
	[Serializable]
	public class Brush
	{
		// Token: 0x04006DE3 RID: 28131
		public float spacing;

		// Token: 0x04006DE4 RID: 28132
		public Vector2 brushSize;

		// Token: 0x04006DE5 RID: 28133
		public Texture2D texture;

		// Token: 0x04006DE6 RID: 28134
		public Color color;

		// Token: 0x04006DE7 RID: 28135
		public bool erase;
	}
}
