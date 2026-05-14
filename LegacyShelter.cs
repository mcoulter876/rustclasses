using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000320 RID: 800
public class LegacyShelter : global::DecayEntity
{
	// Token: 0x170003A6 RID: 934
	// (get) Token: 0x06003336 RID: 13110 RVA: 0x0014A848 File Offset: 0x00148A48
	public static Dictionary<ulong, List<global::LegacyShelter>> SheltersPerPlayer
	{
		get
		{
			return global::LegacyShelter.sheltersPerPlayer;
		}
	}

	// Token: 0x06003337 RID: 13111 RVA: 0x0014A850 File Offset: 0x00148A50
	public static global::Planner.CanBuildResult? CanBuildShelter(global::BasePlayer player, global::Construction construction)
	{
		GameObject gameObject = global::GameManager.server.FindPrefab(construction.prefabID);
		if (((gameObject != null) ? gameObject.GetComponent<global::BaseEntity>() : null) is global::LegacyShelter)
		{
			int num = 1;
			List<global::LegacyShelter> list;
			if (global::LegacyShelter.sheltersPerPlayer.TryGetValue(player.userID, out list))
			{
				num = list.Count + 1;
				if (list.Count >= global::LegacyShelter.max_shelters)
				{
					return new global::Planner.CanBuildResult?(new global::Planner.CanBuildResult
					{
						Result = false,
						Phrase = global::LegacyShelter.shelterLimitReachedPhrase
					});
				}
			}
			return new global::Planner.CanBuildResult?(new global::Planner.CanBuildResult
			{
				Result = true,
				Phrase = global::LegacyShelter.shelterLimitPhrase,
				Arguments = new string[]
				{
					num.ToString(),
					global::LegacyShelter.max_shelters.ToString()
				}
			});
		}
		return null;
	}

	// Token: 0x06003338 RID: 13112 RVA: 0x0014A928 File Offset: 0x00148B28
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		List<global::LegacyShelter> list;
		if (global::LegacyShelter.sheltersPerPlayer.TryGetValue(this.shelterOwnerID, out list))
		{
			global::LegacyShelter.sheltersPerPlayer[this.shelterOwnerID].Remove(this);
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(this.shelterOwnerID);
			if (basePlayer != null)
			{
				basePlayer.SendRespawnOptions();
			}
		}
	}

	// Token: 0x06003339 RID: 13113 RVA: 0x0014A984 File Offset: 0x00148B84
	public static int GetShelterCount(ulong userId)
	{
		if (userId == 0UL)
		{
			return 0;
		}
		List<global::LegacyShelter> list;
		if (!global::LegacyShelter.sheltersPerPlayer.TryGetValue(userId, out list))
		{
			return 0;
		}
		return list.Count;
	}

	// Token: 0x0600333A RID: 13114 RVA: 0x0014A9B0 File Offset: 0x00148BB0
	private void AddToShelterList(ulong id)
	{
		if (!global::LegacyShelter.sheltersPerPlayer.ContainsKey(id))
		{
			global::LegacyShelter.sheltersPerPlayer.Add(id, new List<global::LegacyShelter>());
		}
		global::LegacyShelter legacyShelter;
		if (!this.IsShelterInList(global::LegacyShelter.sheltersPerPlayer[id], out legacyShelter))
		{
			global::LegacyShelter.sheltersPerPlayer[id].Add(this);
		}
	}

	// Token: 0x0600333B RID: 13115 RVA: 0x0014AA00 File Offset: 0x00148C00
	private bool IsShelterInList(List<global::LegacyShelter> shelters, out global::LegacyShelter thisShelter)
	{
		bool result = false;
		thisShelter = null;
		if (shelters.Count == 0)
		{
			return false;
		}
		if (thisShelter == null)
		{
			return false;
		}
		foreach (global::LegacyShelter legacyShelter in shelters)
		{
			if (legacyShelter.net.ID == this.net.ID)
			{
				result = true;
				thisShelter = legacyShelter;
				break;
			}
		}
		return result;
	}

	// Token: 0x0600333C RID: 13116 RVA: 0x0014AA88 File Offset: 0x00148C88
	public override global::EntityPrivilege GetEntityBuildingPrivilege()
	{
		return this.GetEntityPrivilege();
	}

	// Token: 0x0600333D RID: 13117 RVA: 0x0014AA90 File Offset: 0x00148C90
	public global::EntityPrivilege GetEntityPrivilege()
	{
		global::EntityPrivilege entityPrivilege = this.entityPrivilege.Get(base.isServer);
		if (entityPrivilege.IsValid())
		{
			return entityPrivilege;
		}
		return null;
	}

	// Token: 0x0600333E RID: 13118 RVA: 0x0014AABC File Offset: 0x00148CBC
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer && child.prefabID == this.includedDoorPrefab.GetEntity().prefabID && !Rust.Application.isLoadingSave)
		{
			this.Setup(child);
		}
		if (child.prefabID == this.smallPrivilegePrefab.GetEntity().prefabID)
		{
			global::EntityPrivilege entity = (global::EntityPrivilege)child;
			this.entityPrivilege.Set(entity);
		}
	}

	// Token: 0x0600333F RID: 13119 RVA: 0x0014AB2C File Offset: 0x00148D2C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.legacyShelter != null && base.isServer)
		{
			this.shelterOwnerID = info.msg.legacyShelter.ownerId;
			this.childDoorInstance = new global::EntityRef<global::LegacyShelterDoor>(info.msg.legacyShelter.doorID);
			this.lastInteractedWithDoor = info.msg.legacyShelter.timeSinceInteracted;
			this.AddToShelterList(this.shelterOwnerID);
			if (global::LegacyShelter.max_shelters == global::LegacyShelter.FpShelterDefault)
			{
				global::BasePlayer basePlayer = global::BasePlayer.FindByID(this.shelterOwnerID);
				if (basePlayer != null)
				{
					basePlayer.SendRespawnOptions();
				}
			}
		}
	}

	// Token: 0x06003340 RID: 13120 RVA: 0x0014ABD4 File Offset: 0x00148DD4
	public override void DecayTick()
	{
		base.DecayTick();
		float num = UnityEngine.Time.time - this.lastShelterDecayTick;
		this.lastShelterDecayTick = UnityEngine.Time.time;
		float num2 = num * ConVar.Decay.scale;
		this.lastInteractedWithDoor += num2;
		this.UpdateDoorHp();
	}

	// Token: 0x06003341 RID: 13121 RVA: 0x0014AC1C File Offset: 0x00148E1C
	public void HasInteracted()
	{
		this.lastInteractedWithDoor = 0f;
	}

	// Token: 0x06003342 RID: 13122 RVA: 0x0014AC2C File Offset: 0x00148E2C
	public void SetupDecay()
	{
		this.decayReference = global::PrefabAttribute.server.Find<global::Decay>(this.prefabID);
	}

	// Token: 0x06003343 RID: 13123 RVA: 0x0014AC44 File Offset: 0x00148E44
	public override float GetEntityDecayDuration()
	{
		if (this.lastInteractedWithDoor < 64800f)
		{
			return float.MaxValue;
		}
		if (this.decayReference == null)
		{
			this.SetupDecay();
		}
		if (this.decayReference != null)
		{
			return this.decayReference.GetDecayDuration(this);
		}
		return float.MaxValue;
	}

	// Token: 0x06003344 RID: 13124 RVA: 0x0014AC98 File Offset: 0x00148E98
	public global::LegacyShelterDoor GetChildDoor()
	{
		global::LegacyShelterDoor legacyShelterDoor = this.childDoorInstance.Get(base.isServer);
		if (legacyShelterDoor.IsValid())
		{
			return legacyShelterDoor;
		}
		return null;
	}

	// Token: 0x06003345 RID: 13125 RVA: 0x0014ACC4 File Offset: 0x00148EC4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.legacyShelter = Facepunch.Pool.Get<ProtoBuf.LegacyShelter>();
		info.msg.legacyShelter.doorID = this.childDoorInstance.uid;
		info.msg.legacyShelter.timeSinceInteracted = this.lastInteractedWithDoor;
		info.msg.legacyShelter.ownerId = this.shelterOwnerID;
	}

	// Token: 0x06003346 RID: 13126 RVA: 0x0014AD30 File Offset: 0x00148F30
	public override void OnPlaced(global::BasePlayer player)
	{
		List<global::LegacyShelter> list;
		if (global::LegacyShelter.sheltersPerPlayer.TryGetValue(player.userID, out list) && list.Count >= global::LegacyShelter.max_shelters)
		{
			list[0].Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
		this.shelterOwnerID = player.userID;
		this.AddToShelterList(this.shelterOwnerID);
		player.SendRespawnOptions();
	}

	// Token: 0x06003347 RID: 13127 RVA: 0x0014AD94 File Offset: 0x00148F94
	public override void Hurt(global::HitInfo info)
	{
		base.Hurt(info);
		global::LegacyShelterDoor childDoor = this.GetChildDoor();
		if (childDoor != null)
		{
			childDoor.ProtectedHurt(info);
		}
	}

	// Token: 0x06003348 RID: 13128 RVA: 0x0014ADC0 File Offset: 0x00148FC0
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		global::LegacyShelterDoor childDoor = this.GetChildDoor();
		if (childDoor != null && !childDoor.IsDead())
		{
			childDoor.Die(null);
		}
	}

	// Token: 0x06003349 RID: 13129 RVA: 0x0014ADF4 File Offset: 0x00148FF4
	public override void OnRepair()
	{
		base.OnRepair();
		this.UpdateDoorHp();
	}

	// Token: 0x0600334A RID: 13130 RVA: 0x0014AE04 File Offset: 0x00149004
	public override void OnRepairFinished(global::BasePlayer player)
	{
		base.OnRepairFinished(player);
		this.UpdateDoorHp();
	}

	// Token: 0x0600334B RID: 13131 RVA: 0x0014AE14 File Offset: 0x00149014
	public void ProtectedHurt(global::HitInfo info)
	{
		info.HitEntity = this;
		base.Hurt(info);
	}

	// Token: 0x0600334C RID: 13132 RVA: 0x0014AE24 File Offset: 0x00149024
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		global::LegacyShelterDoor childDoor = this.GetChildDoor();
		if (childDoor)
		{
			childDoor.SetupDoor(this);
			childDoor.SetMaxHealth(this.MaxHealth());
			this.UpdateDoorHp();
		}
		this.SetupDecay();
	}

	// Token: 0x0600334D RID: 13133 RVA: 0x0014AE68 File Offset: 0x00149068
	private void Setup(global::BaseEntity child)
	{
		global::LegacyShelterDoor legacyShelterDoor = (global::LegacyShelterDoor)child;
		this.childDoorInstance.Set(legacyShelterDoor);
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(this.shelterOwnerID);
		if (basePlayer != null)
		{
			base.GetComponentInChildren<global::EntityPrivilege>().AddPlayer(basePlayer);
		}
		legacyShelterDoor.SetupDoor(this);
		legacyShelterDoor.SetMaxHealth(this.MaxHealth());
		this.UpdateDoorHp();
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.includedLockPrefab.resourcePath, default(Vector3), default(Quaternion), true);
		baseEntity.SetParent(legacyShelterDoor, legacyShelterDoor.GetSlotAnchorName(global::BaseEntity.Slot.Lock), false, false);
		baseEntity.OwnerID = this.shelterOwnerID;
		baseEntity.OnDeployed(legacyShelterDoor, basePlayer, null);
		baseEntity.Spawn();
		global::BaseLock baseLock = (global::BaseLock)baseEntity;
		if (baseLock != null)
		{
			baseLock.CanRemove = false;
		}
		legacyShelterDoor.SetSlot(global::BaseEntity.Slot.Lock, baseEntity);
	}

	// Token: 0x0600334E RID: 13134 RVA: 0x0014AF38 File Offset: 0x00149138
	private void UpdateDoorHp()
	{
		global::LegacyShelterDoor childDoor = this.GetChildDoor();
		if (childDoor != null)
		{
			childDoor.SetHealth(base.health);
		}
	}

	// Token: 0x04001E29 RID: 7721
	public static readonly int FpShelterDefault = 1;

	// Token: 0x04001E2A RID: 7722
	[ReplicatedVar]
	public static int max_shelters = 1;

	// Token: 0x04001E2B RID: 7723
	private static Dictionary<ulong, List<global::LegacyShelter>> sheltersPerPlayer = new Dictionary<ulong, List<global::LegacyShelter>>();

	// Token: 0x04001E2C RID: 7724
	public static Translate.Phrase shelterLimitPhrase = new Translate.Phrase("shelter_limit_update", "You are now at {0}/{1} shelters");

	// Token: 0x04001E2D RID: 7725
	public static Translate.Phrase shelterLimitReachedPhrase = new Translate.Phrase("shelter_limit_reached", "You have reached your shelter limit!");

	// Token: 0x04001E2E RID: 7726
	[Header("Shelter References")]
	public global::GameObjectRef smallPrivilegePrefab;

	// Token: 0x04001E2F RID: 7727
	public global::GameObjectRef includedDoorPrefab;

	// Token: 0x04001E30 RID: 7728
	public global::GameObjectRef includedLockPrefab;

	// Token: 0x04001E31 RID: 7729
	public global::EntityRef<global::EntityPrivilege> entityPrivilege;

	// Token: 0x04001E32 RID: 7730
	private global::EntityRef<global::LegacyShelterDoor> childDoorInstance;

	// Token: 0x04001E33 RID: 7731
	private global::EntityRef<global::BaseLock> lockEntityInstance;

	// Token: 0x04001E34 RID: 7732
	private global::Decay decayReference;

	// Token: 0x04001E35 RID: 7733
	private float lastShelterDecayTick;

	// Token: 0x04001E36 RID: 7734
	public float lastInteractedWithDoor;

	// Token: 0x04001E37 RID: 7735
	private ulong shelterOwnerID;
}
