using System;
using UnityEngine;

// Token: 0x020005F5 RID: 1525
public class SocketMod_WaterDepth : global::SocketMod
{
	// Token: 0x170004A5 RID: 1189
	// (get) Token: 0x06003FDF RID: 16351 RVA: 0x0018254C File Offset: 0x0018074C
	protected override Translate.Phrase ErrorPhrase
	{
		get
		{
			return this.lastError;
		}
	}

	// Token: 0x06003FE0 RID: 16352 RVA: 0x00182554 File Offset: 0x00180754
	public override string GetDebugErrorMessage()
	{
		return base.GetDebugErrorMessage() + string.Format(" {0}m", this.lastDepth);
	}

	// Token: 0x06003FE1 RID: 16353 RVA: 0x00182578 File Offset: 0x00180778
	public override bool DoCheck(global::Construction.Placement place)
	{
		Vector3 pos = place.position + place.rotation * this.worldPosition;
		pos.y -= 0.2f;
		global::WaterLevel.WaterInfo waterInfo = global::WaterLevel.GetWaterInfo(pos, false, true, null);
		if (this.BlockArtificialWaterVolumes && waterInfo.artificalWater)
		{
			return false;
		}
		if (waterInfo.overallDepth > this.MinimumWaterDepth && waterInfo.overallDepth < this.MaximumWaterDepth)
		{
			return true;
		}
		this.lastError = ((waterInfo.overallDepth <= this.MinimumWaterDepth) ? global::ConstructionErrors.TooShallow : global::ConstructionErrors.TooDeep);
		return false;
	}

	// Token: 0x04002C44 RID: 11332
	public float MinimumWaterDepth = 2f;

	// Token: 0x04002C45 RID: 11333
	public float MaximumWaterDepth = 4f;

	// Token: 0x04002C46 RID: 11334
	public bool BlockArtificialWaterVolumes;

	// Token: 0x04002C47 RID: 11335
	private Translate.Phrase lastError = new Translate.Phrase("", "");

	// Token: 0x04002C48 RID: 11336
	private float lastDepth;
}
