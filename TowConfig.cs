using System;
using UnityEngine;

// Token: 0x020009D3 RID: 2515
public class TowConfig : global::PrefabAttribute
{
	// Token: 0x060050FF RID: 20735 RVA: 0x001D1CF8 File Offset: 0x001CFEF8
	protected override Type GetIndexedType()
	{
		return typeof(global::TowConfig);
	}

	// Token: 0x06005100 RID: 20736 RVA: 0x001D1D04 File Offset: 0x001CFF04
	public global::TowConfig.Configuration Combine(global::TowConfig other)
	{
		global::TowConfig.Configuration result = default(global::TowConfig.Configuration);
		global::TowConfig.Configuration config = other.Config;
		result.AngularLimitsX = new Vector2(Mathf.Max(this.Config.AngularLimitsX.x, config.AngularLimitsX.x), Mathf.Min(this.Config.AngularLimitsX.y, config.AngularLimitsX.y));
		result.AngularLimitY = Mathf.Min(this.Config.AngularLimitY, config.AngularLimitY);
		result.AngularLimitZ = Mathf.Min(this.Config.AngularLimitZ, config.AngularLimitZ);
		return result;
	}

	// Token: 0x04003F1B RID: 16155
	private static readonly global::TowConfig.Configuration DefaultConfig = new global::TowConfig.Configuration
	{
		AngularLimitsX = new Vector2(-80f, 80f),
		AngularLimitY = 60f,
		AngularLimitZ = 55f
	};

	// Token: 0x04003F1C RID: 16156
	public global::TowConfig.Configuration Config = global::TowConfig.DefaultConfig;

	// Token: 0x020009D4 RID: 2516
	[Serializable]
	public struct Configuration
	{
		// Token: 0x04003F1D RID: 16157
		public Vector2 AngularLimitsX;

		// Token: 0x04003F1E RID: 16158
		public float AngularLimitY;

		// Token: 0x04003F1F RID: 16159
		public float AngularLimitZ;
	}
}
