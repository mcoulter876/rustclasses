using System;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000509 RID: 1289
public class FishNavigator : global::BaseNavigator
{
	// Token: 0x17000457 RID: 1111
	// (get) Token: 0x06003C7E RID: 15486 RVA: 0x00172750 File Offset: 0x00170950
	// (set) Token: 0x06003C7F RID: 15487 RVA: 0x00172758 File Offset: 0x00170958
	public global::BaseNpc NPC { get; private set; }

	// Token: 0x06003C80 RID: 15488 RVA: 0x00172764 File Offset: 0x00170964
	public override void Init(global::BaseCombatEntity entity, NavMeshAgent agent)
	{
		base.Init(entity, agent);
		this.NPC = (entity as global::BaseNpc);
	}

	// Token: 0x06003C81 RID: 15489 RVA: 0x0017277C File Offset: 0x0017097C
	protected override bool SetCustomDestination(Vector3 pos, float speedFraction = 1f, float updateInterval = 0f)
	{
		if (!base.SetCustomDestination(pos, speedFraction, updateInterval))
		{
			return false;
		}
		base.Destination = pos;
		return true;
	}

	// Token: 0x06003C82 RID: 15490 RVA: 0x00172794 File Offset: 0x00170994
	protected override void UpdatePositionAndRotation(Vector3 moveToPosition, float delta)
	{
		base.transform.position = Vector3.MoveTowards(base.transform.position, moveToPosition, this.GetTargetSpeed() * delta);
		base.BaseEntity.ServerPosition = base.transform.localPosition;
		if (base.ReachedPosition(moveToPosition))
		{
			base.Stop();
			return;
		}
		this.UpdateRotation(moveToPosition, delta);
	}

	// Token: 0x06003C83 RID: 15491 RVA: 0x001727F4 File Offset: 0x001709F4
	private void UpdateRotation(Vector3 moveToPosition, float delta)
	{
		base.BaseEntity.ServerRotation = Quaternion.LookRotation(Vector3Ex.Direction(moveToPosition, base.transform.position));
	}
}
