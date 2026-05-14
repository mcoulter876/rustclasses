using System;
using UnityEngine;

// Token: 0x020004FB RID: 1275
public class AITraversalWaitPoint : MonoBehaviour
{
	// Token: 0x06003C1B RID: 15387 RVA: 0x00170434 File Offset: 0x0016E634
	public bool Occupied()
	{
		return Time.time > this.nextFreeTime;
	}

	// Token: 0x06003C1C RID: 15388 RVA: 0x00170444 File Offset: 0x0016E644
	public void Occupy(float dur = 1f)
	{
		this.nextFreeTime = Time.time + dur;
	}

	// Token: 0x040026FC RID: 9980
	public float nextFreeTime;
}
