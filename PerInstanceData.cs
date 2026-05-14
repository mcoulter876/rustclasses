using System;
using UnityEngine;

namespace Rust.Rendering.IndirectInstancing
{
	// Token: 0x02001801 RID: 6145
	public struct PerInstanceData
	{
		// Token: 0x04008847 RID: 34887
		public Matrix4x4 _ObjectToWorld;

		// Token: 0x04008848 RID: 34888
		public int _TextureIndex;

		// Token: 0x04008849 RID: 34889
		public Color _Color;

		// Token: 0x0400884A RID: 34890
		public Color _DetailColor;

		// Token: 0x0400884B RID: 34891
		public Vector4 _DetailAlbedoMap_ST;

		// Token: 0x0400884C RID: 34892
		public Color _EmissionColor;

		// Token: 0x0400884D RID: 34893
		public Vector4 _MainTex_ST;

		// Token: 0x0400884E RID: 34894
		public float MinDistance;

		// Token: 0x0400884F RID: 34895
		public float MaxDistance;

		// Token: 0x02001802 RID: 6146
		public struct Property
		{
			// Token: 0x04008850 RID: 34896
			public static readonly int _ObjectToWorld = Shader.PropertyToID("_ObjectToWorld");

			// Token: 0x04008851 RID: 34897
			public static readonly int _TextureIndex = Shader.PropertyToID("_TextureIndex");

			// Token: 0x04008852 RID: 34898
			public static readonly int _Color = Shader.PropertyToID("_Color");

			// Token: 0x04008853 RID: 34899
			public static readonly int _DetailColor = Shader.PropertyToID("_DetailColor");

			// Token: 0x04008854 RID: 34900
			public static readonly int _DetailAlbedoMap_ST = Shader.PropertyToID("_DetailAlbedoMap_ST");

			// Token: 0x04008855 RID: 34901
			public static readonly int _EmissionColor = Shader.PropertyToID("_EmissionColor");

			// Token: 0x04008856 RID: 34902
			public static readonly int _MainTex_ST = Shader.PropertyToID("_MainTex_ST");
		}
	}
}
