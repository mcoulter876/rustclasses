using System;
using ConVar;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000521 RID: 1313
public class NPCNavigator : global::BaseNavigator
{
	// Token: 0x17000467 RID: 1127
	// (get) Token: 0x06003D26 RID: 15654 RVA: 0x00175768 File Offset: 0x00173968
	// (set) Token: 0x06003D27 RID: 15655 RVA: 0x00175770 File Offset: 0x00173970
	public global::BaseNpc NPC { get; private set; }

	// Token: 0x06003D28 RID: 15656 RVA: 0x0017577C File Offset: 0x0017397C
	public override void Init(global::BaseCombatEntity entity, NavMeshAgent agent)
	{
		base.Init(entity, agent);
		this.NPC = (entity as global::BaseNpc);
		this.sampleFailCount = 0;
	}

	// Token: 0x06003D29 RID: 15657 RVA: 0x0017579C File Offset: 0x0017399C
	public override void OnFailedToPlaceOnNavmesh()
	{
		base.OnFailedToPlaceOnNavmesh();
		if (SingletonComponent<global::DynamicNavMesh>.Instance == null || SingletonComponent<global::DynamicNavMesh>.Instance.IsBuilding)
		{
			return;
		}
		this.sampleFailCount++;
		if (this.DestroyOnFailedSampleCount > 0 && this.sampleFailCount >= this.DestroyOnFailedSampleCount)
		{
			Debug.LogWarning(string.Concat(new string[]
			{
				"Failed to sample navmesh ",
				this.sampleFailCount.ToString(),
				" times in a row at: ",
				base.transform.position.ToString(),
				". Destroying: ",
				base.gameObject.name
			}));
			if (this.NPC != null && !this.NPC.IsDestroyed)
			{
				this.NPC.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
	}

	// Token: 0x06003D2A RID: 15658 RVA: 0x0017587C File Offset: 0x00173A7C
	public override void OnPlacedOnNavmesh()
	{
		base.OnPlacedOnNavmesh();
		this.sampleFailCount = 0;
	}

	// Token: 0x06003D2B RID: 15659 RVA: 0x0017588C File Offset: 0x00173A8C
	protected override bool CanEnableNavMeshNavigation()
	{
		return base.CanEnableNavMeshNavigation();
	}

	// Token: 0x06003D2C RID: 15660 RVA: 0x0017589C File Offset: 0x00173A9C
	protected override bool CanUpdateMovement()
	{
		if (!base.CanUpdateMovement())
		{
			return false;
		}
		if (this.NPC != null && (this.NPC.IsDormant || !this.NPC.syncPosition) && base.Agent.enabled)
		{
			base.SetDestination(this.NPC.ServerPosition, 1f, 0f, 0f);
			return false;
		}
		return true;
	}

	// Token: 0x06003D2D RID: 15661 RVA: 0x0017590C File Offset: 0x00173B0C
	protected override void UpdatePositionAndRotation(Vector3 moveToPosition, float delta)
	{
		base.UpdatePositionAndRotation(moveToPosition, delta);
		this.UpdateRotation(moveToPosition, delta);
	}

	// Token: 0x06003D2E RID: 15662 RVA: 0x00175920 File Offset: 0x00173B20
	private void UpdateRotation(Vector3 moveToPosition, float delta)
	{
		if (this.overrideFacingDirectionMode != global::BaseNavigator.OverrideFacingDirectionMode.None)
		{
			return;
		}
		if (this.traversingNavMeshLink)
		{
			Vector3 vector = base.Agent.destination - base.BaseEntity.ServerPosition;
			if (vector.sqrMagnitude > 1f)
			{
				vector = this.currentNavMeshLinkEndPos - base.BaseEntity.ServerPosition;
			}
			float sqrMagnitude = vector.sqrMagnitude;
			return;
		}
		if ((base.Agent.destination - base.BaseEntity.ServerPosition).sqrMagnitude > 1f)
		{
			Vector3 normalized = base.Agent.desiredVelocity.normalized;
			if (normalized.sqrMagnitude > 0.001f)
			{
				base.BaseEntity.ServerRotation = Quaternion.LookRotation(normalized);
				return;
			}
		}
	}

	// Token: 0x06003D2F RID: 15663 RVA: 0x001759EC File Offset: 0x00173BEC
	public override void ApplyFacingDirectionOverride()
	{
		base.ApplyFacingDirectionOverride();
		base.BaseEntity.ServerRotation = Quaternion.LookRotation(base.FacingDirectionOverride);
	}

	// Token: 0x06003D30 RID: 15664 RVA: 0x00175A0C File Offset: 0x00173C0C
	public override bool IsSwimming()
	{
		return ConVar.AI.npcswimming && this.NPC != null && this.NPC.swimming;
	}

	// Token: 0x04002810 RID: 10256
	public int DestroyOnFailedSampleCount = 5;

	// Token: 0x04002812 RID: 10258
	private int sampleFailCount;
}
