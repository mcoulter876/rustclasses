using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001E1 RID: 481
public class FarmableAnimal : global::BaseCombatEntity
{
	// Token: 0x0600211D RID: 8477 RVA: 0x000CD894 File Offset: 0x000CBA94
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("FarmableAnimal.OnRpcMessage", 0))
		{
			if (rpc == 3115049114U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestNameChange ");
				}
				using (TimeWarning.New("RequestNameChange", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3115049114U, "RequestNameChange", this, player, 3f, true))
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
							this.RequestNameChange(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RequestNameChange", true);
					}
				}
				return true;
			}
			if (rpc == 2457655601U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerPetChicken ");
				}
				using (TimeWarning.New("ServerPetChicken", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2457655601U, "ServerPetChicken", this, player, 3f))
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
							this.ServerPetChicken(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in ServerPetChicken", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x0600211E RID: 8478 RVA: 0x000CDBB0 File Offset: 0x000CBDB0
	// (set) Token: 0x0600211F RID: 8479 RVA: 0x000CDBB8 File Offset: 0x000CBDB8
	public float AnimalHunger { get; private set; } = 100f;

	// Token: 0x17000202 RID: 514
	// (get) Token: 0x06002120 RID: 8480 RVA: 0x000CDBC4 File Offset: 0x000CBDC4
	// (set) Token: 0x06002121 RID: 8481 RVA: 0x000CDBCC File Offset: 0x000CBDCC
	public float AnimalThirst { get; private set; } = 100f;

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x06002122 RID: 8482 RVA: 0x000CDBD8 File Offset: 0x000CBDD8
	// (set) Token: 0x06002123 RID: 8483 RVA: 0x000CDBE0 File Offset: 0x000CBDE0
	public float AnimalLove { get; private set; } = 100f;

	// Token: 0x17000204 RID: 516
	// (get) Token: 0x06002124 RID: 8484 RVA: 0x000CDBEC File Offset: 0x000CBDEC
	// (set) Token: 0x06002125 RID: 8485 RVA: 0x000CDBF4 File Offset: 0x000CBDF4
	public float AnimalSunlight { get; private set; } = 100f;

	// Token: 0x17000205 RID: 517
	// (get) Token: 0x06002126 RID: 8486 RVA: 0x000CDC00 File Offset: 0x000CBE00
	// (set) Token: 0x06002127 RID: 8487 RVA: 0x000CDC08 File Offset: 0x000CBE08
	public string AnimalName { get; private set; } = string.Empty;

	// Token: 0x17000206 RID: 518
	// (get) Token: 0x06002128 RID: 8488 RVA: 0x000CDC14 File Offset: 0x000CBE14
	public float HappinessNormalised
	{
		get
		{
			return (this.AnimalHunger + this.AnimalThirst + this.AnimalLove + this.AnimalSunlight) / 4f / 100f;
		}
	}

	// Token: 0x17000207 RID: 519
	// (get) Token: 0x06002129 RID: 8489 RVA: 0x000CDC40 File Offset: 0x000CBE40
	private global::ChickenCoop ParentCoop
	{
		get
		{
			return this.parentEntity.Get(base.isServer) as global::ChickenCoop;
		}
	}

	// Token: 0x0600212A RID: 8490 RVA: 0x000CDC58 File Offset: 0x000CBE58
	public override void ServerInit()
	{
		base.ServerInit();
		this.moveToNewLocationAction = new Action(this.MoveToNewLocation);
		base.Invoke(this.moveToNewLocationAction, UnityEngine.Random.Range(this.RepositionMinTime, this.RepositionMaxTime));
		base.transform.localPosition = this.SnapMovementPos(base.transform.localPosition);
		this.lastHappinessTick = 0f;
		this.nextEggProduction = UnityEngine.Random.Range(this.MinimumMinutesBetweenProduction, this.MaximumMinutesBetweenProduction) * 60f;
		base.InvokeRepeating(new Action(this.QueueHappinessTick), 10f, 1f);
	}

	// Token: 0x0600212B RID: 8491 RVA: 0x000CDD04 File Offset: 0x000CBF04
	private void QueueHappinessTick()
	{
		global::FarmableAnimal.NeedsWorkQueue.Add(this);
	}

	// Token: 0x0600212C RID: 8492 RVA: 0x000CDD14 File Offset: 0x000CBF14
	private float ConvertDecayRateToSecondMultiplier(float rate)
	{
		return rate / 60f / 60f;
	}

	// Token: 0x0600212D RID: 8493 RVA: 0x000CDD24 File Offset: 0x000CBF24
	private void TickHappiness()
	{
		float num = this.lastHappinessTick;
		this.lastHappinessTick = 0f;
		this.AnimalHunger = Mathf.Clamp(this.AnimalHunger - num * this.ConvertDecayRateToSecondMultiplier(this.HungerDecayRate), 0f, 100f);
		this.AnimalThirst = Mathf.Clamp(this.AnimalThirst - num * this.ConvertDecayRateToSecondMultiplier(this.ThirstDecayRate), 0f, 100f);
		this.AnimalLove = Mathf.Clamp(this.AnimalLove - num * this.ConvertDecayRateToSecondMultiplier(this.LoveDecayRate), 0f, 100f);
		if (this.ParentCoop != null && this.ParentCoop.IsInSun)
		{
			this.AnimalSunlight = Mathf.Clamp(this.AnimalSunlight + num * this.ConvertDecayRateToSecondMultiplier(this.SunlightIncreaseRate), 0f, 100f);
		}
		else
		{
			this.AnimalSunlight = Mathf.Clamp(this.AnimalSunlight - num * this.ConvertDecayRateToSecondMultiplier(this.SunlightDecayRate), 0f, 100f);
		}
		if (TOD_Sky.Instance.IsNight && !base.HasFlag(global::BaseEntity.Flags.Reserved2))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
		}
		else if (!TOD_Sky.Instance.IsNight)
		{
			if (base.HasFlag(global::BaseEntity.Flags.Reserved3))
			{
				this.wokenUp = 0f;
			}
			base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		}
		if (this.lastEat > this.MinimumTimeBetweenEating && this.AnimalHunger / 100f <= 1f - this.AmountPerFood * 0.2f)
		{
			this.lastEat = 0f;
			if (this.ParentCoop != null)
			{
				global::Item currentFoodItem = this.ParentCoop.CurrentFoodItem;
				if (currentFoodItem != null)
				{
					currentFoodItem.UseItem(1);
					this.AnimalHunger = Mathf.Clamp(this.AnimalHunger + this.AmountPerFood * 100f, 0f, 100f);
				}
			}
		}
		if (this.lastDrink > this.MinimumTimeBetweenDrinking && this.AnimalThirst / 100f <= 1f - this.AmountPerDrink * 0.5f)
		{
			this.lastDrink = 0f;
			if (this.ParentCoop != null)
			{
				global::Item currentWaterItem = this.ParentCoop.CurrentWaterItem;
				if (currentWaterItem != null)
				{
					currentWaterItem.UseItem(1);
					this.AnimalThirst = Mathf.Clamp(this.AnimalThirst + this.AmountPerDrink * 100f, 0f, 100f);
				}
			}
		}
		if (this.nextEggProduction < 0f && this.ItemToCreate != null)
		{
			this.nextEggProduction = UnityEngine.Random.Range(this.MinimumMinutesBetweenProduction, this.MaximumMinutesBetweenProduction) * 60f;
			if (base.healthFraction > 0.75f)
			{
				float num2 = Mathx.RemapValClamped(this.HappinessNormalised, 0.75f, 1f, 0f, 1f);
				if (UnityEngine.Random.Range(0f, 1f) < num2 && this.ParentCoop != null)
				{
					this.ParentCoop.SpawnFoodProduction(this.ItemToCreate, 1);
				}
			}
		}
		if (this.nextHealthCheck <= 0f)
		{
			this.nextHealthCheck = this.HealthChangeRate;
			if (this.HappinessNormalised < 0.5f)
			{
				float num3 = 1f - Mathx.RemapValClamped(this.HappinessNormalised, 0f, 0.5f, 0f, 1f);
				float amount = this.HealthChangeScale * num3;
				base.Hurt(amount);
				return;
			}
			float num4 = Mathx.RemapValClamped(this.HappinessNormalised, 0.5f, 1f, 0f, 1f);
			float amount2 = this.HealthChangeScale * num4;
			this.Heal(amount2);
		}
	}

	// Token: 0x0600212E RID: 8494 RVA: 0x000CE108 File Offset: 0x000CC308
	private void MoveToNewLocation()
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved3) || this.wokenUp <= 2f)
		{
			base.Invoke(this.moveToNewLocationAction, UnityEngine.Random.Range(this.RepositionMinTime, this.RepositionMaxTime));
			return;
		}
		global::ChickenCoop parentCoop = this.ParentCoop;
		if (parentCoop != null)
		{
			Vector3 randomMovePoint = parentCoop.GetRandomMovePoint();
			this.currentMoveTarget = randomMovePoint;
			if (this.moveChickenAction == null)
			{
				this.moveChickenAction = new Action(this.MoveChicken);
			}
			base.InvokeRepeating(this.moveChickenAction, 0f, 0f);
		}
	}

	// Token: 0x0600212F RID: 8495 RVA: 0x000CE1A0 File Offset: 0x000CC3A0
	private void MoveChicken()
	{
		Vector3 vector = base.transform.localPosition;
		Quaternion localRotation = base.transform.localRotation;
		vector = this.SnapMovementPos(Vector3.MoveTowards(vector, this.currentMoveTarget, this.AnimalMoveSpeed * UnityEngine.Time.deltaTime));
		if (this.ParentCoop != null && !this.ParentCoop.IsLocationClear(vector, 0.25f, this))
		{
			this.StopMoving();
			return;
		}
		if (Vector3.Distance(this.currentMoveTarget, vector) > 0.3f)
		{
			localRotation = Quaternion.LookRotation((this.currentMoveTarget.WithY(vector.y) - vector).normalized);
		}
		base.transform.SetLocalPositionAndRotation(vector, localRotation);
		if (Vector3.Distance(vector, this.currentMoveTarget.WithY(vector.y)) < 0.1f)
		{
			this.StopMoving();
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
	}

	// Token: 0x06002130 RID: 8496 RVA: 0x000CE288 File Offset: 0x000CC488
	private void StopMoving()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		base.CancelInvoke(this.moveChickenAction);
		base.CancelInvoke(this.moveToNewLocationAction);
		base.Invoke(this.moveToNewLocationAction, UnityEngine.Random.Range(this.RepositionMinTime, this.RepositionMaxTime));
	}

	// Token: 0x06002131 RID: 8497 RVA: 0x000CE2D8 File Offset: 0x000CC4D8
	private Vector3 SnapMovementPos(Vector3 desiredPos)
	{
		if (this.ParentCoop == null)
		{
			return desiredPos;
		}
		desiredPos = this.ParentCoop.transform.TransformPoint(desiredPos);
		if (this.ParentCoop != null)
		{
			if (this.ParentCoop.IsOnTerrain)
			{
				desiredPos = desiredPos.WithY(global::TerrainMeta.HeightMap.GetHeight(desiredPos));
			}
			else
			{
				this.ParentCoop.UpdateMovementPlane();
				desiredPos.y = this.ParentCoop.MovementPlane.ClosestPointOnPlane(desiredPos).y;
			}
		}
		return this.ParentCoop.transform.InverseTransformPoint(desiredPos);
	}

	// Token: 0x06002132 RID: 8498 RVA: 0x000CE374 File Offset: 0x000CC574
	public void ApplyStartingStats(string defaultName)
	{
		this.AnimalName = defaultName;
		this.AnimalHunger = UnityEngine.Random.Range(20f, 40f);
		this.AnimalThirst = UnityEngine.Random.Range(20f, 40f);
		this.AnimalLove = UnityEngine.Random.Range(20f, 40f);
		this.AnimalSunlight = UnityEngine.Random.Range(20f, 40f);
	}

	// Token: 0x06002133 RID: 8499 RVA: 0x000CE3DC File Offset: 0x000CC5DC
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void ServerPetChicken(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanPetChicken(msg.player))
		{
			return;
		}
		this.AnimalLove = Mathf.Clamp(this.AnimalLove + 15f, 0f, 100f);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		base.Invoke(new Action(this.ClearPettedFlag), 5f);
		this.StopMoving();
		base.ClientRPC(global::RpcTarget.NetworkGroup("OnPetted"));
		base.transform.rotation = Quaternion.LookRotation((msg.player.transform.position.WithY(base.transform.position.y) - base.transform.position).normalized, base.transform.up);
		if (this.PettingGesture != null && msg.player != null)
		{
			msg.player.Server_StartGesture(this.PettingGesture, global::BasePlayer.GestureStartSource.ServerAction, true);
		}
	}

	// Token: 0x06002134 RID: 8500 RVA: 0x000CE4DC File Offset: 0x000CC6DC
	private void ClearPettedFlag()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x06002135 RID: 8501 RVA: 0x000CE4EC File Offset: 0x000CC6EC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.farmableAnimal = Facepunch.Pool.Get<ProtoBuf.FarmableAnimal>();
		this.SaveToData(info.msg.farmableAnimal);
	}

	// Token: 0x06002136 RID: 8502 RVA: 0x000CE518 File Offset: 0x000CC718
	public void SaveToData(ProtoBuf.FarmableAnimal data)
	{
		data.hunger = this.AnimalHunger;
		data.thirst = this.AnimalThirst;
		data.love = this.AnimalLove;
		data.sunlight = this.AnimalSunlight;
		data.animalName = this.AnimalName;
	}

	// Token: 0x06002137 RID: 8503 RVA: 0x000CE558 File Offset: 0x000CC758
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f, CheckParent = true)]
	private void RequestNameChange(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanBuild(true, 1f))
		{
			return;
		}
		string text = msg.read.String(12, false);
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		this.AnimalName = text;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002138 RID: 8504 RVA: 0x000CE5A0 File Offset: 0x000CC7A0
	public override void OnDied(global::HitInfo info)
	{
		if (this.ParentCoop != null)
		{
			this.ParentCoop.OnAnimalDied(this);
		}
		global::BaseCorpse baseCorpse = base.DropCorpse(this.CorpsePrefab.resourcePath, (global::BasePlayer.PlayerFlags)0, null);
		if (baseCorpse)
		{
			baseCorpse.Spawn();
			baseCorpse.TakeChildren(this);
		}
		base.OnDied(info);
	}

	// Token: 0x06002139 RID: 8505 RVA: 0x000CE5F8 File Offset: 0x000CC7F8
	public override void AdminKill()
	{
		if (this.ParentCoop != null)
		{
			this.ParentCoop.OnAnimalDied(this);
		}
		base.AdminKill();
	}

	// Token: 0x0600213A RID: 8506 RVA: 0x000CE61C File Offset: 0x000CC81C
	[ServerVar(Help = "Simulates the provided number of hours on all farm animals within 10m")]
	public static void SimHours(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		int @int = arg.GetInt(0, 0);
		using (PooledList<global::FarmableAnimal> pooledList = Facepunch.Pool.Get<PooledList<global::FarmableAnimal>>())
		{
			global::Vis.Entities<global::FarmableAnimal>(basePlayer.transform.position, 10f, pooledList, 2048, QueryTriggerInteraction.Collide);
			foreach (global::FarmableAnimal farmableAnimal in pooledList)
			{
				if (farmableAnimal.isServer)
				{
					global::FarmableAnimal farmableAnimal2 = farmableAnimal;
					farmableAnimal2.lastHappinessTick += (float)@int * 60f * 60f;
					farmableAnimal.TickHappiness();
					farmableAnimal.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
			}
		}
	}

	// Token: 0x0600213B RID: 8507 RVA: 0x000CE6EC File Offset: 0x000CC8EC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.farmableAnimal != null)
		{
			this.LoadFromData(info.msg.farmableAnimal);
		}
		if (base.isServer)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		}
	}

	// Token: 0x0600213C RID: 8508 RVA: 0x000CE72C File Offset: 0x000CC92C
	public void LoadFromData(ProtoBuf.FarmableAnimal data)
	{
		this.AnimalHunger = data.hunger;
		this.AnimalThirst = data.thirst;
		this.AnimalLove = data.love;
		this.AnimalSunlight = data.sunlight;
		this.AnimalName = data.animalName;
	}

	// Token: 0x0600213D RID: 8509 RVA: 0x000CE76C File Offset: 0x000CC96C
	private bool CanPetChicken(global::BasePlayer bp)
	{
		return !base.HasFlag(global::BaseEntity.Flags.Reserved1) && !base.HasFlag(global::BaseEntity.Flags.Reserved3) && bp != null && !bp.isMounted && !bp.modelState.blocking && !bp.InGesture;
	}

	// Token: 0x0600213E RID: 8510 RVA: 0x000CE7BC File Offset: 0x000CC9BC
	public global::ChickenCoop.AnimalStatus GetStatus()
	{
		if (this.ParentCoop != null)
		{
			foreach (global::ChickenCoop.AnimalStatus animalStatus in this.ParentCoop.Animals)
			{
				global::EntityRef<global::FarmableAnimal> spawnedAnimal = animalStatus.SpawnedAnimal;
				if (spawnedAnimal.uid == this.net.ID)
				{
					return animalStatus;
				}
			}
		}
		return default(global::ChickenCoop.AnimalStatus);
	}

	// Token: 0x0400109E RID: 4254
	[Header("Client")]
	public Animator AnimalAnimator;

	// Token: 0x0400109F RID: 4255
	public Renderer[] AllRenderers;

	// Token: 0x040010A0 RID: 4256
	public Gradient RendererColourGradient;

	// Token: 0x040010A1 RID: 4257
	public global::GameObjectRef CorpsePrefab;

	// Token: 0x040010A2 RID: 4258
	public global::GestureConfig PettingGesture;

	// Token: 0x040010A3 RID: 4259
	[Header("Movements")]
	public float RepositionMinTime = 10f;

	// Token: 0x040010A4 RID: 4260
	public float RepositionMaxTime = 30f;

	// Token: 0x040010A5 RID: 4261
	public float AnimalMoveSpeed = 0.75f;

	// Token: 0x040010A6 RID: 4262
	[Header("Needs")]
	public float HungerDecayRate = 0.5f;

	// Token: 0x040010A7 RID: 4263
	public float ThirstDecayRate = 0.1f;

	// Token: 0x040010A8 RID: 4264
	public float LoveDecayRate = 0.1f;

	// Token: 0x040010A9 RID: 4265
	public float SunlightDecayRate = 0.05f;

	// Token: 0x040010AA RID: 4266
	public float SunlightIncreaseRate = 0.05f;

	// Token: 0x040010AB RID: 4267
	[Header("Eating")]
	public float MinimumTimeBetweenEating = 30f;

	// Token: 0x040010AC RID: 4268
	[Range(0f, 1f)]
	public float AmountPerFood = 0.4f;

	// Token: 0x040010AD RID: 4269
	[Header("Drinking")]
	public float MinimumTimeBetweenDrinking = 10f;

	// Token: 0x040010AE RID: 4270
	[Range(0f, 1f)]
	public float AmountPerDrink = 0.1f;

	// Token: 0x040010AF RID: 4271
	[Header("Health")]
	public float HealthChangeRate = 10f;

	// Token: 0x040010B0 RID: 4272
	public float HealthChangeScale = 1f;

	// Token: 0x040010B1 RID: 4273
	[Header("Egg Production")]
	public float MinimumMinutesBetweenProduction = 10f;

	// Token: 0x040010B2 RID: 4274
	public float MaximumMinutesBetweenProduction = 50f;

	// Token: 0x040010B3 RID: 4275
	public global::ItemDefinition ItemToCreate;

	// Token: 0x040010B9 RID: 4281
	public const float StatCount = 4f;

	// Token: 0x040010BA RID: 4282
	public const global::BaseEntity.Flags RecentlyPetted = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040010BB RID: 4283
	public const global::BaseEntity.Flags Moving = global::BaseEntity.Flags.Reserved2;

	// Token: 0x040010BC RID: 4284
	public const global::BaseEntity.Flags Sleeping = global::BaseEntity.Flags.Reserved3;

	// Token: 0x040010BD RID: 4285
	public const float MaxHappinessStat = 100f;

	// Token: 0x040010BE RID: 4286
	public const int MaxNameLength = 12;

	// Token: 0x040010BF RID: 4287
	private Vector3 currentMoveTarget;

	// Token: 0x040010C0 RID: 4288
	private TimeSince lastHappinessTick;

	// Token: 0x040010C1 RID: 4289
	private Action moveChickenAction;

	// Token: 0x040010C2 RID: 4290
	private Action moveToNewLocationAction;

	// Token: 0x040010C3 RID: 4291
	private TimeSince lastEat;

	// Token: 0x040010C4 RID: 4292
	private TimeSince lastDrink;

	// Token: 0x040010C5 RID: 4293
	private TimeUntil nextEggProduction;

	// Token: 0x040010C6 RID: 4294
	private TimeUntil nextHealthCheck;

	// Token: 0x040010C7 RID: 4295
	private TimeSince wokenUp;

	// Token: 0x040010C8 RID: 4296
	public static global::FarmableAnimal.FarmableAnimalNeedsWorkQueue NeedsWorkQueue = new global::FarmableAnimal.FarmableAnimalNeedsWorkQueue();

	// Token: 0x020001E2 RID: 482
	public class FarmableAnimalNeedsWorkQueue : ObjectWorkQueue<global::FarmableAnimal>
	{
		// Token: 0x06002141 RID: 8513 RVA: 0x000CE954 File Offset: 0x000CCB54
		protected override void RunJob(global::FarmableAnimal entity)
		{
			entity.TickHappiness();
		}
	}
}
