using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000338 RID: 824
public class Beehive : global::StorageContainer, global::IHeatSourceListener, global::ISplashable
{
	// Token: 0x060033A4 RID: 13220 RVA: 0x0014D160 File Offset: 0x0014B360
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved13) || base.HasFlag(global::BaseEntity.Flags.Reserved12))
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemMustBeEmpty, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x060033A5 RID: 13221 RVA: 0x0014D1B0 File Offset: 0x0014B3B0
	public bool IsOutsideAccurate()
	{
		return global::SocketMod_Inside.IsOutside(base.transform.position + Vector3.up * 0.2f, Quaternion.identity, global::Beehive.outsideLookupDirs, 2162688);
	}

	// Token: 0x060033A6 RID: 13222 RVA: 0x0014D1E8 File Offset: 0x0014B3E8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && info.fromDisk && info.msg.beehive != null)
		{
			this.createNewCombAccumulator = info.msg.beehive.currentProgress;
		}
	}

	// Token: 0x060033A7 RID: 13223 RVA: 0x0014D224 File Offset: 0x0014B424
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.beehive = Pool.Get<ProtoBuf.Beehive>();
		info.msg.beehive.currentProgress = this.createNewCombAccumulator;
		if (!info.forDisk)
		{
			info.msg.beehive.temperature = this.serverTemperature;
			info.msg.beehive.inside = this.serverOutside;
			info.msg.beehive.humidity = this.serverHumidity;
		}
	}

	// Token: 0x060033A8 RID: 13224 RVA: 0x0014D2A8 File Offset: 0x0014B4A8
	public override void OnItemRemovedFromStack(global::Item item, int amount)
	{
		base.OnItemRemovedFromStack(item, amount);
		this.OnItemAddedOrRemoved(item, false);
	}

	// Token: 0x060033A9 RID: 13225 RVA: 0x0014D2BC File Offset: 0x0014B4BC
	public override void OnItemAddedToStack(global::Item item, int amount)
	{
		base.OnItemAddedToStack(item, amount);
		this.OnItemAddedOrRemoved(item, true);
	}

	// Token: 0x060033AA RID: 13226 RVA: 0x0014D2D0 File Offset: 0x0014B4D0
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		this.CheckNucleus();
		float num = (float)base.inventory.GetAmount(this.HoneyCombDefinition.itemid, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved13, num > 0f && this.hasNucleus, false, true);
		if (!added && item.info == this.HoneyCombDefinition)
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(base.LastLootedBy);
			if (basePlayer != null && basePlayer.IsAlive() && !basePlayer.IsNpc && basePlayer.isServer)
			{
				this.timeSinceAngryBees = 0f;
				base.SetFlag(global::BaseEntity.Flags.Reserved14, true, false, true);
			}
		}
		if (base.inventory.IsFull(true))
		{
			this.StopHive();
		}
	}

	// Token: 0x060033AB RID: 13227 RVA: 0x0014D398 File Offset: 0x0014B598
	private void OnPhysicsNeighbourChanged()
	{
		using (TimeWarning.New("Beehive.OnPhysicsNeighbourChanged", 0))
		{
			this.CalculateQualifiers(true);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x060033AC RID: 13228 RVA: 0x0014D3DC File Offset: 0x0014B5DC
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		if (base.isClient)
		{
			return;
		}
		this.CheckNucleus();
	}

	// Token: 0x060033AD RID: 13229 RVA: 0x0014D3F8 File Offset: 0x0014B5F8
	public override void ServerInit()
	{
		base.ServerInit();
		this.CalculateQualifiers(true);
		this.CheckNucleus();
		base.InvokeRepeating(new Action(this.HiveUpdateTick), 0f, 1f);
		global::SplashableStaticGrid.RegisterSplashable(this);
	}

	// Token: 0x060033AE RID: 13230 RVA: 0x0014D430 File Offset: 0x0014B630
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::SplashableStaticGrid.DeregisterSplashable(this);
	}

	// Token: 0x060033AF RID: 13231 RVA: 0x0014D440 File Offset: 0x0014B640
	public void OnHeatSourceChanged()
	{
		this.CalculateQualifiers(true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060033B0 RID: 13232 RVA: 0x0014D450 File Offset: 0x0014B650
	private void HiveUpdateTick()
	{
		if (this.timeSinceAngryBees > this.beeStingTime)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
		}
	}

	// Token: 0x060033B1 RID: 13233 RVA: 0x0014D474 File Offset: 0x0014B674
	private void GenerateHoneyComb()
	{
		float num = (float)base.inventory.GetAmount(this.HoneyCombDefinition.itemid, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved13, num > 0f && this.hasNucleus, false, true);
		this.createNewCombAccumulator += this.growthRate * this.honeyCombProductionMultiplier;
		if (this.createNewCombAccumulator >= 1f)
		{
			this.createNewCombAccumulator = 0f;
			if (this.hasNucleus)
			{
				global::Item slot = base.inventory.GetSlot(0);
				if (slot != null)
				{
					int num2 = slot.instanceData.dataInt;
					if (global::NucleusGrading.XpToGrade((float)num2) != global::NucleusGrading.NucleusGrade.Grade1)
					{
						num2 += global::Beehive.xpIncreasePerHoneycomb;
						this.SetNucleusData(slot, num2);
					}
				}
			}
			global::Item item = global::ItemManager.Create(this.HoneyCombDefinition, 1, 0UL, true);
			if (!item.MoveToContainer(base.inventory, -1, true, false, null, true))
			{
				this.StopHive();
				item.Drop(base.inventory.dropPosition, base.inventory.dropVelocity, default(Quaternion));
			}
		}
	}

	// Token: 0x060033B2 RID: 13234 RVA: 0x0014D57C File Offset: 0x0014B77C
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		if (targetSlot == 0)
		{
			return item.info.shortname.Equals(this.allowedItem.shortname);
		}
		if (targetSlot > 0)
		{
			return item.info.shortname.Equals(this.allowedItem2.shortname);
		}
		return base.ItemFilter(item, targetSlot);
	}

	// Token: 0x060033B3 RID: 13235 RVA: 0x0014D5D0 File Offset: 0x0014B7D0
	public bool WantsSplash(global::ItemDefinition splashType, int amount)
	{
		return splashType == global::WaterTypes.RadioactiveWaterItemDef;
	}

	// Token: 0x060033B4 RID: 13236 RVA: 0x0014D5E0 File Offset: 0x0014B7E0
	public int DoSplash(global::ItemDefinition splashType, int amount)
	{
		if (splashType == global::WaterTypes.RadioactiveWaterItemDef)
		{
			global::Item slot = base.inventory.GetSlot(0);
			if (slot != null)
			{
				this.hasNucleus = (slot.info.GetComponent<global::ItemModBeehiveNucleus>() != null);
				if (this.hasNucleus)
				{
					base.inventory.Remove(slot);
					slot.Remove(0f);
				}
			}
			return amount;
		}
		return amount;
	}

	// Token: 0x060033B5 RID: 13237 RVA: 0x0014D644 File Offset: 0x0014B844
	private void SetNucleusData(global::Item targetItem, int xp)
	{
		if (targetItem == null)
		{
			return;
		}
		targetItem.instanceData = new ProtoBuf.Item.InstanceData
		{
			ShouldPool = false,
			dataInt = xp
		};
	}

	// Token: 0x060033B6 RID: 13238 RVA: 0x0014D664 File Offset: 0x0014B864
	private void CheckNucleus()
	{
		if (base.inventory == null)
		{
			return;
		}
		global::Item slot = base.inventory.GetSlot(0);
		if (slot != null)
		{
			this.hasNucleus = (slot.info.GetComponent<global::ItemModBeehiveNucleus>() != null);
			if (slot == null || slot.instanceData == null || (slot.instanceData.dataInt == 0 && slot.instanceData.dataFloat == 0f))
			{
				this.SetNucleusData(slot, 0);
			}
			this.createNewCombAccumulator = 0f;
		}
		else
		{
			this.hasNucleus = false;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved12, this.hasNucleus, false, true);
		if (this.hasNucleus)
		{
			this.StartHive();
			return;
		}
		this.StopHive();
	}

	// Token: 0x060033B7 RID: 13239 RVA: 0x0014D71C File Offset: 0x0014B91C
	private void StartHive()
	{
		if (!base.IsInvoking(new Action(this.UpdateGrowthRate)))
		{
			base.InvokeRepeating(new Action(this.UpdateGrowthRate), 0f, global::Beehive.updateHiveInterval);
		}
		if (!base.IsInvoking(new Action(this.GenerateHoneyComb)))
		{
			base.InvokeRepeating(new Action(this.GenerateHoneyComb), global::Beehive.updateHiveInterval, global::Beehive.updateHiveInterval);
		}
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		this.CalculateQualifiers(true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060033B8 RID: 13240 RVA: 0x0014D7A4 File Offset: 0x0014B9A4
	private void StopHive()
	{
		if (base.IsInvoking(new Action(this.UpdateGrowthRate)))
		{
			base.CancelInvoke(new Action(this.UpdateGrowthRate));
		}
		if (base.IsInvoking(new Action(this.GenerateHoneyComb)))
		{
			base.CancelInvoke(new Action(this.GenerateHoneyComb));
		}
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060033B9 RID: 13241 RVA: 0x0014D810 File Offset: 0x0014BA10
	public float CalculateRain()
	{
		float result;
		using (PooledList<global::BaseEntity> pooledList = Pool.Get<PooledList<global::BaseEntity>>())
		{
			SingletonComponent<global::NpcFireManager>.Instance.GetFiresAround(base.transform.position, 2f, pooledList);
			if (pooledList.Count > 0)
			{
				result = 0f;
			}
			else if (!this.IsOutside())
			{
				result = 0f;
			}
			else
			{
				result = global::Climate.GetRain(base.transform.position);
			}
		}
		return result;
	}

	// Token: 0x060033BA RID: 13242 RVA: 0x0014D890 File Offset: 0x0014BA90
	public float CalculateTemperature()
	{
		float temperature = global::Climate.GetTemperature(base.transform.position);
		float num = global::GrowableEntity.CalculateArtificialTemperature(base.transform);
		bool flag = num >= 10f;
		bool flag2 = temperature < 10f;
		bool flag3 = temperature < 16f && !flag2;
		if (flag)
		{
			if (flag3)
			{
				return 20f;
			}
			if (flag2)
			{
				return 16f;
			}
		}
		return temperature + num;
	}

	// Token: 0x060033BB RID: 13243 RVA: 0x0014D8FC File Offset: 0x0014BAFC
	private void CalculateQualifiers(bool force = false)
	{
		using (TimeWarning.New("Beehive.CalculateQualifiers", 0))
		{
			if (this.temperatureExposure == null)
			{
				this.temperatureExposure = new global::TimeCachedValue<float>
				{
					refreshCooldown = global::Beehive.updateHiveStatsInterval,
					refreshRandomRange = 5f,
					updateValue = new Func<float>(this.CalculateTemperature)
				};
			}
			if (this.outsideCheck == null)
			{
				this.outsideCheck = new global::TimeCachedValue<bool>
				{
					refreshCooldown = global::Beehive.updateHiveStatsInterval,
					refreshRandomRange = 5f,
					updateValue = new Func<bool>(this.IsOutsideAccurate)
				};
			}
			if (this.humidityExposure == null)
			{
				this.humidityExposure = new global::TimeCachedValue<float>
				{
					refreshCooldown = global::Beehive.updateHiveStatsInterval,
					refreshRandomRange = 5f,
					updateValue = new Func<float>(this.CalculateRain)
				};
			}
			this.serverHumidity = this.humidityExposure.Get(force);
			this.serverTemperature = this.temperatureExposure.Get(force);
			this.serverOutside = this.outsideCheck.Get(force);
		}
	}

	// Token: 0x060033BC RID: 13244 RVA: 0x0014DA18 File Offset: 0x0014BC18
	private void UpdateGrowthRate()
	{
		using (TimeWarning.New("Beehive.UpdateGrowthRate", 0))
		{
			this.CalculateQualifiers(false);
			float num = this.serverTemperature;
			float num2;
			if (num < 28f)
			{
				if (num >= 10f)
				{
					if (num >= 16f)
					{
						num2 = 0.1f;
					}
					else
					{
						num2 = 0.05f;
					}
				}
				else
				{
					num2 = 0.010000001f;
				}
			}
			else if (num >= 40f)
			{
				num2 = 0.010000001f;
			}
			else
			{
				num2 = 0.05f;
			}
			this.growthRate = num2;
			global::Item slot = base.inventory.GetSlot(0);
			if (slot != null)
			{
				global::NucleusGrading.NucleusGrade nucleusGrade = global::NucleusGrading.XpToGrade((float)slot.instanceData.dataInt);
				if (nucleusGrade == global::NucleusGrading.NucleusGrade.Grade2)
				{
					this.growthRate *= 2f;
				}
				else if (nucleusGrade == global::NucleusGrading.NucleusGrade.Grade1)
				{
					this.growthRate *= 3f;
				}
			}
			if (this.serverHumidity >= 0.5f)
			{
				this.growthRate *= 0.5f;
			}
			if (!this.serverOutside)
			{
				this.growthRate = 0f;
			}
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x060033BD RID: 13245 RVA: 0x0014DB38 File Offset: 0x0014BD38
	public override void DropItems(global::BaseEntity initiator = null)
	{
		bool flag = false;
		int index = -1;
		for (int i = 0; i < base.inventory.itemList.Count; i++)
		{
			if (base.inventory.itemList[i].info == this.BeeNucleusDefinition)
			{
				flag = true;
				index = i;
			}
		}
		if (flag && base.inventory.Remove(base.inventory.itemList[index]))
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.masterSwarm.resourcePath, base.transform.position + Vector3.up * 1.5f, Quaternion.identity, true);
			global::BasePlayer basePlayer = this.creatorEntity as global::BasePlayer;
			if (basePlayer != null)
			{
				baseEntity.creatorEntity = basePlayer;
				baseEntity.OwnerID = basePlayer.userID;
			}
			baseEntity.Spawn();
		}
		base.DropItems(initiator);
	}

	// Token: 0x04001EAC RID: 7852
	[Header("Beehive Settings")]
	public global::ItemDefinition HoneyCombDefinition;

	// Token: 0x04001EAD RID: 7853
	public global::ItemDefinition BeeNucleusDefinition;

	// Token: 0x04001EAE RID: 7854
	public float growthRate = 0.05f;

	// Token: 0x04001EAF RID: 7855
	public float beeStingTime = 2f;

	// Token: 0x04001EB0 RID: 7856
	[Header("References")]
	public global::TriggerHurtEx hurtTrigger;

	// Token: 0x04001EB1 RID: 7857
	public global::GameObjectRef masterSwarm;

	// Token: 0x04001EB2 RID: 7858
	public const global::BaseEntity.Flags HasNucleus = global::BaseEntity.Flags.Reserved12;

	// Token: 0x04001EB3 RID: 7859
	public const global::BaseEntity.Flags HasBees = global::BaseEntity.Flags.Reserved13;

	// Token: 0x04001EB4 RID: 7860
	public const global::BaseEntity.Flags AngryBees = global::BaseEntity.Flags.Reserved14;

	// Token: 0x04001EB5 RID: 7861
	[ServerVar(Help = "How long before a Beehive will update")]
	public static float updateHiveInterval = 120f;

	// Token: 0x04001EB6 RID: 7862
	[ServerVar(Help = "How long before the Beehive will perform temperature and inside checks")]
	public static float updateHiveStatsInterval = 120f;

	// Token: 0x04001EB7 RID: 7863
	[ServerVar(Help = "How much the Nucleus's XP should be increased per honeycomb generated")]
	public static int xpIncreasePerHoneycomb = 2;

	// Token: 0x04001EB8 RID: 7864
	private static Vector3[] outsideLookupDirs = new Vector3[]
	{
		new Vector3(0f, 1f, 0f).normalized,
		new Vector3(1f, 0f, 0f).normalized,
		new Vector3(0f, 0f, 1f).normalized,
		new Vector3(-1f, 0f, 0f).normalized,
		new Vector3(0f, 0f, -1f).normalized
	};

	// Token: 0x04001EB9 RID: 7865
	private bool hasNucleus;

	// Token: 0x04001EBA RID: 7866
	private float createNewCombAccumulator;

	// Token: 0x04001EBB RID: 7867
	private float honeyCombProductionMultiplier = 2f;

	// Token: 0x04001EBC RID: 7868
	private TimeSince timeSinceAngryBees;

	// Token: 0x04001EBD RID: 7869
	private global::TimeCachedValue<float> temperatureExposure;

	// Token: 0x04001EBE RID: 7870
	private global::TimeCachedValue<float> humidityExposure;

	// Token: 0x04001EBF RID: 7871
	private global::TimeCachedValue<bool> outsideCheck;

	// Token: 0x04001EC0 RID: 7872
	private float serverHumidity;

	// Token: 0x04001EC1 RID: 7873
	private float serverTemperature;

	// Token: 0x04001EC2 RID: 7874
	private bool serverOutside;
}
