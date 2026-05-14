using System;
using UnityEngine;

// Token: 0x0200136C RID: 4972
public class ExplosionsShaderQueue : MonoBehaviour
{
	// Token: 0x0600721E RID: 29214 RVA: 0x00284898 File Offset: 0x00282A98
	private void Start()
	{
		this.rend = base.GetComponent<Renderer>();
		if (this.rend != null)
		{
			this.rend.sharedMaterial.renderQueue += this.AddQueue;
			return;
		}
		base.Invoke("SetProjectorQueue", 0.1f);
	}

	// Token: 0x0600721F RID: 29215 RVA: 0x002848F0 File Offset: 0x00282AF0
	private void SetProjectorQueue()
	{
		base.GetComponent<Projector>().material.renderQueue += this.AddQueue;
	}

	// Token: 0x06007220 RID: 29216 RVA: 0x00284910 File Offset: 0x00282B10
	private void OnDisable()
	{
		if (this.rend != null)
		{
			this.rend.sharedMaterial.renderQueue = -1;
		}
	}

	// Token: 0x04006B96 RID: 27542
	public int AddQueue = 1;

	// Token: 0x04006B97 RID: 27543
	private Renderer rend;
}
