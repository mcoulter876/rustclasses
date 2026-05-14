using System;
using UnityEngine;

// Token: 0x02000470 RID: 1136
public class MetalDetectorFlag : global::BaseDiggableEntity
{
	// Token: 0x06003911 RID: 14609 RVA: 0x00164278 File Offset: 0x00162478
	public override void ServerInit()
	{
		base.ServerInit();
		this.ResetTimeout();
	}

	// Token: 0x06003912 RID: 14610 RVA: 0x00164288 File Offset: 0x00162488
	private void ResetTimeout()
	{
		base.CancelInvoke(new Action(this.Timeout));
		base.Invoke(new Action(this.Timeout), global::MetalDetectorFlag.TimeoutDuration * UnityEngine.Random.Range(0.8f, 1.2f));
	}

	// Token: 0x06003913 RID: 14611 RVA: 0x001642C4 File Offset: 0x001624C4
	private void Timeout()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06003914 RID: 14612 RVA: 0x001642D0 File Offset: 0x001624D0
	public override void OnFullyDug(global::BasePlayer player)
	{
		if (this.Collision != null)
		{
			this.Collision.enabled = false;
		}
		global::BaseEntity baseEntity = base.SpawnLootListItem(player);
		global::BaseMission.MissionEventPayload payload = new global::BaseMission.MissionEventPayload
		{
			NetworkIdentifier = ((baseEntity == null) ? baseEntity.net.ID : default(NetworkableId)),
			UintIdentifier = ((baseEntity == null) ? baseEntity.prefabID : 0U),
			WorldPosition = base.transform.position
		};
		player.ProcessMissionEvent(global::BaseMission.MissionEventType.METAL_DETECTOR_FIND, payload, 1f);
	}

	// Token: 0x06003915 RID: 14613 RVA: 0x00164368 File Offset: 0x00162568
	public override void OnSingleDig(global::BasePlayer player)
	{
		base.OnSingleDig(player);
	}

	// Token: 0x06003916 RID: 14614 RVA: 0x00164374 File Offset: 0x00162574
	public override void OnFirstDig(global::BasePlayer player)
	{
		base.OnFirstDig(player);
	}

	// Token: 0x040024E5 RID: 9445
	public Collider Collision;

	// Token: 0x040024E6 RID: 9446
	public GameObject FlagModel;

	// Token: 0x040024E7 RID: 9447
	public float MoveUpBy = 0.2f;

	// Token: 0x040024E8 RID: 9448
	[ServerVar]
	public static float TimeoutDuration = 10800f;
}
