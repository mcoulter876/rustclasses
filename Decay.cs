using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using UnityEngine;

// Token: 0x02000829 RID: 2089
public abstract class Decay : global::PrefabAttribute, IServerComponent
{
	// Token: 0x060048BE RID: 18622 RVA: 0x001AB8D8 File Offset: 0x001A9AD8
	protected float GetDecayDelay(global::BuildingGrade.Enum grade)
	{
		if (ConVar.Decay.upkeep)
		{
			if (ConVar.Decay.delay_override > 0f)
			{
				return ConVar.Decay.delay_override;
			}
			switch (grade)
			{
			default:
				return ConVar.Decay.delay_twig * 3600f;
			case global::BuildingGrade.Enum.Wood:
				return ConVar.Decay.delay_wood * 3600f;
			case global::BuildingGrade.Enum.Stone:
				return ConVar.Decay.delay_stone * 3600f;
			case global::BuildingGrade.Enum.Metal:
				return ConVar.Decay.delay_metal * 3600f;
			case global::BuildingGrade.Enum.TopTier:
				return ConVar.Decay.delay_toptier * 3600f;
			}
		}
		else
		{
			switch (grade)
			{
			default:
				return 3600f;
			case global::BuildingGrade.Enum.Wood:
				return 64800f;
			case global::BuildingGrade.Enum.Stone:
				return 64800f;
			case global::BuildingGrade.Enum.Metal:
				return 64800f;
			case global::BuildingGrade.Enum.TopTier:
				return 86400f;
			}
		}
	}

	// Token: 0x060048BF RID: 18623 RVA: 0x001AB98C File Offset: 0x001A9B8C
	protected float GetDecayDuration(global::BuildingGrade.Enum grade)
	{
		if (ConVar.Decay.upkeep)
		{
			if (ConVar.Decay.duration_override > 0f)
			{
				return ConVar.Decay.duration_override;
			}
			switch (grade)
			{
			default:
				return ConVar.Decay.duration_twig * 3600f;
			case global::BuildingGrade.Enum.Wood:
				return ConVar.Decay.duration_wood * 3600f;
			case global::BuildingGrade.Enum.Stone:
				return ConVar.Decay.duration_stone * 3600f;
			case global::BuildingGrade.Enum.Metal:
				return ConVar.Decay.duration_metal * 3600f;
			case global::BuildingGrade.Enum.TopTier:
				return ConVar.Decay.duration_toptier * 3600f;
			}
		}
		else
		{
			switch (grade)
			{
			default:
				return 3600f;
			case global::BuildingGrade.Enum.Wood:
				return 86400f;
			case global::BuildingGrade.Enum.Stone:
				return 172800f;
			case global::BuildingGrade.Enum.Metal:
				return 259200f;
			case global::BuildingGrade.Enum.TopTier:
				return 432000f;
			}
		}
	}

	// Token: 0x060048C0 RID: 18624 RVA: 0x001ABA40 File Offset: 0x001A9C40
	public static void BuildingDecayTouch(global::BuildingBlock buildingBlock)
	{
		if (ConVar.Decay.upkeep)
		{
			return;
		}
		List<global::DecayEntity> list = Facepunch.Pool.Get<List<global::DecayEntity>>();
		global::Vis.Entities<global::DecayEntity>(buildingBlock.transform.position, 40f, list, 2097408, QueryTriggerInteraction.Collide);
		for (int i = 0; i < list.Count; i++)
		{
			global::DecayEntity decayEntity = list[i];
			global::BuildingBlock buildingBlock2 = decayEntity as global::BuildingBlock;
			if (!buildingBlock2 || buildingBlock2.buildingID == buildingBlock.buildingID)
			{
				decayEntity.DecayTouch();
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::DecayEntity>(ref list);
	}

	// Token: 0x060048C1 RID: 18625 RVA: 0x001ABABC File Offset: 0x001A9CBC
	public static void EntityLinkDecayTouch(global::BaseEntity ent)
	{
		if (ConVar.Decay.upkeep)
		{
			return;
		}
		ent.EntityLinkBroadcast<global::DecayEntity>(delegate(global::DecayEntity decayEnt)
		{
			decayEnt.DecayTouch();
		});
	}

	// Token: 0x060048C2 RID: 18626 RVA: 0x001ABAEC File Offset: 0x001A9CEC
	public static void RadialDecayTouch(Vector3 pos, float radius, int mask)
	{
		if (ConVar.Decay.upkeep)
		{
			return;
		}
		List<global::DecayEntity> list = Facepunch.Pool.Get<List<global::DecayEntity>>();
		global::Vis.Entities<global::DecayEntity>(pos, radius, list, mask, QueryTriggerInteraction.Collide);
		for (int i = 0; i < list.Count; i++)
		{
			list[i].DecayTouch();
		}
		Facepunch.Pool.FreeUnmanaged<global::DecayEntity>(ref list);
	}

	// Token: 0x060048C3 RID: 18627 RVA: 0x001ABB38 File Offset: 0x001A9D38
	public virtual bool ShouldDecay(global::BaseEntity entity)
	{
		return true;
	}

	// Token: 0x060048C4 RID: 18628
	public abstract float GetDecayDelay(global::BaseEntity entity);

	// Token: 0x060048C5 RID: 18629
	public abstract float GetDecayDuration(global::BaseEntity entity);

	// Token: 0x060048C6 RID: 18630 RVA: 0x001ABB3C File Offset: 0x001A9D3C
	public virtual float GetDecayTickOverride()
	{
		return 0f;
	}

	// Token: 0x060048C7 RID: 18631 RVA: 0x001ABB44 File Offset: 0x001A9D44
	public virtual float GetHealScale(global::BaseEntity entity)
	{
		return ConVar.Decay.upkeep_heal_scale;
	}

	// Token: 0x060048C8 RID: 18632 RVA: 0x001ABB4C File Offset: 0x001A9D4C
	public virtual float GetHealDelay(global::DecayEntity decayEntity)
	{
		return 600f;
	}

	// Token: 0x060048C9 RID: 18633 RVA: 0x001ABB54 File Offset: 0x001A9D54
	protected override Type GetIndexedType()
	{
		return typeof(global::Decay);
	}

	// Token: 0x04003505 RID: 13573
	private const float hours = 3600f;
}
