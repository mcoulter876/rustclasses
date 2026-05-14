using System;

namespace UnityEngine
{
	// Token: 0x020014E3 RID: 5347
	public static class CollisionEx
	{
		// Token: 0x060077FF RID: 30719 RVA: 0x002A3DF8 File Offset: 0x002A1FF8
		public static global::BaseEntity GetEntity(this Collision col)
		{
			return col.collider.ToBaseEntity(false);
		}
	}
}
