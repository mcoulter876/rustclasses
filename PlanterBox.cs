using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000268 RID: 616
public class PlanterBox : global::StorageContainer, global::ISplashable
{
	// Token: 0x0600284E RID: 10318 RVA: 0x000FEDDC File Offset: 0x000FCFDC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PlanterBox.OnRpcMessage", 0))
		{
			if (rpc == 2965786167U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RequestSaturationUpdate ");
				}
				using (TimeWarning.New("RPC_RequestSaturationUpdate", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2965786167U, "RPC_RequestSaturationUpdate", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RequestSaturationUpdate(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_RequestSaturationUpdate", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600284F RID: 10319 RVA: 0x000FEF90 File Offset: 0x000FD190
	public override void ServerInit()
	{
		base.ServerInit();
		base.inventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
		base.inventory.SetOnlyAllowedItem(this.allowedItem);
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.InventoryItemFilter));
		this.SetupTimeCaches();
		global::SplashableStaticGrid.RegisterSplashable(this);
	}

	// Token: 0x06002850 RID: 10320 RVA: 0x000FF000 File Offset: 0x000FD200
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::SplashableStaticGrid.DeregisterSplashable(this);
	}

	// Token: 0x06002851 RID: 10321 RVA: 0x000FF010 File Offset: 0x000FD210
	public virtual void SetupTimeCaches()
	{
		this.sunExposure = new global::TimeCachedValue<float>
		{
			refreshCooldown = 30f,
			refreshRandomRange = 5f,
			updateValue = new Func<float>(this.CalculateSunExposure)
		};
		this.artificialLightExposure = new global::TimeCachedValue<float>
		{
			refreshCooldown = 60f,
			refreshRandomRange = 5f,
			updateValue = new Func<float>(this.CalculateArtificialLightExposure)
		};
		this.plantTemperature = new global::TimeCachedValue<float>
		{
			refreshCooldown = 20f,
			refreshRandomRange = 5f,
			updateValue = new Func<float>(this.CalculatePlantTemperature)
		};
		this.plantArtificalTemperature = new global::TimeCachedValue<float>
		{
			refreshCooldown = 60f,
			refreshRandomRange = 5f,
			updateValue = new Func<float>(this.CalculateArtificialTemperature)
		};
		this.lastRainCheck = 0f;
		base.InvokeRandomized(new Action(this.CalculateRainFactor), 20f, 30f, 15f);
	}

	// Token: 0x06002852 RID: 10322 RVA: 0x000FF11C File Offset: 0x000FD31C
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		if (added && this.ItemIsFertilizer(item))
		{
			this.FertilizeGrowables();
		}
	}

	// Token: 0x06002853 RID: 10323 RVA: 0x000FF138 File Offset: 0x000FD338
	public bool InventoryItemFilter(global::Item item, int targetSlot)
	{
		return item != null && this.ItemIsFertilizer(item);
	}

	// Token: 0x06002854 RID: 10324 RVA: 0x000FF14C File Offset: 0x000FD34C
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (this.HasPlants())
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemMustBeEmpty, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x06002855 RID: 10325 RVA: 0x000FF180 File Offset: 0x000FD380
	private bool ItemIsFertilizer(global::Item item)
	{
		return item.info.shortname == "fertilizer";
	}

	// Token: 0x06002856 RID: 10326 RVA: 0x000FF198 File Offset: 0x000FD398
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.resource = Facepunch.Pool.Get<BaseResource>();
		info.msg.resource.stage = this.soilSaturation;
	}

	// Token: 0x06002857 RID: 10327 RVA: 0x000FF1C8 File Offset: 0x000FD3C8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.resource != null)
		{
			this.soilSaturation = info.msg.resource.stage;
		}
	}

	// Token: 0x170002C0 RID: 704
	// (get) Token: 0x06002858 RID: 10328 RVA: 0x000FF1F4 File Offset: 0x000FD3F4
	public float soilSaturationFraction
	{
		get
		{
			return (float)this.soilSaturation / (float)this.soilSaturationMax;
		}
	}

	// Token: 0x170002C1 RID: 705
	// (get) Token: 0x06002859 RID: 10329 RVA: 0x000FF208 File Offset: 0x000FD408
	public int availableIdealWaterCapacity
	{
		get
		{
			return Mathf.Max(this.availableIdealWaterCapacity, Mathf.Max(this.idealSaturation - this.soilSaturation, 0));
		}
	}

	// Token: 0x170002C2 RID: 706
	// (get) Token: 0x0600285A RID: 10330 RVA: 0x000FF228 File Offset: 0x000FD428
	public int availableWaterCapacity
	{
		get
		{
			return this.soilSaturationMax - this.soilSaturation;
		}
	}

	// Token: 0x170002C3 RID: 707
	// (get) Token: 0x0600285B RID: 10331 RVA: 0x000FF238 File Offset: 0x000FD438
	public int idealSaturation
	{
		get
		{
			return Mathf.FloorToInt((float)this.soilSaturationMax * ConVar.Server.optimalPlanterQualitySaturation);
		}
	}

	// Token: 0x170002C4 RID: 708
	// (get) Token: 0x0600285C RID: 10332 RVA: 0x000FF24C File Offset: 0x000FD44C
	public bool BelowMinimumSaturationTriggerLevel
	{
		get
		{
			return this.soilSaturationFraction < global::PlanterBox.MinimumSaturationTriggerLevel;
		}
	}

	// Token: 0x170002C5 RID: 709
	// (get) Token: 0x0600285D RID: 10333 RVA: 0x000FF25C File Offset: 0x000FD45C
	public bool AboveMaximumSaturationTriggerLevel
	{
		get
		{
			return this.soilSaturationFraction > global::PlanterBox.MaximumSaturationTriggerLevel;
		}
	}

	// Token: 0x0600285E RID: 10334 RVA: 0x000FF26C File Offset: 0x000FD46C
	public void FertilizeGrowables()
	{
		if (Interface.CallHook("OnPlanterBoxFertilize", this) != null)
		{
			return;
		}
		int num = this.GetFertilizerCount();
		if (num <= 0)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in this.children)
		{
			if (!(baseEntity == null))
			{
				global::GrowableEntity growableEntity = baseEntity as global::GrowableEntity;
				if (!(growableEntity == null) && !growableEntity.Fertilized && this.ConsumeFertilizer())
				{
					growableEntity.Fertilize();
					num--;
					if (num == 0)
					{
						break;
					}
				}
			}
		}
	}

	// Token: 0x0600285F RID: 10335 RVA: 0x000FF30C File Offset: 0x000FD50C
	public int GetFertilizerCount()
	{
		int num = 0;
		for (int i = 0; i < base.inventory.capacity; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot != null && this.ItemIsFertilizer(slot))
			{
				num += slot.amount;
			}
		}
		return num;
	}

	// Token: 0x06002860 RID: 10336 RVA: 0x000FF354 File Offset: 0x000FD554
	public bool ConsumeFertilizer()
	{
		for (int i = 0; i < base.inventory.capacity; i++)
		{
			global::Item slot = base.inventory.GetSlot(i);
			if (slot != null && this.ItemIsFertilizer(slot))
			{
				int num = Mathf.Min(1, slot.amount);
				if (num > 0)
				{
					slot.UseItem(num);
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06002861 RID: 10337 RVA: 0x000FF3AC File Offset: 0x000FD5AC
	public int ConsumeWater(int amount, global::GrowableEntity ignoreEntity = null)
	{
		int num = Mathf.Min(amount, this.soilSaturation);
		this.soilSaturation -= num;
		this.RefreshGrowables(ignoreEntity);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return num;
	}

	// Token: 0x06002862 RID: 10338 RVA: 0x000FF3E4 File Offset: 0x000FD5E4
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return !base.IsDestroyed && !(splashType == null) && splashType.shortname != null && (splashType == global::WaterTypes.SaltWaterItemDef || splashType == global::WaterTypes.RadioactiveWaterItemDef || this.soilSaturation < this.soilSaturationMax);
	}

	// Token: 0x06002863 RID: 10339 RVA: 0x000FF438 File Offset: 0x000FD638
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		if (splashType == global::WaterTypes.SaltWaterItemDef)
		{
			this.soilSaturation = 0;
			this.RefreshGrowables(null);
			if (this.lastSplashNetworkUpdate > 60f)
			{
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				this.lastSplashNetworkUpdate = 0f;
			}
			return amount;
		}
		if (splashType == global::WaterTypes.RadioactiveWaterItemDef)
		{
			this.soilSaturation = 0;
			this.KillAllPlants();
			if (this.lastSplashNetworkUpdate > 60f)
			{
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				this.lastSplashNetworkUpdate = 0f;
			}
			return amount;
		}
		int num = Mathf.Min(this.availableWaterCapacity, amount);
		this.soilSaturation += num;
		this.RefreshGrowables(null);
		if (this.lastSplashNetworkUpdate > 60f)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.lastSplashNetworkUpdate = 0f;
		}
		return num;
	}

	// Token: 0x06002864 RID: 10340 RVA: 0x000FF51C File Offset: 0x000FD71C
	private void KillAllPlants()
	{
		if (this.children == null)
		{
			return;
		}
		for (int i = this.children.Count - 1; i >= 0; i--)
		{
			global::BaseEntity baseEntity = this.children[i];
			if (!(baseEntity == null))
			{
				global::GrowableEntity growableEntity = baseEntity as global::GrowableEntity;
				if (growableEntity != null)
				{
					growableEntity.ForceRemove();
				}
			}
		}
	}

	// Token: 0x06002865 RID: 10341 RVA: 0x000FF570 File Offset: 0x000FD770
	public virtual void RefreshGrowables(global::GrowableEntity ignoreEntity = null)
	{
		if (this.children == null)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in this.children)
		{
			if (!(baseEntity == null) && !(baseEntity == ignoreEntity))
			{
				global::GrowableEntity growableEntity = baseEntity as global::GrowableEntity;
				if (growableEntity != null)
				{
					growableEntity.QueueForQualityUpdate();
				}
			}
		}
	}

	// Token: 0x06002866 RID: 10342 RVA: 0x000FF5E8 File Offset: 0x000FD7E8
	public void ForceLightUpdate()
	{
		global::TimeCachedValue<float> timeCachedValue = this.sunExposure;
		if (timeCachedValue != null)
		{
			timeCachedValue.ForceNextRun();
		}
		global::TimeCachedValue<float> timeCachedValue2 = this.artificialLightExposure;
		if (timeCachedValue2 == null)
		{
			return;
		}
		timeCachedValue2.ForceNextRun();
	}

	// Token: 0x06002867 RID: 10343 RVA: 0x000FF60C File Offset: 0x000FD80C
	public void ForceTemperatureUpdate()
	{
		global::TimeCachedValue<float> timeCachedValue = this.plantArtificalTemperature;
		if (timeCachedValue == null)
		{
			return;
		}
		timeCachedValue.ForceNextRun();
	}

	// Token: 0x06002868 RID: 10344 RVA: 0x000FF620 File Offset: 0x000FD820
	public float GetSunExposure()
	{
		global::TimeCachedValue<float> timeCachedValue = this.sunExposure;
		if (timeCachedValue == null)
		{
			return 0f;
		}
		return timeCachedValue.Get(false);
	}

	// Token: 0x06002869 RID: 10345 RVA: 0x000FF638 File Offset: 0x000FD838
	public float CalculateSunExposure()
	{
		return global::GrowableEntity.SunRaycast(base.transform.position + new Vector3(0f, 1f, 0f));
	}

	// Token: 0x0600286A RID: 10346 RVA: 0x000FF664 File Offset: 0x000FD864
	public float GetArtificialLightExposure()
	{
		global::TimeCachedValue<float> timeCachedValue = this.artificialLightExposure;
		if (timeCachedValue == null)
		{
			return 0f;
		}
		return timeCachedValue.Get(false);
	}

	// Token: 0x0600286B RID: 10347 RVA: 0x000FF67C File Offset: 0x000FD87C
	public float CalculateArtificialLightExposure()
	{
		return global::GrowableEntity.CalculateArtificialLightExposure(base.transform);
	}

	// Token: 0x0600286C RID: 10348 RVA: 0x000FF68C File Offset: 0x000FD88C
	public float GetPlantTemperature()
	{
		global::TimeCachedValue<float> timeCachedValue = this.plantTemperature;
		float num = (timeCachedValue != null) ? timeCachedValue.Get(false) : 0f;
		global::TimeCachedValue<float> timeCachedValue2 = this.plantArtificalTemperature;
		return num + ((timeCachedValue2 != null) ? timeCachedValue2.Get(false) : 0f);
	}

	// Token: 0x0600286D RID: 10349 RVA: 0x000FF6C0 File Offset: 0x000FD8C0
	public float CalculatePlantTemperature()
	{
		return Mathf.Max(global::Climate.GetTemperature(base.transform.position), 15f);
	}

	// Token: 0x0600286E RID: 10350 RVA: 0x000FF6DC File Offset: 0x000FD8DC
	private bool HasPlants()
	{
		using (List<global::BaseEntity>.Enumerator enumerator = this.children.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is global::GrowableEntity)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600286F RID: 10351 RVA: 0x000FF738 File Offset: 0x000FD938
	public void CalculateRainFactor()
	{
		float rain = global::Climate.GetRain(base.transform.position);
		if (rain > 0f && global::WaterCatcher.TestIsOutside(base.transform, Vector3.up, 0.5f, global::PlanterBox.outsideTestDistance))
		{
			this.soilSaturation = Mathf.Clamp(this.soilSaturation + Mathf.RoundToInt(4f * rain * this.lastRainCheck), 0, this.soilSaturationMax);
			this.RefreshGrowables(null);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		this.lastRainCheck = 0f;
	}

	// Token: 0x06002870 RID: 10352 RVA: 0x000FF7CC File Offset: 0x000FD9CC
	public float CalculateArtificialTemperature()
	{
		return global::GrowableEntity.CalculateArtificialTemperature(base.transform);
	}

	// Token: 0x06002871 RID: 10353 RVA: 0x000FF7DC File Offset: 0x000FD9DC
	public virtual void OnPlantRemoved(global::GrowableEntity entity, global::BasePlayer byPlayer)
	{
	}

	// Token: 0x06002872 RID: 10354 RVA: 0x000FF7E0 File Offset: 0x000FD9E0
	public void OnPlantInserted(global::GrowableEntity entity, global::BasePlayer byPlayer)
	{
		if (!GameInfo.HasAchievements)
		{
			return;
		}
		List<uint> list = Facepunch.Pool.Get<List<uint>>();
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::GrowableEntity growableEntity = baseEntity as global::GrowableEntity;
			if (growableEntity != null && !list.Contains(growableEntity.prefabID))
			{
				list.Add(growableEntity.prefabID);
			}
		}
		if (list.Count == 9)
		{
			byPlayer.GiveAchievement("HONEST_WORK", false);
		}
		Facepunch.Pool.FreeUnmanaged<uint>(ref list);
	}

	// Token: 0x06002873 RID: 10355 RVA: 0x000FF87C File Offset: 0x000FDA7C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void RPC_RequestSaturationUpdate(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != null)
		{
			base.ClientRPC(global::RpcTarget.Player("RPC_ReceiveSaturationUpdate", msg.player), this.soilSaturation);
		}
	}

	// Token: 0x06002874 RID: 10356 RVA: 0x000FF8A8 File Offset: 0x000FDAA8
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x0400160B RID: 5643
	public bool PlantPot;

	// Token: 0x0400160C RID: 5644
	public int soilSaturation;

	// Token: 0x0400160D RID: 5645
	public int soilSaturationMax = 8000;

	// Token: 0x0400160E RID: 5646
	public MeshRenderer soilRenderer;

	// Token: 0x0400160F RID: 5647
	[ServerVar]
	public static float outsideTestDistance = 100f;

	// Token: 0x04001610 RID: 5648
	private static readonly float MinimumSaturationTriggerLevel = ConVar.Server.optimalPlanterQualitySaturation - 0.2f;

	// Token: 0x04001611 RID: 5649
	private static readonly float MaximumSaturationTriggerLevel = ConVar.Server.optimalPlanterQualitySaturation + 0.1f;

	// Token: 0x04001612 RID: 5650
	public global::TimeCachedValue<float> sunExposure;

	// Token: 0x04001613 RID: 5651
	public global::TimeCachedValue<float> artificialLightExposure;

	// Token: 0x04001614 RID: 5652
	public global::TimeCachedValue<float> plantTemperature;

	// Token: 0x04001615 RID: 5653
	public global::TimeCachedValue<float> plantArtificalTemperature;

	// Token: 0x04001616 RID: 5654
	private TimeSince lastSplashNetworkUpdate;

	// Token: 0x04001617 RID: 5655
	private TimeSince lastRainCheck;
}
