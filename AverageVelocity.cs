using System;
using UnityEngine;

// Token: 0x02000611 RID: 1553
public class AverageVelocity
{
	// Token: 0x06004036 RID: 16438 RVA: 0x0018505C File Offset: 0x0018325C
	public void Record(Vector3 newPos)
	{
		float num = Time.time - this.time;
		if (num < 0.1f)
		{
			return;
		}
		if (this.pos.sqrMagnitude > 0f)
		{
			Vector3 a = newPos - this.pos;
			this.averageVelocity = a * (1f / num);
			this.averageSpeed = this.averageVelocity.magnitude;
		}
		this.time = Time.time;
		this.pos = newPos;
	}

	// Token: 0x170004A7 RID: 1191
	// (get) Token: 0x06004037 RID: 16439 RVA: 0x001850D4 File Offset: 0x001832D4
	public float Speed
	{
		get
		{
			return this.averageSpeed;
		}
	}

	// Token: 0x170004A8 RID: 1192
	// (get) Token: 0x06004038 RID: 16440 RVA: 0x001850DC File Offset: 0x001832DC
	public Vector3 Average
	{
		get
		{
			return this.averageVelocity;
		}
	}

	// Token: 0x04002CB2 RID: 11442
	private Vector3 pos;

	// Token: 0x04002CB3 RID: 11443
	private float time;

	// Token: 0x04002CB4 RID: 11444
	private float lastEntry;

	// Token: 0x04002CB5 RID: 11445
	private float averageSpeed;

	// Token: 0x04002CB6 RID: 11446
	private Vector3 averageVelocity;
}
