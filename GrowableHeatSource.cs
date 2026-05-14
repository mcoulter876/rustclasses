using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Spatial;
using UnityEngine;

// Token: 0x0200036B RID: 875
public class GrowableHeatSource : global::EntityComponent<global::BaseEntity>, IServerComponent
{
	// Token: 0x060034DE RID: 13534 RVA: 0x00151374 File Offset: 0x0014F574
	public float ApplyHeat(Vector3 forPosition)
	{
		if (base.baseEntity == null)
		{
			return 0f;
		}
		if (!base.baseEntity.IsOn())
		{
			global::IOEntity ioentity = base.baseEntity as global::IOEntity;
			if (ioentity == null || !ioentity.IsPowered())
			{
				return 0f;
			}
		}
		float num = Vector3.Distance(forPosition, base.transform.position);
		float num2 = this.HeatFalloff.Evaluate(num / ConVar.Server.artificialTemperatureGrowableRange);
		return this.heatAmount * num2;
	}

	// Token: 0x060034DF RID: 13535 RVA: 0x001513EC File Offset: 0x0014F5EC
	public void ForceUpdateGrowablesInRange()
	{
		List<global::IHeatSourceListener> list = Facepunch.Pool.Get<List<global::IHeatSourceListener>>();
		int layerMask = 524544;
		global::Vis.Entities<global::IHeatSourceListener>(base.transform.position, ConVar.Server.artificialTemperatureGrowableRange, list, layerMask, QueryTriggerInteraction.Collide);
		List<global::PlanterBox> list2 = Facepunch.Pool.Get<List<global::PlanterBox>>();
		foreach (global::IHeatSourceListener heatSourceListener in list)
		{
			global::GrowableEntity growableEntity = heatSourceListener as global::GrowableEntity;
			if (growableEntity != null)
			{
				if (!growableEntity.isServer)
				{
					continue;
				}
				global::PlanterBox planter = growableEntity.GetPlanter();
				if (planter != null && !list2.Contains(planter))
				{
					list2.Add(planter);
					planter.ForceTemperatureUpdate();
				}
			}
			heatSourceListener.OnHeatSourceChanged();
		}
		Facepunch.Pool.FreeUnmanaged<global::PlanterBox>(ref list2);
		Facepunch.Pool.FreeUnmanaged<global::IHeatSourceListener>(ref list);
	}

	// Token: 0x060034E0 RID: 13536 RVA: 0x001514B8 File Offset: 0x0014F6B8
	public override void InitShared()
	{
		base.InitShared();
		if (base.baseEntity.isServer)
		{
			Vector3 position = base.transform.position;
			global::GrowableHeatSource.FarmHeatSourceGrid.Add(this, position.x, position.z);
		}
	}

	// Token: 0x060034E1 RID: 13537 RVA: 0x001514FC File Offset: 0x0014F6FC
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.baseEntity.isServer)
		{
			global::GrowableHeatSource.FarmHeatSourceGrid.Remove(this);
		}
	}

	// Token: 0x04001F81 RID: 8065
	public float heatAmount = 5f;

	// Token: 0x04001F82 RID: 8066
	public AnimationCurve HeatFalloff = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	// Token: 0x04001F83 RID: 8067
	public static Grid<global::GrowableHeatSource> FarmHeatSourceGrid = new Grid<global::GrowableHeatSource>(32, 8096f);
}
