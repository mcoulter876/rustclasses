using System;
using Facepunch;
using Facepunch.Rust;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000870 RID: 2160
public class MiningQuarry : global::BaseResourceExtractor
{
	// Token: 0x060049CE RID: 18894 RVA: 0x001AEE10 File Offset: 0x001AD010
	public bool IsEngineOn()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x060049CF RID: 18895 RVA: 0x001AEE1C File Offset: 0x001AD01C
	public void SetOn(bool isOn)
	{
		base.SetFlag(global::BaseEntity.Flags.On, isOn, false, true);
		this.engineSwitchPrefab.instance.SetFlag(global::BaseEntity.Flags.On, isOn, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.engineSwitchPrefab.instance.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		if (isOn)
		{
			base.InvokeRepeating(new Action(this.ProcessResources), this.processRate, this.processRate);
			return;
		}
		base.CancelInvoke(new Action(this.ProcessResources));
	}

	// Token: 0x060049D0 RID: 18896 RVA: 0x001AEE94 File Offset: 0x001AD094
	public void EngineSwitch(bool isOn)
	{
		if (isOn && this.FuelCheck())
		{
			this.SetOn(true);
			return;
		}
		this.SetOn(false);
	}

	// Token: 0x060049D1 RID: 18897 RVA: 0x001AEEB0 File Offset: 0x001AD0B0
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.isStatic)
		{
			this.UpdateStaticDeposit();
		}
		else
		{
			global::ResourceDepositManager.ResourceDeposit orCreate = global::ResourceDepositManager.GetOrCreate(base.transform.position);
			this._linkedDeposit = orCreate;
		}
		this.SpawnChildEntities();
		this.engineSwitchPrefab.instance.SetFlag(global::BaseEntity.Flags.On, base.HasFlag(global::BaseEntity.Flags.On), false, true);
		if (base.isServer)
		{
			global::ItemContainer inventory = this.fuelStoragePrefab.instance.GetComponent<global::StorageContainer>().inventory;
			inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptItem));
		}
	}

	// Token: 0x060049D2 RID: 18898 RVA: 0x001AEF4C File Offset: 0x001AD14C
	public bool CanAcceptItem(global::Item item, int targetSlot)
	{
		return item.info.shortname == "diesel_barrel";
	}

	// Token: 0x060049D3 RID: 18899 RVA: 0x001AEF64 File Offset: 0x001AD164
	public void UpdateStaticDeposit()
	{
		if (!this.isStatic)
		{
			return;
		}
		if (this._linkedDeposit == null)
		{
			this._linkedDeposit = new global::ResourceDepositManager.ResourceDeposit();
		}
		else
		{
			this._linkedDeposit._resources.Clear();
		}
		if (this.staticType == global::MiningQuarry.QuarryType.None)
		{
			this._linkedDeposit.Add(global::ItemManager.FindItemDefinition("stones"), 1f, 1000, 0.3f, global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
			this._linkedDeposit.Add(global::ItemManager.FindItemDefinition("metal.ore"), 1f, 1000, 5f, global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
			this._linkedDeposit.Add(global::ItemManager.FindItemDefinition("sulfur.ore"), 1f, 1000, 7.5f, global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
			this._linkedDeposit.Add(global::ItemManager.FindItemDefinition("hq.metal.ore"), 1f, 1000, 75f, global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
		}
		else if (this.staticType == global::MiningQuarry.QuarryType.Basic)
		{
			this._linkedDeposit.Add(global::ItemManager.FindItemDefinition("metal.ore"), 1f, 1000, 1f, global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
			this._linkedDeposit.Add(global::ItemManager.FindItemDefinition("stones"), 1f, 1000, 0.2f, global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
		}
		else if (this.staticType == global::MiningQuarry.QuarryType.Sulfur)
		{
			this._linkedDeposit.Add(global::ItemManager.FindItemDefinition("sulfur.ore"), 1f, 1000, 1f, global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
		}
		else if (this.staticType == global::MiningQuarry.QuarryType.HQM)
		{
			this._linkedDeposit.Add(global::ItemManager.FindItemDefinition("hq.metal.ore"), 1f, 1000, 20f, global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, false);
		}
		this._linkedDeposit.Add(global::ItemManager.FindItemDefinition("crude.oil"), 1f, 1000, 16.666666f, global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, true);
		this._linkedDeposit.Add(global::ItemManager.FindItemDefinition("lowgradefuel"), 1f, 1000, 5.882353f, global::ResourceDepositManager.ResourceDeposit.surveySpawnType.ITEM, true);
	}

	// Token: 0x060049D4 RID: 18900 RVA: 0x001AF14C File Offset: 0x001AD34C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.EngineSwitch(base.HasFlag(global::BaseEntity.Flags.On));
		this.UpdateStaticDeposit();
	}

	// Token: 0x060049D5 RID: 18901 RVA: 0x001AF168 File Offset: 0x001AD368
	public void SpawnChildEntities()
	{
		this.engineSwitchPrefab.DoSpawn(this);
		this.hopperPrefab.DoSpawn(this);
		this.fuelStoragePrefab.DoSpawn(this);
	}

	// Token: 0x060049D6 RID: 18902 RVA: 0x001AF190 File Offset: 0x001AD390
	public void ProcessResources()
	{
		if (this._linkedDeposit == null)
		{
			return;
		}
		if (this.hopperPrefab.instance == null)
		{
			return;
		}
		if (!this.FuelCheck())
		{
			this.SetOn(false);
		}
		float num = Mathf.Min(this.workToAdd, this.pendingWork);
		this.pendingWork -= num;
		foreach (global::ResourceDepositManager.ResourceDeposit.ResourceDepositEntry resourceDepositEntry in this._linkedDeposit._resources)
		{
			if ((this.canExtractLiquid || !resourceDepositEntry.isLiquid) && (this.canExtractSolid || resourceDepositEntry.isLiquid))
			{
				float workNeeded = resourceDepositEntry.workNeeded;
				int num2 = Mathf.FloorToInt(resourceDepositEntry.workDone / workNeeded);
				resourceDepositEntry.workDone += num;
				int num3 = Mathf.FloorToInt(resourceDepositEntry.workDone / workNeeded);
				if (resourceDepositEntry.workDone > workNeeded)
				{
					resourceDepositEntry.workDone %= workNeeded;
				}
				if (num2 != num3)
				{
					int iAmount = num3 - num2;
					global::Item item = global::ItemManager.Create(resourceDepositEntry.type, iAmount, 0UL, true);
					Facepunch.Rust.Analytics.Azure.OnQuarryItem(Facepunch.Rust.Analytics.Azure.ResourceMode.Produced, item.info.shortname, item.amount, this);
					if (Interface.CallHook("OnQuarryGather", this, item) != null)
					{
						item.Remove(0f);
					}
					else if (!item.MoveToContainer(this.hopperPrefab.instance.GetComponent<global::StorageContainer>().inventory, -1, true, false, null, true))
					{
						item.Remove(0f);
						this.SetOn(false);
					}
				}
			}
		}
	}

	// Token: 0x060049D7 RID: 18903 RVA: 0x001AF344 File Offset: 0x001AD544
	public bool FuelCheck()
	{
		if (this.pendingWork > 0f)
		{
			return true;
		}
		global::Item item = this.fuelStoragePrefab.instance.GetComponent<global::StorageContainer>().inventory.FindItemByItemName("diesel_barrel");
		object obj = Interface.CallHook("OnQuarryConsumeFuel", this, item);
		if (obj is global::Item)
		{
			item = (global::Item)obj;
		}
		if (item != null && item.amount >= 1)
		{
			this.pendingWork += this.workPerFuel;
			Facepunch.Rust.Analytics.Azure.OnQuarryItem(Facepunch.Rust.Analytics.Azure.ResourceMode.Consumed, item.info.shortname, 1, this);
			item.UseItem(1);
			return true;
		}
		return false;
	}

	// Token: 0x060049D8 RID: 18904 RVA: 0x001AF3DC File Offset: 0x001AD5DC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			if (this.fuelStoragePrefab.instance == null || this.hopperPrefab.instance == null)
			{
				Debug.Log("Cannot save mining quary because children were null");
				return;
			}
			info.msg.miningQuarry = Pool.Get<ProtoBuf.MiningQuarry>();
			info.msg.miningQuarry.extractor = Pool.Get<ResourceExtractor>();
			info.msg.miningQuarry.extractor.fuelContents = this.fuelStoragePrefab.instance.GetComponent<global::StorageContainer>().inventory.Save(true);
			info.msg.miningQuarry.extractor.outputContents = this.hopperPrefab.instance.GetComponent<global::StorageContainer>().inventory.Save(true);
			info.msg.miningQuarry.staticType = (int)this.staticType;
		}
	}

	// Token: 0x060049D9 RID: 18905 RVA: 0x001AF4C8 File Offset: 0x001AD6C8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && info.msg.miningQuarry != null)
		{
			if (this.fuelStoragePrefab.instance == null || this.hopperPrefab.instance == null)
			{
				Debug.Log("Cannot load mining quary because children were null");
				return;
			}
			this.fuelStoragePrefab.instance.GetComponent<global::StorageContainer>().inventory.Load(info.msg.miningQuarry.extractor.fuelContents);
			this.hopperPrefab.instance.GetComponent<global::StorageContainer>().inventory.Load(info.msg.miningQuarry.extractor.outputContents);
			this.staticType = (global::MiningQuarry.QuarryType)info.msg.miningQuarry.staticType;
		}
	}

	// Token: 0x0400361A RID: 13850
	public Animator beltAnimator;

	// Token: 0x0400361B RID: 13851
	public Renderer beltScrollRenderer;

	// Token: 0x0400361C RID: 13852
	public int scrollMatIndex = 3;

	// Token: 0x0400361D RID: 13853
	public float animatorSpeedChange = 1f;

	// Token: 0x0400361E RID: 13854
	public float beltScrollSpeedMultiplier = 1f;

	// Token: 0x0400361F RID: 13855
	public global::SoundPlayer[] onSounds;

	// Token: 0x04003620 RID: 13856
	public float processRate = 5f;

	// Token: 0x04003621 RID: 13857
	public float workToAdd = 15f;

	// Token: 0x04003622 RID: 13858
	public float workPerFuel = 1000f;

	// Token: 0x04003623 RID: 13859
	public float pendingWork;

	// Token: 0x04003624 RID: 13860
	public global::GameObjectRef bucketDropEffect;

	// Token: 0x04003625 RID: 13861
	public GameObject bucketDropTransform;

	// Token: 0x04003626 RID: 13862
	public global::MiningQuarry.ChildPrefab engineSwitchPrefab;

	// Token: 0x04003627 RID: 13863
	public global::MiningQuarry.ChildPrefab hopperPrefab;

	// Token: 0x04003628 RID: 13864
	public global::MiningQuarry.ChildPrefab fuelStoragePrefab;

	// Token: 0x04003629 RID: 13865
	public global::MiningQuarry.QuarryType staticType;

	// Token: 0x0400362A RID: 13866
	public bool isStatic;

	// Token: 0x0400362B RID: 13867
	public global::ResourceDepositManager.ResourceDeposit _linkedDeposit;

	// Token: 0x02000871 RID: 2161
	[Serializable]
	public enum QuarryType
	{
		// Token: 0x0400362D RID: 13869
		None,
		// Token: 0x0400362E RID: 13870
		Basic,
		// Token: 0x0400362F RID: 13871
		Sulfur,
		// Token: 0x04003630 RID: 13872
		HQM
	}

	// Token: 0x02000872 RID: 2162
	[Serializable]
	public class ChildPrefab
	{
		// Token: 0x060049DB RID: 18907 RVA: 0x001AF5F0 File Offset: 0x001AD7F0
		public void DoSpawn(global::MiningQuarry owner)
		{
			if (!this.prefabToSpawn.isValid)
			{
				return;
			}
			this.instance = global::GameManager.server.CreateEntity(this.prefabToSpawn.resourcePath, this.origin.transform.localPosition, this.origin.transform.localRotation, true);
			this.instance.SetParent(owner, false, false);
			this.instance.Spawn();
		}

		// Token: 0x04003631 RID: 13873
		public global::GameObjectRef prefabToSpawn;

		// Token: 0x04003632 RID: 13874
		public GameObject origin;

		// Token: 0x04003633 RID: 13875
		public global::BaseEntity instance;
	}
}
