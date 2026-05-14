using System;
using UnityEngine;

// Token: 0x02000999 RID: 2457
[DefaultExecutionOrder(-1300)]
public class RidableHorseSiegeHarness : global::EntityComponent<global::RidableHorse>, IClientComponent
{
	// Token: 0x06004FE0 RID: 20448 RVA: 0x001CEB1C File Offset: 0x001CCD1C
	private void LookAtBone(int index)
	{
		if (this.targetBone == null || this.constrainedBone == null)
		{
			return;
		}
		Vector3 vector = this.targetBone[index].position - this.constrainedBone[index].position;
		if (vector == Vector3.zero)
		{
			return;
		}
		Quaternion lhs = Quaternion.LookRotation(vector);
		Quaternion rhs = Quaternion.Euler(this.rotationOffset);
		Quaternion rotation = lhs * rhs;
		this.constrainedBone[index].rotation = rotation;
	}

	// Token: 0x06004FE1 RID: 20449 RVA: 0x001CEB90 File Offset: 0x001CCD90
	private void LateUpdate()
	{
		this.LookAtBone(0);
		this.LookAtBone(1);
	}

	// Token: 0x04003DD7 RID: 15831
	[SerializeField]
	private Transform[] targetBone;

	// Token: 0x04003DD8 RID: 15832
	[SerializeField]
	private Transform[] constrainedBone;

	// Token: 0x04003DD9 RID: 15833
	[SerializeField]
	private Vector3 rotationOffset;
}
