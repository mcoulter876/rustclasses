using System;
using System.Collections.Generic;
using Facepunch;
using LeTai;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000845 RID: 2117
public class TriggerDeepSeaPortal : global::TriggerBase
{
	// Token: 0x06004920 RID: 18720 RVA: 0x001AC70C File Offset: 0x001AA90C
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		if (ent.isClient)
		{
			return;
		}
		if (this.Portal.isClient)
		{
			return;
		}
		global::DeepSeaManager serverInstance = global::PointEntity<global::DeepSeaManager>.ServerInstance;
		if (serverInstance == null)
		{
			return;
		}
		if (!serverInstance.IsOpen())
		{
			return;
		}
		global::BoatBuildingBlock boatBuildingBlock = ent as global::BoatBuildingBlock;
		if (boatBuildingBlock != null && boatBuildingBlock.GetParentEntity() != null)
		{
			ent = boatBuildingBlock.GetParentEntity();
		}
		ValueTuple<bool, Translate.Phrase> valueTuple = this.CanEntityTeleport(ent);
		bool item = valueTuple.Item1;
		Translate.Phrase item2 = valueTuple.Item2;
		if (!item)
		{
			if (this.ShowToasts && item2 != null)
			{
				global::BasePlayer basePlayer = ent as global::BasePlayer;
				if (basePlayer != null)
				{
					basePlayer.ShowToast(global::GameTip.Styles.Blue_Long, item2, false, Array.Empty<string>());
					return;
				}
				global::BaseVehicle baseVehicle = ent as global::BaseVehicle;
				if (baseVehicle != null)
				{
					List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
					global::BaseVehicle.GetPassengersForVehicle(baseVehicle, list);
					foreach (global::BasePlayer basePlayer2 in list)
					{
						basePlayer2.ShowToast(global::GameTip.Styles.Blue_Long, item2, false, Array.Empty<string>());
					}
					Pool.FreeUnmanaged<global::BasePlayer>(ref list);
				}
			}
			return;
		}
		if (this.WillTeleport)
		{
			if (Interface.CallHook("OnDeepSeaTeleport", this, ent) != null)
			{
				return;
			}
			if (this.Portal.PortalMode == global::DeepSeaPortal.PortalModeEnum.Entrance)
			{
				this.Portal.NextFrames(delegate
				{
					global::PointEntity<global::DeepSeaManager>.ServerInstance.MoveToDeepSea(ent);
				}, 1);
				return;
			}
			this.Portal.NextFrames(delegate
			{
				global::PointEntity<global::DeepSeaManager>.ServerInstance.MoveToMainIsland(ent);
			}, 1);
		}
	}

	// Token: 0x06004921 RID: 18721 RVA: 0x001AC8B4 File Offset: 0x001AAAB4
	private ValueTuple<bool, Translate.Phrase> CanEntityTeleport(global::BaseEntity entity)
	{
		object obj = Interface.CallHook("CanTeleportDeepSea", entity, this.Portal);
		if (obj is ValueTuple<bool, Translate.Phrase>)
		{
			return (ValueTuple<bool, Translate.Phrase>)obj;
		}
		if (this.Portal.PortalMode == global::DeepSeaPortal.PortalModeEnum.Entrance)
		{
			return global::DeepSeaManager.CanTeleportToDeepSea(entity);
		}
		if (this.Portal.PortalMode == global::DeepSeaPortal.PortalModeEnum.Exit)
		{
			return global::DeepSeaManager.CanTeleportToMainIsland(entity);
		}
		return new ValueTuple<bool, Translate.Phrase>(false, null);
	}

	// Token: 0x0400355B RID: 13659
	public global::DeepSeaPortal Portal;

	// Token: 0x0400355C RID: 13660
	[Tooltip("Set to false if you only want this trigger to show toasts warning players why they can't enter the deep sea")]
	public bool WillTeleport = true;

	// Token: 0x0400355D RID: 13661
	public bool ShowToasts = true;
}
