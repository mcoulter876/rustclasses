using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000438 RID: 1080
public class TutorialBuildTarget : MonoBehaviour
{
	// Token: 0x060037D7 RID: 14295 RVA: 0x0015EE98 File Offset: 0x0015D098
	public bool IsValid(global::Construction toConstruct, global::Construction.Target target, ref global::Construction.Placement placement)
	{
		this.UpdateActive(target.player);
		if (!base.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (!this.TargetPrefab.isValid || toConstruct.prefabID != this.TargetPrefab.Get().prefabID)
		{
			bool flag = false;
			if (this.TargetItemDef != null && target.player != null && target.player.GetHeldEntity() != null && target.player.GetHeldEntity().GetItem() != null)
			{
				global::Item item = target.player.GetHeldEntity().GetItem();
				if (item.info != null && item.info.isRedirectOf == this.TargetItemDef)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		if (Vector3.Distance(placement.position, base.transform.position) >= this.MaxDistance)
		{
			return false;
		}
		if (target.socket != null && this.MaxValidAngle < 180f && Vector3.Angle(base.transform.forward, placement.rotation * Vector3.forward) > this.MaxValidAngle)
		{
			return false;
		}
		if (this.Snap)
		{
			placement.position = base.transform.position;
			placement.rotation = base.transform.rotation;
		}
		return true;
	}

	// Token: 0x060037D8 RID: 14296 RVA: 0x0015EFFC File Offset: 0x0015D1FC
	public bool IsValid(global::BasePlayer player, global::Deployable deployable, Vector3 worldPosition, Quaternion worldRotation)
	{
		this.UpdateActive(player);
		if (!base.gameObject.activeInHierarchy)
		{
			return false;
		}
		if (!this.TargetPrefab.isValid || deployable.prefabID != this.TargetPrefab.Get().prefabID)
		{
			bool flag = false;
			if (this.TargetItemDef != null && player != null && player.GetHeldEntity() != null && player.GetHeldEntity().GetItem() != null)
			{
				global::Item item = player.GetHeldEntity().GetItem();
				if (item.info != null && item.info.isRedirectOf == this.TargetItemDef)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		return Vector3.Distance(worldPosition, base.transform.position) < this.MaxDistance;
	}

	// Token: 0x060037D9 RID: 14297 RVA: 0x0015F0D0 File Offset: 0x0015D2D0
	public void UpdateActive(global::BasePlayer p)
	{
		if (p == null || p.GetActiveMissionIndex() < 0)
		{
			base.gameObject.SetActive(false);
			return;
		}
		global::BaseMission.MissionInstance activeMissionInstance = p.GetActiveMissionInstance();
		bool flag = activeMissionInstance != null && activeMissionInstance.GetMission() == this.RequiredMission;
		if (flag && this.RequiredMissionStage >= 0 && this.RequiredMissionStage <= activeMissionInstance.objectiveStatuses.Count && !activeMissionInstance.objectiveStatuses[this.RequiredMissionStage].started)
		{
			flag = false;
		}
		base.gameObject.SetActive(flag && !this.HasTargetBeenBuilt());
	}

	// Token: 0x060037DA RID: 14298 RVA: 0x0015F170 File Offset: 0x0015D370
	private bool HasTargetBeenBuilt()
	{
		if (!this.TargetPrefab.isValid)
		{
			return false;
		}
		List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(base.transform.position + this.PhysCheckOffset, 0.5f + this.MaxDistance, list, 1218652417, QueryTriggerInteraction.Collide);
		bool flag = false;
		uint prefabID = this.TargetPrefab.Get().prefabID;
		foreach (global::BaseEntity baseEntity in list)
		{
			if (baseEntity.prefabID == prefabID)
			{
				flag = true;
				break;
			}
			if (baseEntity is global::Door)
			{
				using (List<global::BaseEntity>.Enumerator enumerator2 = baseEntity.children.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.prefabID == prefabID)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (flag)
			{
				break;
			}
		}
		Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		return flag;
	}

	// Token: 0x040023D6 RID: 9174
	public global::BaseEntityRef TargetPrefab;

	// Token: 0x040023D7 RID: 9175
	public global::ItemDefinition TargetItemDef;

	// Token: 0x040023D8 RID: 9176
	public GameObject VisualObject;

	// Token: 0x040023D9 RID: 9177
	public Vector3 PhysCheckOffset = Vector3.zero;

	// Token: 0x040023DA RID: 9178
	public bool Snap = true;

	// Token: 0x040023DB RID: 9179
	public float MaxDistance = 0.5f;

	// Token: 0x040023DC RID: 9180
	public global::BaseMission RequiredMission;

	// Token: 0x040023DD RID: 9181
	public int RequiredMissionStage = -1;

	// Token: 0x040023DE RID: 9182
	public float MaxValidAngle = 180f;
}
