using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x0200097F RID: 2431
public class CH47Helicopter : global::BaseHelicopter
{
	// Token: 0x06004F5C RID: 20316 RVA: 0x001CC5C8 File Offset: 0x001CA7C8
	public override void ServerInit()
	{
		this.rigidBody.isKinematic = false;
		base.ServerInit();
		this.CreateMapMarker();
	}

	// Token: 0x06004F5D RID: 20317 RVA: 0x001CC5E4 File Offset: 0x001CA7E4
	public void CreateMapMarker()
	{
		if (this.mapMarkerInstance)
		{
			this.mapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.mapMarkerEntityPrefab.resourcePath, Vector3.zero, Quaternion.identity, true);
		baseEntity.Spawn();
		baseEntity.SetParent(this, false, false);
		this.mapMarkerInstance = baseEntity;
	}

	// Token: 0x06004F5E RID: 20318 RVA: 0x001CC644 File Offset: 0x001CA844
	public override bool IsValidHomingTarget()
	{
		object obj = Interface.CallHook("CanBeHomingTargeted", this);
		return obj is bool && (bool)obj;
	}

	// Token: 0x06004F5F RID: 20319 RVA: 0x001CC670 File Offset: 0x001CA870
	protected override void ApplyHandbrake()
	{
	}

	// Token: 0x06004F60 RID: 20320 RVA: 0x001CC674 File Offset: 0x001CA874
	protected override bool CanPushNow(global::BasePlayer pusher)
	{
		return false;
	}

	// Token: 0x04003D18 RID: 15640
	public global::GameObjectRef mapMarkerEntityPrefab;

	// Token: 0x04003D19 RID: 15641
	[Header("Sounds")]
	public global::SoundDefinition flightEngineSoundDef;

	// Token: 0x04003D1A RID: 15642
	public global::SoundDefinition flightThwopsSoundDef;

	// Token: 0x04003D1B RID: 15643
	public float rotorGainModSmoothing = 0.25f;

	// Token: 0x04003D1C RID: 15644
	public float engineGainMin = 0.5f;

	// Token: 0x04003D1D RID: 15645
	public float engineGainMax = 1f;

	// Token: 0x04003D1E RID: 15646
	public float thwopGainMin = 0.5f;

	// Token: 0x04003D1F RID: 15647
	public float thwopGainMax = 1f;

	// Token: 0x04003D20 RID: 15648
	public global::BaseEntity mapMarkerInstance;
}
