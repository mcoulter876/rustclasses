using System;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000522 RID: 1314
public class NPCPlayerNavigator : global::BaseNavigator
{
	// Token: 0x17000468 RID: 1128
	// (get) Token: 0x06003D32 RID: 15666 RVA: 0x00175A44 File Offset: 0x00173C44
	// (set) Token: 0x06003D33 RID: 15667 RVA: 0x00175A4C File Offset: 0x00173C4C
	public global::NPCPlayer NPCPlayerEntity { get; private set; }

	// Token: 0x06003D34 RID: 15668 RVA: 0x00175A58 File Offset: 0x00173C58
	public override void Init(global::BaseCombatEntity entity, NavMeshAgent agent)
	{
		base.Init(entity, agent);
		this.NPCPlayerEntity = (entity as global::NPCPlayer);
	}

	// Token: 0x06003D35 RID: 15669 RVA: 0x00175A70 File Offset: 0x00173C70
	protected override bool CanEnableNavMeshNavigation()
	{
		return base.CanEnableNavMeshNavigation() && (!this.NPCPlayerEntity.isMounted || this.CanNavigateMounted);
	}

	// Token: 0x06003D36 RID: 15670 RVA: 0x00175A94 File Offset: 0x00173C94
	protected override bool CanUpdateMovement()
	{
		if (!base.CanUpdateMovement())
		{
			return false;
		}
		if (this.NPCPlayerEntity.IsWounded())
		{
			return false;
		}
		if (base.CurrentNavigationType == global::BaseNavigator.NavigationType.NavMesh && (this.NPCPlayerEntity.IsDormant || !this.NPCPlayerEntity.syncPosition) && base.Agent.enabled)
		{
			base.SetDestination(this.NPCPlayerEntity.ServerPosition, 1f, 0f, 0f);
			return false;
		}
		return true;
	}

	// Token: 0x06003D37 RID: 15671 RVA: 0x00175B10 File Offset: 0x00173D10
	protected override void UpdatePositionAndRotation(Vector3 moveToPosition, float delta)
	{
		base.UpdatePositionAndRotation(moveToPosition, delta);
		if (this.overrideFacingDirectionMode == global::BaseNavigator.OverrideFacingDirectionMode.None)
		{
			if (base.CurrentNavigationType == global::BaseNavigator.NavigationType.NavMesh)
			{
				this.NPCPlayerEntity.SetAimDirection(base.Agent.desiredVelocity.normalized);
				return;
			}
			if (base.CurrentNavigationType == global::BaseNavigator.NavigationType.AStar || base.CurrentNavigationType == global::BaseNavigator.NavigationType.Base)
			{
				this.NPCPlayerEntity.SetAimDirection(Vector3Ex.Direction2D(moveToPosition, base.transform.position));
			}
		}
	}

	// Token: 0x06003D38 RID: 15672 RVA: 0x00175B84 File Offset: 0x00173D84
	public override void ApplyFacingDirectionOverride()
	{
		base.ApplyFacingDirectionOverride();
		if (this.overrideFacingDirectionMode == global::BaseNavigator.OverrideFacingDirectionMode.None || this.NPCPlayerEntity.IsUnityNull<global::NPCPlayer>())
		{
			return;
		}
		if (this.overrideFacingDirectionMode == global::BaseNavigator.OverrideFacingDirectionMode.Direction)
		{
			this.NPCPlayerEntity.SetAimDirection(this.facingDirectionOverride);
			return;
		}
		if (this.facingDirectionEntity != null)
		{
			Vector3 aimDirection = global::NPCPlayerNavigator.GetAimDirection(this.NPCPlayerEntity, this.facingDirectionEntity);
			this.facingDirectionOverride = aimDirection;
			this.NPCPlayerEntity.SetAimDirection(this.facingDirectionOverride);
		}
	}

	// Token: 0x06003D39 RID: 15673 RVA: 0x00175C00 File Offset: 0x00173E00
	private static Vector3 GetAimDirection(global::BasePlayer aimingPlayer, global::BaseEntity target)
	{
		if (target.IsUnityNull<global::BaseEntity>())
		{
			return Vector3Ex.Direction2D(aimingPlayer.transform.position + ((aimingPlayer.eyes != null) ? aimingPlayer.eyes.BodyForward() : aimingPlayer.transform.forward) * 1000f, aimingPlayer.transform.position);
		}
		if (Vector3Ex.Distance2D(aimingPlayer.transform.position, target.transform.position) <= 0.75f)
		{
			return Vector3Ex.Direction2D(target.transform.position, aimingPlayer.transform.position);
		}
		return (global::NPCPlayerNavigator.TargetAimPositionOffset(target) - ((aimingPlayer.eyes != null) ? aimingPlayer.eyes.position : aimingPlayer.transform.position)).normalized;
	}

	// Token: 0x06003D3A RID: 15674 RVA: 0x00175CE0 File Offset: 0x00173EE0
	private static Vector3 TargetAimPositionOffset(global::BaseEntity target)
	{
		global::BasePlayer basePlayer = target as global::BasePlayer;
		if (basePlayer != null)
		{
			if (basePlayer.IsSleeping() || basePlayer.IsWounded())
			{
				return basePlayer.transform.position + Vector3.up * 0.1f;
			}
			if (basePlayer.eyes != null)
			{
				return basePlayer.eyes.position - Vector3.up * 0.15f;
			}
		}
		return target.CenterPoint();
	}
}
