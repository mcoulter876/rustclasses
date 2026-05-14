using System;
using UnityEngine;

namespace Rust.Rendering.IndirectInstancing
{
	// Token: 0x02001803 RID: 6147
	internal struct Frustum
	{
		// Token: 0x06008EB7 RID: 36535 RVA: 0x0032B210 File Offset: 0x00329410
		public Frustum(Camera camera)
		{
			GeometryUtility.CalculateFrustumPlanes(camera, Frustum.reusable_plane_array);
			this.left = Frustum.reusable_plane_array[0];
			this.right = Frustum.reusable_plane_array[1];
			this.down = Frustum.reusable_plane_array[2];
			this.up = Frustum.reusable_plane_array[3];
			this.near = Frustum.reusable_plane_array[4];
			this.far = Frustum.reusable_plane_array[5];
		}

		// Token: 0x06008EB9 RID: 36537 RVA: 0x0032B2A0 File Offset: 0x003294A0
		public static implicit operator Frustum(Camera camera)
		{
			return new Frustum(camera);
		}

		// Token: 0x04008857 RID: 34903
		public Plane left;

		// Token: 0x04008858 RID: 34904
		public Plane right;

		// Token: 0x04008859 RID: 34905
		public Plane down;

		// Token: 0x0400885A RID: 34906
		public Plane up;

		// Token: 0x0400885B RID: 34907
		public Plane near;

		// Token: 0x0400885C RID: 34908
		public Plane far;

		// Token: 0x0400885D RID: 34909
		[ThreadStatic]
		private static Plane[] reusable_plane_array = new Plane[6];
	}
}
