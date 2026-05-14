using System;
using UnityEngine;

namespace VLB
{
	// Token: 0x02001399 RID: 5017
	public static class GlobalMesh
	{
		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06007338 RID: 29496 RVA: 0x0028B64C File Offset: 0x0028984C
		public static Mesh mesh
		{
			get
			{
				if (GlobalMesh.ms_Mesh == null)
				{
					GlobalMesh.ms_Mesh = MeshGenerator.GenerateConeZ_Radius(1f, 1f, 1f, Config.Instance.sharedMeshSides, Config.Instance.sharedMeshSegments, true);
					GlobalMesh.ms_Mesh.hideFlags = Consts.ProceduralObjectsHideFlags;
				}
				return GlobalMesh.ms_Mesh;
			}
		}

		// Token: 0x04006D19 RID: 27929
		private static Mesh ms_Mesh;
	}
}
