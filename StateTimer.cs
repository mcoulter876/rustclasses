using System;
using UnityEngine;

// Token: 0x0200051F RID: 1311
[Serializable]
public struct StateTimer
{
	// Token: 0x06003D21 RID: 15649 RVA: 0x00175680 File Offset: 0x00173880
	public void Activate(float seconds, Action onFinished = null)
	{
		this.ReleaseTime = Time.time + seconds;
		this.OnFinished = onFinished;
	}

	// Token: 0x17000465 RID: 1125
	// (get) Token: 0x06003D22 RID: 15650 RVA: 0x00175698 File Offset: 0x00173898
	public bool IsActive
	{
		get
		{
			bool flag = this.ReleaseTime > Time.time;
			if (!flag && this.OnFinished != null)
			{
				this.OnFinished();
				this.OnFinished = null;
			}
			return flag;
		}
	}

	// Token: 0x0400280C RID: 10252
	public float ReleaseTime;

	// Token: 0x0400280D RID: 10253
	public Action OnFinished;
}
