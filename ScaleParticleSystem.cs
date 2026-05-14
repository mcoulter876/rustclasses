using System;
using UnityEngine;

// Token: 0x0200071F RID: 1823
public class ScaleParticleSystem : global::ScaleRenderer
{
	// Token: 0x06004382 RID: 17282 RVA: 0x001958BC File Offset: 0x00193ABC
	public override void GatherInitialValues()
	{
		base.GatherInitialValues();
		this.startGravity = this.pSystem.gravityModifier;
		this.startSpeed = this.pSystem.startSpeed;
		this.startSize = this.pSystem.startSize;
		this.startLifeTime = this.pSystem.startLifetime;
	}

	// Token: 0x06004383 RID: 17283 RVA: 0x00195914 File Offset: 0x00193B14
	public override void SetScale_Internal(float scale)
	{
		base.SetScale_Internal(scale);
		this.pSystem.startSize = this.startSize * scale;
		this.pSystem.startLifetime = this.startLifeTime * scale;
		this.pSystem.startSpeed = this.startSpeed * scale;
		this.pSystem.gravityModifier = this.startGravity * scale;
	}

	// Token: 0x040030F2 RID: 12530
	public ParticleSystem pSystem;

	// Token: 0x040030F3 RID: 12531
	public bool scaleGravity;

	// Token: 0x040030F4 RID: 12532
	[NonSerialized]
	private float startSize;

	// Token: 0x040030F5 RID: 12533
	[NonSerialized]
	private float startLifeTime;

	// Token: 0x040030F6 RID: 12534
	[NonSerialized]
	private float startSpeed;

	// Token: 0x040030F7 RID: 12535
	[NonSerialized]
	private float startGravity;
}
