using System;

// Token: 0x02000459 RID: 1113
public class RuntimeSpeedZone : global::IAIPathSpeedZone
{
	// Token: 0x060038AB RID: 14507 RVA: 0x001626E0 File Offset: 0x001608E0
	public float GetMaxSpeed()
	{
		return this.maxVelocityPerSec;
	}

	// Token: 0x060038AC RID: 14508 RVA: 0x001626E8 File Offset: 0x001608E8
	public OBB WorldSpaceBounds()
	{
		return this.worldOBBBounds;
	}

	// Token: 0x04002464 RID: 9316
	public OBB worldOBBBounds;

	// Token: 0x04002465 RID: 9317
	public float maxVelocityPerSec = 5f;
}
