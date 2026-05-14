using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200156F RID: 5487
	[Serializable]
	public sealed class Vector2Parameter : ParameterOverride<Vector2>
	{
		// Token: 0x06007AAD RID: 31405 RVA: 0x002B5830 File Offset: 0x002B3A30
		public override void Interp(Vector2 from, Vector2 to, float t)
		{
			this.value.x = from.x + (to.x - from.x) * t;
			this.value.y = from.y + (to.y - from.y) * t;
		}

		// Token: 0x06007AAE RID: 31406 RVA: 0x002B5880 File Offset: 0x002B3A80
		public static implicit operator Vector3(Vector2Parameter prop)
		{
			return prop.value;
		}

		// Token: 0x06007AAF RID: 31407 RVA: 0x002B5890 File Offset: 0x002B3A90
		public static implicit operator Vector4(Vector2Parameter prop)
		{
			return prop.value;
		}
	}
}
