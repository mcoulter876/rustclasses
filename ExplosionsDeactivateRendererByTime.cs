using System;
using UnityEngine;

// Token: 0x02001366 RID: 4966
public class ExplosionsDeactivateRendererByTime : MonoBehaviour
{
	// Token: 0x06007207 RID: 29191 RVA: 0x00284324 File Offset: 0x00282524
	private void Awake()
	{
		this.rend = base.GetComponent<Renderer>();
	}

	// Token: 0x06007208 RID: 29192 RVA: 0x00284334 File Offset: 0x00282534
	private void DeactivateRenderer()
	{
		this.rend.enabled = false;
	}

	// Token: 0x06007209 RID: 29193 RVA: 0x00284344 File Offset: 0x00282544
	private void OnEnable()
	{
		this.rend.enabled = true;
		base.Invoke("DeactivateRenderer", this.TimeDelay);
	}

	// Token: 0x04006B71 RID: 27505
	public float TimeDelay = 1f;

	// Token: 0x04006B72 RID: 27506
	private Renderer rend;
}
