using System;
using UnityEngine;

// Token: 0x02001363 RID: 4963
public class ExplosionPlatformActivator : MonoBehaviour
{
	// Token: 0x060071FA RID: 29178 RVA: 0x00283FDC File Offset: 0x002821DC
	private void Start()
	{
		this.currentRepeatTime = this.DefaultRepeatTime;
		base.Invoke("Init", this.TimeDelay);
	}

	// Token: 0x060071FB RID: 29179 RVA: 0x00283FFC File Offset: 0x002821FC
	private void Init()
	{
		this.canUpdate = true;
		this.Effect.SetActive(true);
	}

	// Token: 0x060071FC RID: 29180 RVA: 0x00284014 File Offset: 0x00282214
	private void Update()
	{
		if (!this.canUpdate || this.Effect == null)
		{
			return;
		}
		this.currentTime += Time.deltaTime;
		if (this.currentTime > this.currentRepeatTime)
		{
			this.currentTime = 0f;
			this.Effect.SetActive(false);
			this.Effect.SetActive(true);
		}
	}

	// Token: 0x060071FD RID: 29181 RVA: 0x0028407C File Offset: 0x0028227C
	private void OnTriggerEnter(Collider coll)
	{
		this.currentRepeatTime = this.NearRepeatTime;
	}

	// Token: 0x060071FE RID: 29182 RVA: 0x0028408C File Offset: 0x0028228C
	private void OnTriggerExit(Collider other)
	{
		this.currentRepeatTime = this.DefaultRepeatTime;
	}

	// Token: 0x04006B5F RID: 27487
	public GameObject Effect;

	// Token: 0x04006B60 RID: 27488
	public float TimeDelay;

	// Token: 0x04006B61 RID: 27489
	public float DefaultRepeatTime = 5f;

	// Token: 0x04006B62 RID: 27490
	public float NearRepeatTime = 3f;

	// Token: 0x04006B63 RID: 27491
	private float currentTime;

	// Token: 0x04006B64 RID: 27492
	private float currentRepeatTime;

	// Token: 0x04006B65 RID: 27493
	private bool canUpdate;
}
