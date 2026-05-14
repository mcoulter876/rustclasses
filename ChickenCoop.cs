using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000181 RID: 385
public class ChickenCoop : global::StorageContainer
{
	// Token: 0x06001D3C RID: 7484 RVA: 0x000B12BC File Offset: 0x000AF4BC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ChickenCoop.OnRpcMessage", 0))
		{
			if (rpc == 3418655327U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestAnimalStats ");
				}
				using (TimeWarning.New("RequestAnimalStats", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3418655327U, "RequestAnimalStats", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3418655327U, "RequestAnimalStats", this, player, 3f))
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
							this.RequestAnimalStats(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RequestAnimalStats", true);
					}
				}
				return true;
			}
			if (rpc == 1409078750U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SubmitEggForHatching ");
				}
				using (TimeWarning.New("SubmitEggForHatching", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1409078750U, "SubmitEggForHatching", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SubmitEggForHatching(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SubmitEggForHatching", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170001BE RID: 446
	// (get) Token: 0x06001D3D RID: 7485 RVA: 0x000B15F4 File Offset: 0x000AF7F4
	private static global::ItemDefinition EggDef
	{
		get
		{
			if (global::ChickenCoop._eggDef == null)
			{
				global::ChickenCoop._eggDef = global::ItemManager.FindItemDefinition("egg");
			}
			return global::ChickenCoop._eggDef;
		}
	}

	// Token: 0x170001BF RID: 447
	// (get) Token: 0x06001D3E RID: 7486 RVA: 0x000B1618 File Offset: 0x000AF818
	public bool IsInSun
	{
		get
		{
			return this.currentSunValue > 0f;
		}
	}

	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x06001D3F RID: 7487 RVA: 0x000B1628 File Offset: 0x000AF828
	// (set) Token: 0x06001D40 RID: 7488 RVA: 0x000B1630 File Offset: 0x000AF830
	public bool IsOnTerrain { get; private set; }

	// Token: 0x06001D41 RID: 7489 RVA: 0x000B163C File Offset: 0x000AF83C
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRepeating(new Action(this.ScheduleWorkQueue), UnityEngine.Random.Range(0f, this.SunCheckRate), this.SunCheckRate);
		RaycastHit raycastHit;
		if (global::GamePhysics.Trace(new Ray(base.transform.position + base.transform.up, -base.transform.up), 0f, out raycastHit, 1.1f, 10485760, QueryTriggerInteraction.UseGlobal, null))
		{
			this.IsOnTerrain = raycastHit.collider.IsOnLayer(Rust.Layer.Terrain);
			this.UpdateMovementPlane();
		}
		if (this.reservedSlotCallback == null)
		{
			this.reservedSlotCallback = new Func<global::Item, int, bool>(this.SlotIsReserved);
		}
		base.inventory.slotIsReserved = this.reservedSlotCallback;
	}

	// Token: 0x06001D42 RID: 7490 RVA: 0x000B1708 File Offset: 0x000AF908
	public void UpdateMovementPlane()
	{
		if (!this.IsOnTerrain)
		{
			this.MovementPlane = new Plane(base.transform.up, base.transform.position);
		}
	}

	// Token: 0x06001D43 RID: 7491 RVA: 0x000B1734 File Offset: 0x000AF934
	public void SpawnFoodProduction(global::ItemDefinition def, int count)
	{
		try
		{
			base.inventory.slotIsReserved = null;
			global::Item item = global::ItemManager.Create(def, 1, 0UL, true);
			if (!item.MoveToContainer(base.inventory, 3, true, false, null, true))
			{
				item.Remove(0f);
			}
		}
		finally
		{
			base.inventory.slotIsReserved = this.reservedSlotCallback;
		}
	}

	// Token: 0x06001D44 RID: 7492 RVA: 0x000B179C File Offset: 0x000AF99C
	private bool SlotIsReserved(global::Item item, int slot)
	{
		return slot == 3;
	}

	// Token: 0x06001D45 RID: 7493 RVA: 0x000B17A8 File Offset: 0x000AF9A8
	private void ScheduleWorkQueue()
	{
		global::ChickenCoop.CoopWorkQueue.Add(this);
	}

	// Token: 0x06001D46 RID: 7494 RVA: 0x000B17B8 File Offset: 0x000AF9B8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void SubmitEggForHatching(global::BaseEntity.RPCMessage msg)
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved3) || base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			return;
		}
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null)
		{
			return;
		}
		if (slot.info != global::ChickenCoop.EggDef)
		{
			return;
		}
		if (msg.player.inventory.loot.entitySource != this)
		{
			return;
		}
		slot.UseItem(1);
		this.Animals.Add(new global::ChickenCoop.AnimalStatus
		{
			TimeUntilHatch = this.ChickenHatchTimeMinutes * 60f
		});
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, this.Animals.Count >= this.MaxChickens, false, true);
		if (!base.IsInvoking(new Action(this.CheckEggHatchState)))
		{
			base.InvokeRepeating(new Action(this.CheckEggHatchState), 10f, 10f);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x170001C1 RID: 449
	// (get) Token: 0x06001D47 RID: 7495 RVA: 0x000B18C0 File Offset: 0x000AFAC0
	public global::Item CurrentFoodItem
	{
		get
		{
			global::ItemContainer inventory = base.inventory;
			if (inventory == null)
			{
				return null;
			}
			return inventory.GetSlot(1);
		}
	}

	// Token: 0x170001C2 RID: 450
	// (get) Token: 0x06001D48 RID: 7496 RVA: 0x000B18D4 File Offset: 0x000AFAD4
	public global::Item CurrentWaterItem
	{
		get
		{
			global::ItemContainer inventory = base.inventory;
			if (inventory == null)
			{
				return null;
			}
			return inventory.GetSlot(2);
		}
	}

	// Token: 0x06001D49 RID: 7497 RVA: 0x000B18E8 File Offset: 0x000AFAE8
	private void CheckEggHatchState()
	{
		bool flag = false;
		for (int i = 0; i < this.Animals.Count; i++)
		{
			global::ChickenCoop.AnimalStatus animalStatus = this.Animals[i];
			if (!animalStatus.SpawnedAnimal.IsSet && animalStatus.TimeUntilHatch <= 0f)
			{
				global::FarmableAnimal farmableAnimal = this.SpawnChicken(i);
				animalStatus.SpawnedAnimal.Set(farmableAnimal);
				flag = true;
				this.Animals[i] = animalStatus;
				if (this.hatchEffect != null && this.hatchEffect.isValid)
				{
					global::Effect.server.Run(this.hatchEffect.resourcePath, farmableAnimal.transform.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
				}
			}
		}
		if (flag)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
			base.CancelInvoke(new Action(this.CheckEggHatchState));
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06001D4A RID: 7498 RVA: 0x000B19D0 File Offset: 0x000AFBD0
	private global::FarmableAnimal SpawnChicken(int index)
	{
		global::FarmableAnimal farmableAnimal = base.gameManager.CreateEntity(this.ChickenPrefab.resourcePath, base.transform.TransformPoint(this.GetRandomMovePoint()), Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f), true) as global::FarmableAnimal;
		farmableAnimal.SetParent(this, true, false);
		string text = RandomUsernames.Get(UnityEngine.Random.Range(0, 1000));
		text = text[0].ToString().ToUpper() + text.Substring(1);
		farmableAnimal.ApplyStartingStats(text);
		farmableAnimal.Spawn();
		return farmableAnimal;
	}

	// Token: 0x06001D4B RID: 7499 RVA: 0x000B1A70 File Offset: 0x000AFC70
	public Vector3 GetRandomMovePoint()
	{
		if (ConVar.Server.farmChickenLocalAvoidance)
		{
			int num = 10;
			for (int i = 0; i < num; i++)
			{
				Vector3 vector = base.transform.InverseTransformPoint(this.SpawnPoints[UnityEngine.Random.Range(0, this.SpawnPoints.Length)].position);
				if (this.IsLocationClear(vector, 0.25f, null))
				{
					return vector;
				}
			}
		}
		return base.transform.InverseTransformPoint(this.SpawnPoints[UnityEngine.Random.Range(0, this.SpawnPoints.Length)].position);
	}

	// Token: 0x06001D4C RID: 7500 RVA: 0x000B1AF0 File Offset: 0x000AFCF0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.chickenCoop = Facepunch.Pool.Get<ProtoBuf.ChickenCoop>();
		info.msg.chickenCoop.chickens = Facepunch.Pool.Get<List<ChickenStatus>>();
		foreach (global::ChickenCoop.AnimalStatus animalStatus in this.Animals)
		{
			ChickenStatus chickenStatus = Facepunch.Pool.Get<ChickenStatus>();
			animalStatus.CopyTo(chickenStatus);
			info.msg.chickenCoop.chickens.Add(chickenStatus);
		}
	}

	// Token: 0x06001D4D RID: 7501 RVA: 0x000B1B8C File Offset: 0x000AFD8C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1) && !base.IsInvoking(new Action(this.CheckEggHatchState)))
		{
			base.InvokeRepeating(new Action(this.CheckEggHatchState), 10f, 10f);
		}
	}

	// Token: 0x06001D4E RID: 7502 RVA: 0x000B1BDC File Offset: 0x000AFDDC
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		if (targetSlot == 0 && item.info != global::ChickenCoop.EggDef)
		{
			return false;
		}
		if (targetSlot == 1 && !this.IsValidFoodItem(item))
		{
			return false;
		}
		if (targetSlot == 2)
		{
			return item.info.shortname == "water";
		}
		return (targetSlot != 3 || !(item.info != global::ChickenCoop.EggDef)) && base.ItemFilter(item, targetSlot);
	}

	// Token: 0x06001D4F RID: 7503 RVA: 0x000B1C4C File Offset: 0x000AFE4C
	private void QueuedWorkJob()
	{
		if (this.Animals.Count == 0)
		{
			return;
		}
		this.UpdateSunValue();
	}

	// Token: 0x06001D50 RID: 7504 RVA: 0x000B1C64 File Offset: 0x000AFE64
	private void UpdateSunValue()
	{
		if (TOD_Sky.Instance.IsNight)
		{
			this.currentSunValue = 0f;
			return;
		}
		Vector3 sunDirection = TOD_Sky.Instance.SunDirection;
		float value = Vector3.Dot(this.SunSampler.forward, sunDirection);
		this.currentSunValue = Mathf.InverseLerp(0.1f, 0.6f, value);
		if (this.currentSunValue > 0f && !base.CanSee(this.SunSampler.position, this.SunSampler.position + sunDirection * 100f))
		{
			this.currentSunValue = 0f;
		}
	}

	// Token: 0x06001D51 RID: 7505 RVA: 0x000B1D04 File Offset: 0x000AFF04
	public void DebugFillCoop()
	{
		while (this.Animals.Count < this.MaxChickens)
		{
			global::ChickenCoop.AnimalStatus item = default(global::ChickenCoop.AnimalStatus);
			global::FarmableAnimal entity = this.SpawnChicken(this.Animals.Count);
			item.SpawnedAnimal.Set(entity);
			this.Animals.Add(item);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
	}

	// Token: 0x06001D52 RID: 7506 RVA: 0x000B1D68 File Offset: 0x000AFF68
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	private void RequestAnimalStats(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		using (ChickenCoopStatusUpdate chickenCoopStatusUpdate = Facepunch.Pool.Get<ChickenCoopStatusUpdate>())
		{
			chickenCoopStatusUpdate.animals = Facepunch.Pool.Get<List<FarmableAnimalStatus>>();
			foreach (global::ChickenCoop.AnimalStatus animalStatus in this.Animals)
			{
				FarmableAnimalStatus farmableAnimalStatus = Facepunch.Pool.Get<FarmableAnimalStatus>();
				farmableAnimalStatus.data = Facepunch.Pool.Get<ProtoBuf.FarmableAnimal>();
				global::EntityRef<global::FarmableAnimal> spawnedAnimal = animalStatus.SpawnedAnimal;
				if (spawnedAnimal.Get(true) != null)
				{
					spawnedAnimal = animalStatus.SpawnedAnimal;
					spawnedAnimal.Get(true).SaveToData(farmableAnimalStatus.data);
					FarmableAnimalStatus farmableAnimalStatus2 = farmableAnimalStatus;
					spawnedAnimal = animalStatus.SpawnedAnimal;
					farmableAnimalStatus2.animal = spawnedAnimal.uid;
					chickenCoopStatusUpdate.animals.Add(farmableAnimalStatus);
				}
			}
			base.ClientRPC(global::RpcTarget.Player("OnReceivedChickenStats", player), chickenCoopStatusUpdate);
		}
	}

	// Token: 0x06001D53 RID: 7507 RVA: 0x000B1E60 File Offset: 0x000B0060
	public void OnAnimalDied(global::FarmableAnimal animal)
	{
		for (int i = 0; i < this.Animals.Count; i++)
		{
			if (this.Animals[i].SpawnedAnimal.uid == animal.net.ID)
			{
				this.Animals.RemoveAt(i);
				break;
			}
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved3, this.Animals.Count >= this.MaxChickens, false, false);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001D54 RID: 7508 RVA: 0x000B1EE8 File Offset: 0x000B00E8
	public override void DropItems(global::BaseEntity initiator = null)
	{
		global::Item slot = base.inventory.GetSlot(2);
		if (slot != null)
		{
			slot.Remove(0f);
		}
		base.DropItems(initiator);
	}

	// Token: 0x06001D55 RID: 7509 RVA: 0x000B1F18 File Offset: 0x000B0118
	public bool IsLocationClear(Vector3 pos, float radius, global::FarmableAnimal ignoreAnimal = null)
	{
		foreach (global::ChickenCoop.AnimalStatus animalStatus in this.Animals)
		{
			global::EntityRef<global::FarmableAnimal> spawnedAnimal = animalStatus.SpawnedAnimal;
			global::FarmableAnimal farmableAnimal = spawnedAnimal.Get(true);
			if (farmableAnimal != null && farmableAnimal != ignoreAnimal && (farmableAnimal.transform.localPosition - pos).sqrMagnitude < radius * radius)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001D56 RID: 7510 RVA: 0x000B1FB0 File Offset: 0x000B01B0
	private bool IsValidFoodItem(global::Item item)
	{
		global::ItemModConsumable itemModConsumable;
		return item != null && item.info.TryGetComponent<global::ItemModConsumable>(out itemModConsumable) && itemModConsumable.chickenCoopFood;
	}

	// Token: 0x06001D57 RID: 7511 RVA: 0x000B1FD8 File Offset: 0x000B01D8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.Animals.Clear();
		if (info.msg.chickenCoop != null && info.msg.chickenCoop.chickens != null)
		{
			foreach (ChickenStatus status in info.msg.chickenCoop.chickens)
			{
				global::ChickenCoop.AnimalStatus item = default(global::ChickenCoop.AnimalStatus);
				item.CopyFrom(status);
				this.Animals.Add(item);
			}
		}
	}

	// Token: 0x06001D58 RID: 7512 RVA: 0x000B207C File Offset: 0x000B027C
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (this.Animals.Count != 0)
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemMustBeEmpty, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x04000D68 RID: 3432
	public Transform[] SpawnPoints;

	// Token: 0x04000D69 RID: 3433
	public global::GameObjectRef ChickenPrefab;

	// Token: 0x04000D6A RID: 3434
	public int MaxChickens = 4;

	// Token: 0x04000D6B RID: 3435
	public float ChickenHatchTimeMinutes = 30f;

	// Token: 0x04000D6C RID: 3436
	public float SunCheckRate = 10f;

	// Token: 0x04000D6D RID: 3437
	public Transform SunSampler;

	// Token: 0x04000D6E RID: 3438
	public List<global::ChickenCoop.AnimalStatus> Animals = new List<global::ChickenCoop.AnimalStatus>();

	// Token: 0x04000D6F RID: 3439
	public const global::BaseEntity.Flags Hatching = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04000D70 RID: 3440
	public const global::BaseEntity.Flags Full = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04000D71 RID: 3441
	public const int EggInsertSlot = 0;

	// Token: 0x04000D72 RID: 3442
	public const int FoodSlot = 1;

	// Token: 0x04000D73 RID: 3443
	public const int WaterSlot = 2;

	// Token: 0x04000D74 RID: 3444
	public const int FoodProductionSlot = 3;

	// Token: 0x04000D75 RID: 3445
	public global::GameObjectRef hatchEffect;

	// Token: 0x04000D76 RID: 3446
	private static global::ItemDefinition _eggDef;

	// Token: 0x04000D77 RID: 3447
	private float currentSunValue;

	// Token: 0x04000D79 RID: 3449
	public Plane MovementPlane;

	// Token: 0x04000D7A RID: 3450
	private Func<global::Item, int, bool> reservedSlotCallback;

	// Token: 0x04000D7B RID: 3451
	public static global::ChickenCoop.ChickenCoopWorkQueue CoopWorkQueue = new global::ChickenCoop.ChickenCoopWorkQueue();

	// Token: 0x02000182 RID: 386
	public struct AnimalStatus
	{
		// Token: 0x06001D5B RID: 7515 RVA: 0x000B20F0 File Offset: 0x000B02F0
		public void CopyTo(ChickenStatus status)
		{
			status.spawnedChicken = this.SpawnedAnimal.uid;
			status.timeUntilHatch = this.TimeUntilHatch;
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x000B2114 File Offset: 0x000B0314
		public void CopyFrom(ChickenStatus status)
		{
			this.SpawnedAnimal.uid = status.spawnedChicken;
			this.TimeUntilHatch = status.timeUntilHatch;
		}

		// Token: 0x04000D7C RID: 3452
		public global::EntityRef<global::FarmableAnimal> SpawnedAnimal;

		// Token: 0x04000D7D RID: 3453
		public TimeUntil TimeUntilHatch;
	}

	// Token: 0x02000183 RID: 387
	public class ChickenCoopWorkQueue : ObjectWorkQueue<global::ChickenCoop>
	{
		// Token: 0x06001D5D RID: 7517 RVA: 0x000B2138 File Offset: 0x000B0338
		protected override void RunJob(global::ChickenCoop entity)
		{
			entity.QueuedWorkJob();
		}
	}
}
