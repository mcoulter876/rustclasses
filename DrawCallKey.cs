using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Instancing
{
	// Token: 0x02001462 RID: 5218
	public struct DrawCallKey : IEquatable<DrawCallKey>, IComparable<DrawCallKey>, IComparable
	{
		// Token: 0x060076A5 RID: 30373 RVA: 0x0029BB68 File Offset: 0x00299D68
		public DrawCallKey(Material material, ShadowCastingMode shadowMode, bool receiveShadows, LightProbeUsage lightProbes)
		{
			this.Material = material;
			this.ShadowMode = shadowMode;
			this.ReceiveShadows = receiveShadows;
			this.LightProbes = lightProbes;
		}

		// Token: 0x060076A6 RID: 30374 RVA: 0x0029BB88 File Offset: 0x00299D88
		public int CompareTo(DrawCallKey other)
		{
			return this.GetHashCode().CompareTo(other.GetHashCode());
		}

		// Token: 0x060076A7 RID: 30375 RVA: 0x0029BBB8 File Offset: 0x00299DB8
		public int CompareTo(object obj)
		{
			if (obj == null)
			{
				return 1;
			}
			if (obj is DrawCallKey)
			{
				DrawCallKey other = (DrawCallKey)obj;
				return this.CompareTo(other);
			}
			throw new ArgumentException("Object must be 'DrawCallKey'");
		}

		// Token: 0x060076A8 RID: 30376 RVA: 0x0029BBEC File Offset: 0x00299DEC
		public bool Equals(DrawCallKey other)
		{
			return this.Material == other.Material && this.ShadowMode == other.ShadowMode && this.ReceiveShadows == other.ReceiveShadows && this.LightProbes == other.LightProbes;
		}

		// Token: 0x060076A9 RID: 30377 RVA: 0x0029BC38 File Offset: 0x00299E38
		public override bool Equals(object obj)
		{
			if (obj is DrawCallKey)
			{
				DrawCallKey other = (DrawCallKey)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x060076AA RID: 30378 RVA: 0x0029BC60 File Offset: 0x00299E60
		public override int GetHashCode()
		{
			Material material = this.Material;
			return HashCode.Combine<int, ShadowCastingMode, bool, LightProbeUsage>((material != null) ? material.GetHashCode() : 0, this.ShadowMode, this.ReceiveShadows, this.LightProbes);
		}

		// Token: 0x060076AB RID: 30379 RVA: 0x0029BC8C File Offset: 0x00299E8C
		public static bool operator ==(DrawCallKey a, DrawCallKey b)
		{
			return a.Equals(b);
		}

		// Token: 0x060076AC RID: 30380 RVA: 0x0029BC98 File Offset: 0x00299E98
		public static bool operator !=(DrawCallKey a, DrawCallKey b)
		{
			return !(a == b);
		}

		// Token: 0x0400702A RID: 28714
		public Material Material;

		// Token: 0x0400702B RID: 28715
		public ShadowCastingMode ShadowMode;

		// Token: 0x0400702C RID: 28716
		public bool ReceiveShadows;

		// Token: 0x0400702D RID: 28717
		public LightProbeUsage LightProbes;
	}
}
