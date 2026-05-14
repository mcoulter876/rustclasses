using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001570 RID: 5488
	[Serializable]
	public sealed class Vector3Parameter : ParameterOverride<Vector3>
	{
		// Token: 0x06007AB1 RID: 31409 RVA: 0x002B58A8 File Offset: 0x002B3AA8
		public override void Interp(Vector3 from, Vector3 to, float t)
		{
			this.value.x = from.x + (to.x - from.x) * t;
			this.value.y = from.y + (to.y - from.y) * t;
			this.value.z = from.z + (to.z - from.z) * t;
		}

		// Token: 0x06007AB2 RID: 31410 RVA: 0x002B5918 File Offset: 0x002B3B18
		public static implicit operator Vector2(Vector3Parameter prop)
		{
			return prop.value;
		}

		// Token: 0x06007AB3 RID: 31411 RVA: 0x002B5928 File Offset: 0x002B3B28
		public static implicit operator Vector4(Vector3Parameter prop)
		{
			return prop.value;
		}
	}
}
