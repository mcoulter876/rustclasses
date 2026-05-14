using System;
using UnityEngine;

// Token: 0x020008DC RID: 2268
public class LightListener : global::BaseEntity
{
	// Token: 0x06004C51 RID: 19537 RVA: 0x001BC8AC File Offset: 0x001BAAAC
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		base.OnEntityMessage(from, msg);
		if (msg == this.onMessage)
		{
			base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
			return;
		}
		if (msg == this.offMessage)
		{
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		}
	}

	// Token: 0x04003905 RID: 14597
	public string onMessage = "";

	// Token: 0x04003906 RID: 14598
	public string offMessage = "";

	// Token: 0x04003907 RID: 14599
	[Tooltip("Must be part of this prefab")]
	public global::LightGroupAtTime onLights;

	// Token: 0x04003908 RID: 14600
	[Tooltip("Must be part of this prefab")]
	public global::LightGroupAtTime offLights;
}
