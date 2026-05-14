using System;
using UnityEngine;

// Token: 0x02000960 RID: 2400
public class BuoyancyPoint : MonoBehaviour
{
	// Token: 0x06004E9C RID: 20124 RVA: 0x001C85C0 File Offset: 0x001C67C0
	public void Start()
	{
		this.randomOffset = UnityEngine.Random.Range(0f, 20f);
	}

	// Token: 0x06004E9D RID: 20125 RVA: 0x001C85D8 File Offset: 0x001C67D8
	public void OnDrawGizmos()
	{
		Gizmos.color = global::BuoyancyPoint.gizmoColour;
		Gizmos.DrawSphere(base.transform.position, this.size * 0.5f);
	}

	// Token: 0x04003C04 RID: 15364
	public float buoyancyForce = 10f;

	// Token: 0x04003C05 RID: 15365
	public float size = 0.1f;

	// Token: 0x04003C06 RID: 15366
	public float waveScale = 0.2f;

	// Token: 0x04003C07 RID: 15367
	public float waveFrequency = 1f;

	// Token: 0x04003C08 RID: 15368
	public bool doSplashEffects = true;

	// Token: 0x04003C09 RID: 15369
	[NonSerialized]
	public float randomOffset;

	// Token: 0x04003C0A RID: 15370
	[NonSerialized]
	public bool wasSubmergedLastFrame;

	// Token: 0x04003C0B RID: 15371
	[NonSerialized]
	public float nexSplashTime;

	// Token: 0x04003C0C RID: 15372
	private static readonly Color gizmoColour = new Color(1f, 0f, 0f, 0.25f);
}
