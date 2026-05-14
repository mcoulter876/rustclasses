using System;
using ConVar;

// Token: 0x02000AB2 RID: 2738
public class GameModeHardcore : global::GameModeVanilla
{
	// Token: 0x06005521 RID: 21793 RVA: 0x001E5288 File Offset: 0x001E3488
	protected override void OnCreated()
	{
		base.OnCreated();
	}

	// Token: 0x06005522 RID: 21794 RVA: 0x001E5290 File Offset: 0x001E3490
	public override void InitShared()
	{
		base.InitShared();
	}

	// Token: 0x06005523 RID: 21795 RVA: 0x001E5298 File Offset: 0x001E3498
	public override void DestroyShared()
	{
		base.DestroyShared();
	}

	// Token: 0x06005524 RID: 21796 RVA: 0x001E52A0 File Offset: 0x001E34A0
	protected override float GetCraftingCostConVar(global::BaseGameMode.CraftingCostConVar conVar)
	{
		if (conVar == global::BaseGameMode.CraftingCostConVar.HardcoreFirearmAmmunition)
		{
			return ConVar.Server.hardcoreFirearmAmmunitionCraftingMultiplier;
		}
		return base.GetCraftingCostConVar(conVar);
	}

	// Token: 0x06005525 RID: 21797 RVA: 0x001E52B4 File Offset: 0x001E34B4
	public override void ServerInit()
	{
		base.ServerInit();
		foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
		{
			global::Recycler recycler = baseNetworkable as global::Recycler;
			if (recycler != null)
			{
				recycler.UpdateInSafeZone();
			}
		}
	}
}
