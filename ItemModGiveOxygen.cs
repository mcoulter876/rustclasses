using System;
using UnityEngine;

// Token: 0x02000C48 RID: 3144
public class ItemModGiveOxygen : global::ItemMod, global::IAirSupply
{
	// Token: 0x17000728 RID: 1832
	// (get) Token: 0x06005BC8 RID: 23496 RVA: 0x00207F1C File Offset: 0x0020611C
	public global::ItemModGiveOxygen.AirSupplyType AirType
	{
		get
		{
			return this.airType;
		}
	}

	// Token: 0x06005BC9 RID: 23497 RVA: 0x00207F24 File Offset: 0x00206124
	public float GetAirTimeRemaining(global::Item forItem)
	{
		return this.ConditionToTime(forItem);
	}

	// Token: 0x06005BCA RID: 23498 RVA: 0x00207F30 File Offset: 0x00206130
	public override void ModInit()
	{
		base.ModInit();
		this.cycleTime = 1f;
		global::ItemMod[] siblingMods = this.siblingMods;
		for (int i = 0; i < siblingMods.Length; i++)
		{
			global::ItemModCycle itemModCycle = siblingMods[i] as global::ItemModCycle;
			if (itemModCycle != null)
			{
				this.cycleTime = itemModCycle.timeBetweenCycles;
			}
		}
	}

	// Token: 0x06005BCB RID: 23499 RVA: 0x00207F7C File Offset: 0x0020617C
	public override void DoAction(global::Item item, global::BasePlayer player)
	{
		if (!item.hasCondition)
		{
			return;
		}
		if (item.conditionNormalized == 0f)
		{
			return;
		}
		if (player == null)
		{
			return;
		}
		float num = Mathf.Clamp01(0.525f);
		if (player.AirFactor() > num)
		{
			return;
		}
		if (item.parent == null)
		{
			return;
		}
		if (item.parent != player.inventory.containerWear)
		{
			return;
		}
		global::Effect.server.Run((!this.inhaled) ? this.inhaleEffect.resourcePath : this.exhaleEffect.resourcePath, player, global::StringPool.Get("jaw"), Vector3.zero, Vector3.forward, null, false, null, 0, global::Effect.Type.Generic);
		this.inhaled = !this.inhaled;
		if (!this.inhaled && global::WaterLevel.GetWaterDepth(player.eyes.position, true, true, player) > 3f)
		{
			global::Effect.server.Run(this.bubblesEffect.resourcePath, player, global::StringPool.Get("jaw"), Vector3.zero, Vector3.forward, null, false, null, 0, global::Effect.Type.Generic);
		}
		item.LoseCondition((float)this.amountToConsume);
		player.metabolism.oxygen.Add(1f);
	}

	// Token: 0x06005BCC RID: 23500 RVA: 0x00208098 File Offset: 0x00206298
	private float ConditionToTime(global::Item item)
	{
		if (item == null || !item.hasCondition)
		{
			return 0f;
		}
		return item.condition * ((float)this.amountToConsume / this.cycleTime);
	}

	// Token: 0x040049E1 RID: 18913
	public global::ItemModGiveOxygen.AirSupplyType airType = global::ItemModGiveOxygen.AirSupplyType.ScubaTank;

	// Token: 0x040049E2 RID: 18914
	public int amountToConsume = 1;

	// Token: 0x040049E3 RID: 18915
	public global::GameObjectRef inhaleEffect;

	// Token: 0x040049E4 RID: 18916
	public global::GameObjectRef exhaleEffect;

	// Token: 0x040049E5 RID: 18917
	public global::GameObjectRef bubblesEffect;

	// Token: 0x040049E6 RID: 18918
	private float cycleTime;

	// Token: 0x040049E7 RID: 18919
	private bool inhaled;

	// Token: 0x02000C49 RID: 3145
	public enum AirSupplyType
	{
		// Token: 0x040049E9 RID: 18921
		Lungs,
		// Token: 0x040049EA RID: 18922
		ScubaTank,
		// Token: 0x040049EB RID: 18923
		Submarine
	}
}
