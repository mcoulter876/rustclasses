using System;
using UnityEngine;

// Token: 0x02000520 RID: 1312
[Serializable]
public struct VitalLevel
{
	// Token: 0x06003D23 RID: 15651 RVA: 0x001756C4 File Offset: 0x001738C4
	internal void Add(float f)
	{
		this.Level += f;
		if (this.Level > 1f)
		{
			this.Level = 1f;
		}
		if (this.Level < 0f)
		{
			this.Level = 0f;
		}
	}

	// Token: 0x17000466 RID: 1126
	// (get) Token: 0x06003D24 RID: 15652 RVA: 0x00175704 File Offset: 0x00173904
	public float TimeSinceUsed
	{
		get
		{
			return Time.time - this.lastUsedTime;
		}
	}

	// Token: 0x06003D25 RID: 15653 RVA: 0x00175714 File Offset: 0x00173914
	internal void Use(float f)
	{
		if (Mathf.Approximately(f, 0f))
		{
			return;
		}
		this.Level -= Mathf.Abs(f);
		if (this.Level < 0f)
		{
			this.Level = 0f;
		}
		this.lastUsedTime = Time.time;
	}

	// Token: 0x0400280E RID: 10254
	public float Level;

	// Token: 0x0400280F RID: 10255
	private float lastUsedTime;
}
