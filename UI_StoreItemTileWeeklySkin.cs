using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001998 RID: 6552
	public class UI_StoreItemTileWeeklySkin : UI_StoreItemTile
	{
		// Token: 0x04009084 RID: 36996
		[SerializeField]
		private bool applyIconColor;

		// Token: 0x04009085 RID: 36997
		[SerializeField]
		private bool animatedShimmers;

		// Token: 0x04009086 RID: 36998
		[SerializeField]
		private Image coloredGradient;

		// Token: 0x04009087 RID: 36999
		private static readonly Dictionary<IPlayerItemDefinition, Color> CachedGradientColors = new Dictionary<IPlayerItemDefinition, Color>();

		// Token: 0x04009088 RID: 37000
		private static readonly int ShimmerStrength = Shader.PropertyToID("_ShimmerStrength");

		// Token: 0x04009089 RID: 37001
		private static readonly int ShimmerSpeed = Shader.PropertyToID("_ShimmerSpeed");

		// Token: 0x0400908A RID: 37002
		[SerializeField]
		private float idleShimmerStrength;

		// Token: 0x0400908B RID: 37003
		[SerializeField]
		private float idleShimmerSpeed;

		// Token: 0x0400908C RID: 37004
		[SerializeField]
		private float hoverShimmerStrength = 0.154f;

		// Token: 0x0400908D RID: 37005
		[SerializeField]
		private float hoverShimmerSpeed = 0.03f;
	}
}
