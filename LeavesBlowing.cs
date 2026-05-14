using System;
using UnityEngine;

// Token: 0x02000C77 RID: 3191
public class LeavesBlowing : MonoBehaviour
{
	// Token: 0x06005C6F RID: 23663 RVA: 0x0020B20C File Offset: 0x0020940C
	private void Start()
	{
	}

	// Token: 0x06005C70 RID: 23664 RVA: 0x0020B210 File Offset: 0x00209410
	private void Update()
	{
		base.transform.RotateAround(base.transform.position, Vector3.up, Time.deltaTime * this.m_flSwirl);
		if (this.m_psLeaves != null)
		{
			this.m_psLeaves.startSpeed = this.m_flSpeed;
			this.m_psLeaves.startSpeed += Mathf.Sin(Time.time * 0.4f) * (this.m_flSpeed * 0.75f);
			this.m_psLeaves.emissionRate = this.m_flEmissionRate + Mathf.Sin(Time.time * 1f) * (this.m_flEmissionRate * 0.3f);
		}
	}

	// Token: 0x04004AC1 RID: 19137
	public ParticleSystem m_psLeaves;

	// Token: 0x04004AC2 RID: 19138
	public float m_flSwirl;

	// Token: 0x04004AC3 RID: 19139
	public float m_flSpeed;

	// Token: 0x04004AC4 RID: 19140
	public float m_flEmissionRate;
}
