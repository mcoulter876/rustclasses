using System;
using UnityEngine;

// Token: 0x020008B9 RID: 2233
public class TorpedoServerProjectile : global::ServerProjectile
{
	// Token: 0x1700059F RID: 1439
	// (get) Token: 0x06004B89 RID: 19337 RVA: 0x001B8D34 File Offset: 0x001B6F34
	public override bool HasRangeLimit
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170005A0 RID: 1440
	// (get) Token: 0x06004B8A RID: 19338 RVA: 0x001B8D38 File Offset: 0x001B6F38
	protected override int mask
	{
		get
		{
			return 1237003009;
		}
	}

	// Token: 0x06004B8B RID: 19339 RVA: 0x001B8D40 File Offset: 0x001B6F40
	public override bool DoMovement()
	{
		if (!base.DoMovement())
		{
			return false;
		}
		float num = global::WaterLevel.GetWaterInfo(base.transform.position, true, false, null).surfaceLevel - base.transform.position.y;
		if (num < -1f)
		{
			this.gravityModifier = 1f;
		}
		else if (num <= this.minWaterDepth)
		{
			Vector3 currentVelocity = base.CurrentVelocity;
			currentVelocity.y = 0f;
			base.CurrentVelocity = currentVelocity;
			this.gravityModifier = 0.1f;
		}
		else if (num > this.minWaterDepth + 0.3f && num <= this.minWaterDepth + 0.7f)
		{
			this.gravityModifier = -0.1f;
		}
		else
		{
			this.gravityModifier = Mathf.Clamp(base.CurrentVelocity.y, -0.1f, 0.1f);
		}
		return true;
	}

	// Token: 0x06004B8C RID: 19340 RVA: 0x001B8E14 File Offset: 0x001B7014
	public override void InitializeVelocity(Vector3 overrideVel)
	{
		base.InitializeVelocity(overrideVel);
		float value = global::WaterLevel.GetWaterInfo(base.transform.position, true, false, null).surfaceLevel - base.transform.position.y;
		float t = Mathf.InverseLerp(this.shallowWaterCutoff, this.shallowWaterCutoff + 2f, value);
		float maxAngle = Mathf.Lerp(this.shallowWaterInaccuracy, this.deepWaterInaccuracy, t);
		this.initialVelocity = this.initialVelocity.GetWithInaccuracy(maxAngle);
		base.CurrentVelocity = this.initialVelocity;
	}

	// Token: 0x04003813 RID: 14355
	[SerializeField]
	[Tooltip("Make sure to leave some allowance for waves, which affect the true depth.")]
	private float minWaterDepth = 0.5f;

	// Token: 0x04003814 RID: 14356
	[SerializeField]
	private float shallowWaterInaccuracy;

	// Token: 0x04003815 RID: 14357
	[SerializeField]
	private float deepWaterInaccuracy;

	// Token: 0x04003816 RID: 14358
	[SerializeField]
	private float shallowWaterCutoff = 2f;
}
