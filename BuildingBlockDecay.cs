using System;
using ConVar;
using UnityEngine;

// Token: 0x02000827 RID: 2087
public class BuildingBlockDecay : global::Decay
{
	// Token: 0x060048B5 RID: 18613 RVA: 0x001AB7B4 File Offset: 0x001A99B4
	public override float GetDecayDelay(global::BaseEntity entity)
	{
		global::BuildingBlock buildingBlock = entity as global::BuildingBlock;
		global::BuildingGrade.Enum grade = buildingBlock ? buildingBlock.grade : global::BuildingGrade.Enum.Twigs;
		return base.GetDecayDelay(grade);
	}

	// Token: 0x060048B6 RID: 18614 RVA: 0x001AB7E4 File Offset: 0x001A99E4
	public override float GetDecayDuration(global::BaseEntity entity)
	{
		global::BuildingBlock buildingBlock = entity as global::BuildingBlock;
		global::BuildingGrade.Enum grade = buildingBlock ? buildingBlock.grade : global::BuildingGrade.Enum.Twigs;
		return base.GetDecayDuration(grade);
	}

	// Token: 0x060048B7 RID: 18615 RVA: 0x001AB814 File Offset: 0x001A9A14
	public override bool ShouldDecay(global::BaseEntity entity)
	{
		if (entity.net.group != null && entity.net.group.restricted)
		{
			return false;
		}
		if (ConVar.Decay.upkeep)
		{
			return true;
		}
		if (this.isFoundation)
		{
			return true;
		}
		global::BuildingBlock buildingBlock = entity as global::BuildingBlock;
		return (buildingBlock ? buildingBlock.grade : global::BuildingGrade.Enum.Twigs) == global::BuildingGrade.Enum.Twigs;
	}

	// Token: 0x060048B8 RID: 18616 RVA: 0x001AB870 File Offset: 0x001A9A70
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		this.isFoundation = (name.Contains("foundation") || name.Contains("hull"));
	}

	// Token: 0x04003503 RID: 13571
	protected bool isFoundation;
}
