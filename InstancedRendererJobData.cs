using System;
using UnityEngine.Rendering;

namespace Instancing
{
	// Token: 0x02001448 RID: 5192
	public struct InstancedRendererJobData
	{
		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06007615 RID: 30229 RVA: 0x00299698 File Offset: 0x00297898
		public bool HasMesh
		{
			get
			{
				return this.ShadowMode != ShadowCastingMode.ShadowsOnly;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06007616 RID: 30230 RVA: 0x002996A8 File Offset: 0x002978A8
		public bool HasShadow
		{
			get
			{
				return this.ShadowMode > ShadowCastingMode.Off;
			}
		}

		// Token: 0x04006FA5 RID: 28581
		public int Id;

		// Token: 0x04006FA6 RID: 28582
		public int DrawCallCount;

		// Token: 0x04006FA7 RID: 28583
		public float MinDistance;

		// Token: 0x04006FA8 RID: 28584
		public float MaxDistance;

		// Token: 0x04006FA9 RID: 28585
		public ShadowCastingMode ShadowMode;
	}
}
