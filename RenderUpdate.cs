using System;
using UnityEngine;

namespace Instancing
{
	// Token: 0x02001458 RID: 5208
	public struct RenderUpdate
	{
		// Token: 0x04006FF5 RID: 28661
		public uint PrefabId;

		// Token: 0x04006FF6 RID: 28662
		public NetworkableId NetworkId;

		// Token: 0x04006FF7 RID: 28663
		public int Grade;

		// Token: 0x04006FF8 RID: 28664
		public ulong Skin;

		// Token: 0x04006FF9 RID: 28665
		public ulong ModelState;

		// Token: 0x04006FFA RID: 28666
		public Vector3 Position;

		// Token: 0x04006FFB RID: 28667
		public Quaternion Rotation;

		// Token: 0x04006FFC RID: 28668
		public Color CustomColor;

		// Token: 0x04006FFD RID: 28669
		public int CustomColorIndex;

		// Token: 0x04006FFE RID: 28670
		public bool IsGlobalUpdate;

		// Token: 0x04006FFF RID: 28671
		public bool InsideNetworkRange;
	}
}
