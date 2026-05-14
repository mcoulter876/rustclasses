using System;
using UnityEngine;

// Token: 0x02001243 RID: 4675
[Serializable]
public class MinMax
{
	// Token: 0x06006E30 RID: 28208 RVA: 0x00273B1C File Offset: 0x00271D1C
	public MinMax(float x, float y)
	{
		this.x = x;
		this.y = y;
	}

	// Token: 0x06006E31 RID: 28209 RVA: 0x00273B40 File Offset: 0x00271D40
	public float Random()
	{
		return UnityEngine.Random.Range(this.x, this.y);
	}

	// Token: 0x06006E32 RID: 28210 RVA: 0x00273B54 File Offset: 0x00271D54
	public float Lerp(float t)
	{
		return Mathf.Lerp(this.x, this.y, t);
	}

	// Token: 0x06006E33 RID: 28211 RVA: 0x00273B68 File Offset: 0x00271D68
	public float Lerp(float a, float b, float t)
	{
		return Mathf.Lerp(this.x, this.y, Mathf.InverseLerp(a, b, t));
	}

	// Token: 0x04006797 RID: 26519
	public float x;

	// Token: 0x04006798 RID: 26520
	public float y = 1f;
}
