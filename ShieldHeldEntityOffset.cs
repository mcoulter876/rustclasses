using System;
using UnityEngine;

// Token: 0x020004A0 RID: 1184
public class ShieldHeldEntityOffset : global::PrefabAttribute, IClientComponent
{
	// Token: 0x060039AF RID: 14767 RVA: 0x00166938 File Offset: 0x00164B38
	protected override Type GetIndexedType()
	{
		return typeof(global::ShieldHeldEntityOffset);
	}

	// Token: 0x040025D4 RID: 9684
	public global::ShieldHeldEntityOffset.BoneType Type;

	// Token: 0x040025D5 RID: 9685
	public Vector3 LocalSpaceHoldOffsetPos;

	// Token: 0x040025D6 RID: 9686
	public Quaternion LocalSpaceHoldOffsetRot;

	// Token: 0x020004A1 RID: 1185
	public enum BoneType
	{
		// Token: 0x040025D8 RID: 9688
		r_prop,
		// Token: 0x040025D9 RID: 9689
		l_prop
	}
}
