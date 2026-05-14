using System;
using UnityEngine;

// Token: 0x0200071E RID: 1822
public class Sandstorm : MonoBehaviour
{
	// Token: 0x0600437F RID: 17279 RVA: 0x001957C4 File Offset: 0x001939C4
	private void Start()
	{
	}

	// Token: 0x06004380 RID: 17280 RVA: 0x001957C8 File Offset: 0x001939C8
	private void Update()
	{
		base.transform.RotateAround(base.transform.position, Vector3.up, Time.deltaTime * this.m_flSwirl);
		Vector3 eulerAngles = base.transform.eulerAngles;
		eulerAngles.x = -7f + Mathf.Sin(Time.time * 2.5f) * 7f;
		base.transform.eulerAngles = eulerAngles;
		if (this.m_psSandStorm != null)
		{
			this.m_psSandStorm.startSpeed = this.m_flSpeed;
			this.m_psSandStorm.startSpeed += Mathf.Sin(Time.time * 0.4f) * (this.m_flSpeed * 0.75f);
			this.m_psSandStorm.emissionRate = this.m_flEmissionRate + Mathf.Sin(Time.time * 1f) * (this.m_flEmissionRate * 0.3f);
		}
	}

	// Token: 0x040030EE RID: 12526
	public ParticleSystem m_psSandStorm;

	// Token: 0x040030EF RID: 12527
	public float m_flSpeed;

	// Token: 0x040030F0 RID: 12528
	public float m_flSwirl;

	// Token: 0x040030F1 RID: 12529
	public float m_flEmissionRate;
}
