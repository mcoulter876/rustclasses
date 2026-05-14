using System;
using UnityEngine;

// Token: 0x020012A0 RID: 4768
public class FixedRateStepped
{
	// Token: 0x06006F61 RID: 28513 RVA: 0x00278654 File Offset: 0x00276854
	public bool ShouldStep()
	{
		if (this.nextCall > Time.time)
		{
			return false;
		}
		if (this.nextCall == 0f)
		{
			this.nextCall = Time.time;
		}
		if (this.nextCall + this.rate * (float)this.maxSteps < Time.time)
		{
			this.nextCall = Time.time - this.rate * (float)this.maxSteps;
		}
		this.nextCall += this.rate;
		return true;
	}

	// Token: 0x04006866 RID: 26726
	public float rate = 0.1f;

	// Token: 0x04006867 RID: 26727
	public int maxSteps = 3;

	// Token: 0x04006868 RID: 26728
	internal float nextCall;
}
