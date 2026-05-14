using System;

namespace Instancing
{
	// Token: 0x02001443 RID: 5187
	public struct PrefabRenderKey : IEquatable<PrefabRenderKey>
	{
		// Token: 0x06007609 RID: 30217 RVA: 0x00299530 File Offset: 0x00297730
		public PrefabRenderKey(uint prefabId, int grade, ulong skin)
		{
			this.PrefabId = prefabId;
			this.Grade = grade;
			this.Skin = skin;
		}

		// Token: 0x0600760A RID: 30218 RVA: 0x00299548 File Offset: 0x00297748
		public bool Equals(PrefabRenderKey other)
		{
			return this.PrefabId == other.PrefabId && this.Grade == other.Grade && this.Skin == other.Skin;
		}

		// Token: 0x0600760B RID: 30219 RVA: 0x00299578 File Offset: 0x00297778
		public override bool Equals(object obj)
		{
			if (obj is PrefabRenderKey)
			{
				PrefabRenderKey other = (PrefabRenderKey)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x0600760C RID: 30220 RVA: 0x002995A0 File Offset: 0x002977A0
		public override int GetHashCode()
		{
			return (int)((this.PrefabId * 397U ^ (uint)this.Grade) * 397U ^ (uint)this.Skin.GetHashCode());
		}

		// Token: 0x04006F8A RID: 28554
		public uint PrefabId;

		// Token: 0x04006F8B RID: 28555
		public int Grade;

		// Token: 0x04006F8C RID: 28556
		public ulong Skin;
	}
}
