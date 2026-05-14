using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001571 RID: 5489
	[Serializable]
	public sealed class Vector4Parameter : ParameterOverride<Vector4>
	{
		// Token: 0x06007AB5 RID: 31413 RVA: 0x002B5940 File Offset: 0x002B3B40
		public override void Interp(Vector4 from, Vector4 to, float t)
		{
			this.value.x = from.x + (to.x - from.x) * t;
			this.value.y = from.y + (to.y - from.y) * t;
			this.value.z = from.z + (to.z - from.z) * t;
			this.value.w = from.w + (to.w - from.w) * t;
		}

		// Token: 0x06007AB6 RID: 31414 RVA: 0x002B59D4 File Offset: 0x002B3BD4
		public static implicit operator Vector2(Vector4Parameter prop)
		{
			return prop.value;
		}

		// Token: 0x06007AB7 RID: 31415 RVA: 0x002B59E4 File Offset: 0x002B3BE4
		public static implicit operator Vector3(Vector4Parameter prop)
		{
			return prop.value;
		}
	}
}
