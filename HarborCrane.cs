using System;
using UnityEngine;

// Token: 0x02000CD5 RID: 3285
public class HarborCrane : global::HarborProximityEntity
{
	// Token: 0x06005DE4 RID: 24036 RVA: 0x002131F8 File Offset: 0x002113F8
	protected void UpdateArmSupports(Vector3 fwd)
	{
		if (this.ArmSupportUpper == null || this.ArmSupportLower == null)
		{
			return;
		}
		Vector3 normalized = (this.ArmSupportUpper.position - this.ArmSupportLower.position).normalized;
		this.ArmSupportLower.rotation = Quaternion.LookRotation(fwd, normalized);
		this.ArmSupportUpper.rotation = Quaternion.LookRotation(fwd, normalized);
	}

	// Token: 0x04004C8D RID: 19597
	public Transform CraneGrab;

	// Token: 0x04004C8E RID: 19598
	public Transform ArmRoot;

	// Token: 0x04004C8F RID: 19599
	public Transform ArmSupportLower;

	// Token: 0x04004C90 RID: 19600
	public Transform ArmSupportUpper;

	// Token: 0x04004C91 RID: 19601
	public global::TransformLineRenderer[] LineRenderers;
}
