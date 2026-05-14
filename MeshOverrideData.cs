using System;
using Unity.Mathematics;

namespace Instancing
{
	// Token: 0x02001449 RID: 5193
	public struct MeshOverrideData : IEquatable<MeshOverrideData>
	{
		// Token: 0x06007617 RID: 30231 RVA: 0x002996B4 File Offset: 0x002978B4
		public bool Equals(MeshOverrideData other)
		{
			return this.Color.x == other.Color.x && this.Color.y == other.Color.y && this.Color.z == other.Color.z && this.Color.w == other.Color.w;
		}

		// Token: 0x06007618 RID: 30232 RVA: 0x00299724 File Offset: 0x00297924
		public override bool Equals(object obj)
		{
			if (obj is MeshOverrideData)
			{
				MeshOverrideData other = (MeshOverrideData)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x06007619 RID: 30233 RVA: 0x0029974C File Offset: 0x0029794C
		public override int GetHashCode()
		{
			return this.Color.GetHashCode();
		}

		// Token: 0x0600761A RID: 30234 RVA: 0x00299760 File Offset: 0x00297960
		public static bool operator ==(MeshOverrideData left, MeshOverrideData right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600761B RID: 30235 RVA: 0x0029976C File Offset: 0x0029796C
		public static bool operator !=(MeshOverrideData left, MeshOverrideData right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04006FAA RID: 28586
		public float4 Color;
	}
}
