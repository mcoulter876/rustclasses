using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001F0 RID: 496
public class GrowableEntity : global::BaseCombatEntity, global::IInstanceDataReceiver, global::IHeatSourceListener
{
	// Token: 0x060021E9 RID: 8681 RVA: 0x000D1F98 File Offset: 0x000D0198
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("GrowableEntity.OnRpcMessage", 0))
		{
			if (rpc == 759768385U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_EatFruit ");
				}
				using (TimeWarning.New("RPC_EatFruit", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(759768385U, "RPC_EatFruit", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(759768385U, "RPC_EatFruit", this, player, 3f, false))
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
							this.RPC_EatFruit(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_EatFruit", true);
					}
				}
				return true;
			}
			if (rpc == 598660365U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_PickFruit ");
				}
				using (TimeWarning.New("RPC_PickFruit", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(598660365U, "RPC_PickFruit", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(598660365U, "RPC_PickFruit", this, player, 3f, false))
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
							this.RPC_PickFruit(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_PickFruit", true);
					}
				}
				return true;
			}
			if (rpc == 3465633431U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_PickFruitAll ");
				}
				using (TimeWarning.New("RPC_PickFruitAll", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3465633431U, "RPC_PickFruitAll", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3465633431U, "RPC_PickFruitAll", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_PickFruitAll(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_PickFruitAll", true);
					}
				}
				return true;
			}
			if (rpc == 1959480148U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RemoveDying ");
				}
				using (TimeWarning.New("RPC_RemoveDying", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1959480148U, "RPC_RemoveDying", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RemoveDying(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RPC_RemoveDying", true);
					}
				}
				return true;
			}
			if (rpc == 1771718099U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RemoveDyingAll ");
				}
				using (TimeWarning.New("RPC_RemoveDyingAll", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1771718099U, "RPC_RemoveDyingAll", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RemoveDyingAll(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in RPC_RemoveDyingAll", true);
					}
				}
				return true;
			}
			if (rpc == 232075937U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RequestQualityUpdate ");
				}
				using (TimeWarning.New("RPC_RequestQualityUpdate", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(232075937U, "RPC_RequestQualityUpdate", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg7 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RequestQualityUpdate(msg7);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in RPC_RequestQualityUpdate", true);
					}
				}
				return true;
			}
			if (rpc == 2222960834U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_TakeClone ");
				}
				using (TimeWarning.New("RPC_TakeClone", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2222960834U, "RPC_TakeClone", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2222960834U, "RPC_TakeClone", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg8 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_TakeClone(msg8);
						}
					}
					catch (Exception exception7)
					{
						Debug.LogException(exception7);
						player.Kick("RPC Error in RPC_TakeClone", true);
					}
				}
				return true;
			}
			if (rpc == 95639240U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_TakeCloneAll ");
				}
				using (TimeWarning.New("RPC_TakeCloneAll", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(95639240U, "RPC_TakeCloneAll", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(95639240U, "RPC_TakeCloneAll", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg9 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_TakeCloneAll(msg9);
						}
					}
					catch (Exception exception8)
					{
						Debug.LogException(exception8);
						player.Kick("RPC Error in RPC_TakeCloneAll", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000213 RID: 531
	// (get) Token: 0x060021EA RID: 8682 RVA: 0x000D2BC4 File Offset: 0x000D0DC4
	// (set) Token: 0x060021EB RID: 8683 RVA: 0x000D2BCC File Offset: 0x000D0DCC
	public global::PlantProperties.State State { get; set; }

	// Token: 0x17000214 RID: 532
	// (get) Token: 0x060021EC RID: 8684 RVA: 0x000D2BD8 File Offset: 0x000D0DD8
	// (set) Token: 0x060021ED RID: 8685 RVA: 0x000D2BE0 File Offset: 0x000D0DE0
	public float Age { get; set; }

	// Token: 0x17000215 RID: 533
	// (get) Token: 0x060021EE RID: 8686 RVA: 0x000D2BEC File Offset: 0x000D0DEC
	// (set) Token: 0x060021EF RID: 8687 RVA: 0x000D2BF4 File Offset: 0x000D0DF4
	public float LightQuality { get; set; }

	// Token: 0x17000216 RID: 534
	// (get) Token: 0x060021F0 RID: 8688 RVA: 0x000D2C00 File Offset: 0x000D0E00
	// (set) Token: 0x060021F1 RID: 8689 RVA: 0x000D2C08 File Offset: 0x000D0E08
	public float GroundQuality { get; set; } = 1f;

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x060021F2 RID: 8690 RVA: 0x000D2C14 File Offset: 0x000D0E14
	// (set) Token: 0x060021F3 RID: 8691 RVA: 0x000D2C1C File Offset: 0x000D0E1C
	public float WaterQuality { get; set; }

	// Token: 0x17000218 RID: 536
	// (get) Token: 0x060021F4 RID: 8692 RVA: 0x000D2C28 File Offset: 0x000D0E28
	// (set) Token: 0x060021F5 RID: 8693 RVA: 0x000D2C30 File Offset: 0x000D0E30
	public float WaterConsumption { get; set; }

	// Token: 0x17000219 RID: 537
	// (get) Token: 0x060021F6 RID: 8694 RVA: 0x000D2C3C File Offset: 0x000D0E3C
	// (set) Token: 0x060021F7 RID: 8695 RVA: 0x000D2C44 File Offset: 0x000D0E44
	public bool Fertilized { get; set; }

	// Token: 0x1700021A RID: 538
	// (get) Token: 0x060021F8 RID: 8696 RVA: 0x000D2C50 File Offset: 0x000D0E50
	// (set) Token: 0x060021F9 RID: 8697 RVA: 0x000D2C58 File Offset: 0x000D0E58
	public float TemperatureQuality { get; set; }

	// Token: 0x1700021B RID: 539
	// (get) Token: 0x060021FA RID: 8698 RVA: 0x000D2C64 File Offset: 0x000D0E64
	// (set) Token: 0x060021FB RID: 8699 RVA: 0x000D2C6C File Offset: 0x000D0E6C
	public float OverallQuality { get; set; }

	// Token: 0x1700021C RID: 540
	// (get) Token: 0x060021FC RID: 8700 RVA: 0x000D2C78 File Offset: 0x000D0E78
	// (set) Token: 0x060021FD RID: 8701 RVA: 0x000D2C80 File Offset: 0x000D0E80
	public float Yield { get; set; }

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x060021FE RID: 8702 RVA: 0x000D2C8C File Offset: 0x000D0E8C
	public float StageProgressFraction
	{
		get
		{
			return this.stageAge / this.currentStage.lifeLengthSeconds;
		}
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x060021FF RID: 8703 RVA: 0x000D2CB0 File Offset: 0x000D0EB0
	public global::PlantProperties.Stage currentStage
	{
		get
		{
			return this.Properties.stages[(int)this.State];
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06002200 RID: 8704 RVA: 0x000D2CC8 File Offset: 0x000D0EC8
	public static float ThinkDeltaTime
	{
		get
		{
			return ConVar.Server.planttick;
		}
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06002201 RID: 8705 RVA: 0x000D2CD0 File Offset: 0x000D0ED0
	public float growDeltaTime
	{
		get
		{
			return ConVar.Server.planttick * ConVar.Server.planttickscale;
		}
	}

	// Token: 0x06002202 RID: 8706 RVA: 0x000D2CE0 File Offset: 0x000D0EE0
	public void ReceiveInstanceData(ProtoBuf.Item.InstanceData data)
	{
		global::GrowableGeneEncoding.DecodeIntToGenes(data.dataInt, this.Genes);
		global::GrowableGeneEncoding.DecodeIntToPreviousGenes(data.dataInt, this.Genes);
	}

	// Token: 0x06002203 RID: 8707 RVA: 0x000D2D04 File Offset: 0x000D0F04
	public override void ResetState()
	{
		base.ResetState();
		this.State = global::PlantProperties.State.Seed;
	}

	// Token: 0x06002204 RID: 8708 RVA: 0x000D2D14 File Offset: 0x000D0F14
	private bool BlockedInDeepSea(global::BasePlayer player)
	{
		return base.HasParent() && global::DeepSeaManager.IsInsideDeepSea(this) && global::DeepSeaManager.Get(base.isServer) != null && !global::DeepSeaManager.Get(base.isServer).HasPaidFoodToll(player);
	}

	// Token: 0x06002205 RID: 8709 RVA: 0x000D2D50 File Offset: 0x000D0F50
	public bool CanPick(global::BasePlayer player)
	{
		return !this.BlockedInDeepSea(player) && this.currentStage.resources > 0f;
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06002206 RID: 8710 RVA: 0x000D2D70 File Offset: 0x000D0F70
	public int CurrentPickAmount
	{
		get
		{
			return Mathf.RoundToInt(this.CurrentPickAmountFloat);
		}
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x06002207 RID: 8711 RVA: 0x000D2D80 File Offset: 0x000D0F80
	public float CurrentPickAmountFloat
	{
		get
		{
			return (this.currentStage.resources + this.Yield) * (float)this.Properties.pickupMultiplier;
		}
	}

	// Token: 0x06002208 RID: 8712 RVA: 0x000D2DA4 File Offset: 0x000D0FA4
	public bool CanTakeSeeds()
	{
		return this.currentStage.resources > 0f && this.Properties.SeedItem != null;
	}

	// Token: 0x06002209 RID: 8713 RVA: 0x000D2DCC File Offset: 0x000D0FCC
	public bool CanClone(global::BasePlayer player)
	{
		return !this.BlockedInDeepSea(player) && this.currentStage.resources > 0f && this.Properties.CloneItem != null;
	}

	// Token: 0x0600220A RID: 8714 RVA: 0x000D2E00 File Offset: 0x000D1000
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.growableEntity = Facepunch.Pool.Get<ProtoBuf.GrowableEntity>();
		info.msg.growableEntity.state = (int)this.State;
		info.msg.growableEntity.totalAge = this.Age;
		info.msg.growableEntity.stageAge = this.stageAge;
		info.msg.growableEntity.yieldFraction = this.Yield;
		info.msg.growableEntity.yieldPool = this.yieldPool;
		info.msg.growableEntity.fertilized = this.Fertilized;
		if (this.Genes != null)
		{
			this.Genes.Save(info);
		}
		if (!info.forDisk)
		{
			info.msg.growableEntity.lightModifier = this.LightQuality;
			info.msg.growableEntity.groundModifier = this.GroundQuality;
			info.msg.growableEntity.waterModifier = this.WaterQuality;
			info.msg.growableEntity.happiness = this.OverallQuality;
			info.msg.growableEntity.temperatureModifier = this.TemperatureQuality;
			info.msg.growableEntity.waterConsumption = this.WaterConsumption;
		}
	}

	// Token: 0x0600220B RID: 8715 RVA: 0x000D2F4C File Offset: 0x000D114C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.growableEntity != null)
		{
			this.Age = info.msg.growableEntity.totalAge;
			this.stageAge = info.msg.growableEntity.stageAge;
			this.Yield = info.msg.growableEntity.yieldFraction;
			this.Fertilized = info.msg.growableEntity.fertilized;
			this.yieldPool = info.msg.growableEntity.yieldPool;
			this.Genes.Load(info);
			this.ChangeState((global::PlantProperties.State)info.msg.growableEntity.state, false, true);
			return;
		}
		this.Genes.GenerateRandom(this);
	}

	// Token: 0x0600220C RID: 8716 RVA: 0x000D3010 File Offset: 0x000D1210
	public void ChangeState(global::PlantProperties.State state, bool resetAge, bool loading = false)
	{
		if (Interface.CallHook("OnGrowableStateChange", this, state) != null)
		{
			return;
		}
		if (base.isServer && this.State == state)
		{
			return;
		}
		this.State = state;
		if (base.isServer)
		{
			if (!loading)
			{
				if (this.currentStage.resources > 0f)
				{
					this.yieldPool = this.currentStage.yield;
				}
				if (state == global::PlantProperties.State.Crossbreed)
				{
					if (this.Properties.CrossBreedEffect.isValid)
					{
						global::Effect.server.Run(this.Properties.CrossBreedEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
					}
					global::GrowableGenetics.CrossBreed(this);
				}
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
			if (resetAge)
			{
				this.stageAge = 0f;
			}
		}
	}

	// Token: 0x0600220D RID: 8717 RVA: 0x000D30D8 File Offset: 0x000D12D8
	public void OnHeatSourceChanged()
	{
		this.CalculateQualities(false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600220E RID: 8718 RVA: 0x000D30EC File Offset: 0x000D12EC
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		float num = (deployedBy.modifiers != null) ? deployedBy.modifiers.GetValue(global::Modifier.ModifierType.Farming_BetterGenes, 0f) : 0f;
		if (num != 0f && fromItem.instanceData == null)
		{
			this.Genes.GenerateFavourableGenes(this, num);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		if (parent != null)
		{
			global::PlanterBox planterBox = parent as global::PlanterBox;
			if (planterBox != null)
			{
				planterBox.OnPlantInserted(this, deployedBy);
			}
		}
	}

	// Token: 0x17000223 RID: 547
	// (get) Token: 0x0600220F RID: 8719 RVA: 0x000D3170 File Offset: 0x000D1370
	private bool god
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved1);
		}
	}

	// Token: 0x06002210 RID: 8720 RVA: 0x000D3180 File Offset: 0x000D1380
	public void QueueForQualityUpdate()
	{
		global::GrowableEntity.growableEntityUpdateQueue.Add(this);
	}

	// Token: 0x06002211 RID: 8721 RVA: 0x000D3190 File Offset: 0x000D1390
	public void SetGodQuality(bool qual)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, qual, false, true);
	}

	// Token: 0x06002212 RID: 8722 RVA: 0x000D31A0 File Offset: 0x000D13A0
	public void CalculateQualities(bool firstTime, bool forceArtificialLightUpdates = false, bool forceArtificialTemperatureUpdates = false)
	{
		if (this.IsDead())
		{
			return;
		}
		if (this.god)
		{
			this.SetMaxGrowingConditions();
			return;
		}
		if (this.sunExposure == null)
		{
			this.sunExposure = new global::TimeCachedValue<float>
			{
				refreshCooldown = 30f,
				refreshRandomRange = 5f,
				updateValue = new Func<float>(this.SunRaycast)
			};
		}
		if (this.artificialLightExposure == null)
		{
			this.artificialLightExposure = new global::TimeCachedValue<float>
			{
				refreshCooldown = 60f,
				refreshRandomRange = 5f,
				updateValue = new Func<float>(this.CalculateArtificialLightExposure)
			};
		}
		if (this.artificialTemperatureExposure == null)
		{
			this.artificialTemperatureExposure = new global::TimeCachedValue<float>
			{
				refreshCooldown = 60f,
				refreshRandomRange = 5f,
				updateValue = new Func<float>(this.CalculateArtificialTemperature)
			};
		}
		if (forceArtificialTemperatureUpdates)
		{
			this.artificialTemperatureExposure.ForceNextRun();
		}
		this.CalculateLightQuality(forceArtificialLightUpdates || firstTime);
		this.CalculateWaterQuality();
		this.CalculateWaterConsumption();
		this.CalculateGroundQuality(firstTime);
		this.CalculateTemperatureQuality();
		this.CalculateOverallQuality();
	}

	// Token: 0x06002213 RID: 8723 RVA: 0x000D32B0 File Offset: 0x000D14B0
	private void CalculateQualities_Water()
	{
		this.CalculateWaterQuality();
		this.CalculateWaterConsumption();
		this.CalculateOverallQuality();
	}

	// Token: 0x06002214 RID: 8724 RVA: 0x000D32C8 File Offset: 0x000D14C8
	public void CalculateLightQuality(bool forceArtificalUpdate)
	{
		float num = Mathf.Clamp01(this.Properties.timeOfDayHappiness.Evaluate(TOD_Sky.Instance.Cycle.Hour));
		if (!ConVar.Server.plantlightdetection)
		{
			this.LightQuality = num;
			return;
		}
		this.LightQuality = this.CalculateSunExposure(forceArtificalUpdate) * num;
		if (this.LightQuality <= 0f)
		{
			this.LightQuality = this.GetArtificialLightExposure(forceArtificalUpdate);
		}
		this.LightQuality = global::GrowableEntity.RemapValue(this.LightQuality, 0f, this.Properties.OptimalLightQuality, 0f, 1f);
	}

	// Token: 0x06002215 RID: 8725 RVA: 0x000D3360 File Offset: 0x000D1560
	public float CalculateSunExposure(bool force)
	{
		if (TOD_Sky.Instance.IsNight)
		{
			return 0f;
		}
		if (this.GetPlanter() != null)
		{
			return this.GetPlanter().GetSunExposure();
		}
		global::TimeCachedValue<float> timeCachedValue = this.sunExposure;
		if (timeCachedValue == null)
		{
			return 0f;
		}
		return timeCachedValue.Get(force);
	}

	// Token: 0x06002216 RID: 8726 RVA: 0x000D33B0 File Offset: 0x000D15B0
	public float SunRaycast()
	{
		return global::GrowableEntity.SunRaycast(base.transform.position + new Vector3(0f, 1f, 0f));
	}

	// Token: 0x06002217 RID: 8727 RVA: 0x000D33DC File Offset: 0x000D15DC
	public float GetArtificialLightExposure(bool force)
	{
		if (this.GetPlanter() != null)
		{
			return this.GetPlanter().GetArtificialLightExposure();
		}
		global::TimeCachedValue<float> timeCachedValue = this.artificialLightExposure;
		if (timeCachedValue == null)
		{
			return 0f;
		}
		return timeCachedValue.Get(force);
	}

	// Token: 0x06002218 RID: 8728 RVA: 0x000D3410 File Offset: 0x000D1610
	public float CalculateArtificialLightExposure()
	{
		return global::GrowableEntity.CalculateArtificialLightExposure(base.transform);
	}

	// Token: 0x06002219 RID: 8729 RVA: 0x000D3420 File Offset: 0x000D1620
	public static float CalculateArtificialLightExposure(Transform forTransform)
	{
		float result = 0f;
		List<global::CeilingLight> list = Facepunch.Pool.Get<List<global::CeilingLight>>();
		Vector3 position = forTransform.position;
		float ceilingLightGrowableRange = ConVar.Server.ceilingLightGrowableRange;
		global::CeilingLight.FarmLightGrid.Query(position.x, position.z, ceilingLightGrowableRange, list);
		foreach (global::CeilingLight ceilingLight in list)
		{
			if (ceilingLight.SqrDistance(position) <= ceilingLightGrowableRange * ceilingLightGrowableRange && ceilingLight.IsOn())
			{
				result = 1f;
				break;
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::CeilingLight>(ref list);
		return result;
	}

	// Token: 0x0600221A RID: 8730 RVA: 0x000D34C0 File Offset: 0x000D16C0
	public static float SunRaycast(Vector3 checkPosition)
	{
		Vector3 normalized = (TOD_Sky.Instance.Components.Sun.transform.position - checkPosition).normalized;
		RaycastHit raycastHit;
		if (!UnityEngine.Physics.Raycast(checkPosition, normalized, out raycastHit, 100f, 10551297))
		{
			return 1f;
		}
		return 0f;
	}

	// Token: 0x0600221B RID: 8731 RVA: 0x000D3518 File Offset: 0x000D1718
	public void CalculateWaterQuality()
	{
		if (this.GetPlanter() != null)
		{
			float soilSaturationFraction = this.planter.soilSaturationFraction;
			if (soilSaturationFraction > ConVar.Server.optimalPlanterQualitySaturation)
			{
				this.WaterQuality = global::GrowableEntity.RemapValue(soilSaturationFraction, ConVar.Server.optimalPlanterQualitySaturation, 1f, 1f, 0.6f);
			}
			else
			{
				this.WaterQuality = global::GrowableEntity.RemapValue(soilSaturationFraction, 0f, ConVar.Server.optimalPlanterQualitySaturation, 0f, 1f);
			}
		}
		else
		{
			TerrainBiome.Enum biomeMaxType = (TerrainBiome.Enum)global::TerrainMeta.BiomeMap.GetBiomeMaxType(base.transform.position, -1);
			if (biomeMaxType - TerrainBiome.Enum.Arid > 1 && biomeMaxType != TerrainBiome.Enum.Tundra)
			{
				if (biomeMaxType == TerrainBiome.Enum.Arctic)
				{
					this.WaterQuality = 0.1f;
				}
				else
				{
					this.WaterQuality = 0f;
				}
			}
			else
			{
				this.WaterQuality = 0.3f;
			}
		}
		this.WaterQuality = Mathf.Clamp01(this.WaterQuality);
		this.WaterQuality = global::GrowableEntity.RemapValue(this.WaterQuality, 0f, this.Properties.OptimalWaterQuality, 0f, 1f);
	}

	// Token: 0x0600221C RID: 8732 RVA: 0x000D3614 File Offset: 0x000D1814
	public void CalculateGroundQuality(bool firstCheck)
	{
		if (this.underWater && !firstCheck)
		{
			this.GroundQuality = 0f;
			return;
		}
		if (firstCheck)
		{
			Vector3 position = base.transform.position;
			if (global::WaterLevel.Test(position, true, true, this))
			{
				this.underWater = true;
				this.GroundQuality = 0f;
				return;
			}
			this.underWater = false;
			this.terrainTypeValue = this.GetGroundTypeValue(position);
		}
		if (this.GetPlanter() != null)
		{
			this.GroundQuality = 0.6f;
			this.GroundQuality += (this.Fertilized ? 0.4f : 0f);
		}
		else
		{
			this.GroundQuality = this.terrainTypeValue;
			float num = (float)this.Genes.GetGeneTypeCount(global::GrowableGenetics.GeneType.Hardiness) * 0.2f;
			float b = this.GroundQuality + num;
			this.GroundQuality = Mathf.Min(0.6f, b);
		}
		this.GroundQuality = global::GrowableEntity.RemapValue(this.GroundQuality, 0f, this.Properties.OptimalGroundQuality, 0f, 1f);
	}

	// Token: 0x0600221D RID: 8733 RVA: 0x000D371C File Offset: 0x000D191C
	public float GetGroundTypeValue(Vector3 pos)
	{
		TerrainSplat.Enum splatMaxType = (TerrainSplat.Enum)global::TerrainMeta.SplatMap.GetSplatMaxType(pos, -1);
		if (splatMaxType <= TerrainSplat.Enum.Grass)
		{
			switch (splatMaxType)
			{
			case TerrainSplat.Enum.Dirt:
				return 0.3f;
			case TerrainSplat.Enum.Snow:
				return 0f;
			case (TerrainSplat.Enum)3:
				break;
			case TerrainSplat.Enum.Sand:
				return 0f;
			default:
				if (splatMaxType == TerrainSplat.Enum.Rock)
				{
					return 0f;
				}
				if (splatMaxType == TerrainSplat.Enum.Grass)
				{
					return 0.3f;
				}
				break;
			}
		}
		else
		{
			if (splatMaxType == TerrainSplat.Enum.Forest)
			{
				return 0.2f;
			}
			if (splatMaxType == TerrainSplat.Enum.Stones)
			{
				return 0f;
			}
			if (splatMaxType == TerrainSplat.Enum.Gravel)
			{
				return 0f;
			}
		}
		return 0.5f;
	}

	// Token: 0x0600221E RID: 8734 RVA: 0x000D37A8 File Offset: 0x000D19A8
	public void CalculateTemperatureQuality()
	{
		this.TemperatureQuality = Mathf.Clamp01(this.Properties.temperatureHappiness.Evaluate(this.CurrentTemperature));
		float num = (float)this.Genes.GetGeneTypeCount(global::GrowableGenetics.GeneType.Hardiness) * 0.05f;
		this.TemperatureQuality = Mathf.Clamp01(this.TemperatureQuality + num);
		this.TemperatureQuality = global::GrowableEntity.RemapValue(this.TemperatureQuality, 0f, this.Properties.OptimalTemperatureQuality, 0f, 1f);
	}

	// Token: 0x0600221F RID: 8735 RVA: 0x000D3828 File Offset: 0x000D1A28
	public void SetMaxGrowingConditions()
	{
		this.LightQuality = 1f;
		this.WaterQuality = 1f;
		this.GroundQuality = 1f;
		this.TemperatureQuality = 1f;
		this.OverallQuality = 1f;
	}

	// Token: 0x06002220 RID: 8736 RVA: 0x000D3864 File Offset: 0x000D1A64
	public float CalculateOverallQuality()
	{
		float num = 1f;
		if (ConVar.Server.useMinimumPlantCondition)
		{
			num = Mathf.Min(num, this.LightQuality);
			num = Mathf.Min(num, this.WaterQuality);
			num = Mathf.Min(num, this.GroundQuality);
			num = Mathf.Min(num, this.TemperatureQuality);
		}
		else
		{
			num = this.LightQuality * this.WaterQuality * this.GroundQuality * this.TemperatureQuality;
		}
		this.OverallQuality = num;
		return this.OverallQuality;
	}

	// Token: 0x06002221 RID: 8737 RVA: 0x000D38E0 File Offset: 0x000D1AE0
	public void CalculateWaterConsumption()
	{
		float num = this.Properties.temperatureWaterRequirementMultiplier.Evaluate(this.CurrentTemperature);
		float num2 = 1f + (float)this.Genes.GetGeneTypeCount(global::GrowableGenetics.GeneType.WaterRequirement) * 0.1f;
		this.WaterConsumption = this.Properties.WaterIntake * num * num2;
	}

	// Token: 0x06002222 RID: 8738 RVA: 0x000D3934 File Offset: 0x000D1B34
	public float CalculateArtificialTemperature()
	{
		return global::GrowableEntity.CalculateArtificialTemperature(base.transform);
	}

	// Token: 0x06002223 RID: 8739 RVA: 0x000D3944 File Offset: 0x000D1B44
	public static float CalculateArtificialTemperature(Transform forTransform)
	{
		Vector3 position = forTransform.position;
		List<global::GrowableHeatSource> list = Facepunch.Pool.Get<List<global::GrowableHeatSource>>();
		Vector3 position2 = forTransform.position;
		float artificialTemperatureGrowableRange = ConVar.Server.artificialTemperatureGrowableRange;
		global::GrowableHeatSource.FarmHeatSourceGrid.Query(position2.x, position2.z, artificialTemperatureGrowableRange, list);
		float num = 0f;
		foreach (global::GrowableHeatSource growableHeatSource in list)
		{
			if (Vector3.Distance(growableHeatSource.GetBaseEntity().transform.position, position2) <= artificialTemperatureGrowableRange)
			{
				num = Mathf.Max(growableHeatSource.ApplyHeat(position), num);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::GrowableHeatSource>(ref list);
		return num;
	}

	// Token: 0x06002224 RID: 8740 RVA: 0x000D39FC File Offset: 0x000D1BFC
	public int CalculateMarketValue()
	{
		int num = this.Properties.BaseMarketValue;
		int num2 = this.Genes.GetPositiveGeneCount() * 10;
		int num3 = this.Genes.GetNegativeGeneCount() * -10;
		num += num2;
		num += num3;
		return Mathf.Max(0, num);
	}

	// Token: 0x06002225 RID: 8741 RVA: 0x000D3A44 File Offset: 0x000D1C44
	private static float RemapValue(float inValue, float minA, float maxA, float minB, float maxB)
	{
		if (inValue >= maxA)
		{
			return maxB;
		}
		float t = Mathf.InverseLerp(minA, maxA, inValue);
		return Mathf.Lerp(minB, maxB, t);
	}

	// Token: 0x06002226 RID: 8742 RVA: 0x000D3A6C File Offset: 0x000D1C6C
	public bool IsFood()
	{
		return this.Properties.pickupItem.category == global::ItemCategory.Food && this.Properties.pickupItem.GetComponent<global::ItemModConsume>() != null;
	}

	// Token: 0x17000224 RID: 548
	// (get) Token: 0x06002227 RID: 8743 RVA: 0x000D3A9C File Offset: 0x000D1C9C
	public float CurrentTemperature
	{
		get
		{
			if (this.GetPlanter() != null)
			{
				return this.GetPlanter().GetPlantTemperature();
			}
			float temperature = global::Climate.GetTemperature(base.transform.position);
			global::TimeCachedValue<float> timeCachedValue = this.artificialTemperatureExposure;
			return temperature + ((timeCachedValue != null) ? timeCachedValue.Get(false) : 0f);
		}
	}

	// Token: 0x06002228 RID: 8744 RVA: 0x000D3AEC File Offset: 0x000D1CEC
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRandomized(new Action(this.RunUpdate), global::GrowableEntity.ThinkDeltaTime, global::GrowableEntity.ThinkDeltaTime, global::GrowableEntity.ThinkDeltaTime * 0.1f);
		base.health = 10f;
		this.ResetSeason();
		this.Genes.GenerateRandom(this);
		if (!Rust.Application.isLoadingSave)
		{
			this.CalculateQualities(true, false, false);
		}
	}

	// Token: 0x06002229 RID: 8745 RVA: 0x000D3B54 File Offset: 0x000D1D54
	public global::PlanterBox GetPlanter()
	{
		if (this.planter == null)
		{
			global::BaseEntity parentEntity = base.GetParentEntity();
			if (parentEntity != null)
			{
				this.planter = (parentEntity as global::PlanterBox);
			}
		}
		return this.planter;
	}

	// Token: 0x0600222A RID: 8746 RVA: 0x000D3B94 File Offset: 0x000D1D94
	public override void OnParentChanging(global::BaseEntity oldParent, global::BaseEntity newParent)
	{
		base.OnParentChanging(oldParent, newParent);
		this.planter = (newParent as global::PlanterBox);
		if (!Rust.Application.isLoadingSave && this.planter != null)
		{
			this.planter.FertilizeGrowables();
		}
		this.CalculateQualities(true, false, false);
	}

	// Token: 0x0600222B RID: 8747 RVA: 0x000D3BD4 File Offset: 0x000D1DD4
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.CalculateQualities(true, false, false);
	}

	// Token: 0x0600222C RID: 8748 RVA: 0x000D3BE8 File Offset: 0x000D1DE8
	public void ResetSeason()
	{
		this.Yield = 0f;
		this.yieldPool = 0f;
	}

	// Token: 0x0600222D RID: 8749 RVA: 0x000D3C00 File Offset: 0x000D1E00
	public void RunUpdate()
	{
		if (this.IsDead())
		{
			return;
		}
		this.CalculateQualities(false, false, false);
		float overallQuality = this.CalculateOverallQuality();
		float actualStageAgeIncrease = this.UpdateAge(overallQuality);
		this.UpdateHealthAndYield(overallQuality, actualStageAgeIncrease);
		if (base.health <= 0f)
		{
			this.TellPlanter();
			this.Die(null);
			return;
		}
		this.UpdateState();
		this.ConsumeWater();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600222E RID: 8750 RVA: 0x000D3C68 File Offset: 0x000D1E68
	public float UpdateAge(float overallQuality)
	{
		this.Age += this.growDeltaTime;
		float num = this.currentStage.IgnoreConditions ? 1f : (Mathf.Max(overallQuality, 0f) * this.GetGrowthBonus(overallQuality));
		float num2 = this.growDeltaTime * num;
		this.stageAge += num2;
		return num2;
	}

	// Token: 0x0600222F RID: 8751 RVA: 0x000D3CC8 File Offset: 0x000D1EC8
	public void UpdateHealthAndYield(float overallQuality, float actualStageAgeIncrease)
	{
		if (this.GetPlanter() == null && UnityEngine.Random.Range(0f, 1f) <= ConVar.Server.nonPlanterDeathChancePerTick)
		{
			base.health = 0f;
			return;
		}
		if (overallQuality <= 0f)
		{
			this.ApplyDeathRate();
		}
		base.health += overallQuality * this.currentStage.health * this.growDeltaTime;
		if (this.yieldPool > 0f)
		{
			float num = this.currentStage.yield / (this.currentStage.lifeLengthSeconds / this.growDeltaTime);
			float num2 = Mathf.Min(this.yieldPool, num * (actualStageAgeIncrease / this.growDeltaTime));
			this.yieldPool -= num;
			float num3 = 1f + (float)this.Genes.GetGeneTypeCount(global::GrowableGenetics.GeneType.Yield) * 0.25f;
			this.Yield += num2 * 1f * num3;
		}
	}

	// Token: 0x06002230 RID: 8752 RVA: 0x000D3DB8 File Offset: 0x000D1FB8
	public void ApplyDeathRate()
	{
		float num = 0f;
		if (this.WaterQuality <= 0f)
		{
			num += 0.1f;
		}
		if (this.LightQuality <= 0f)
		{
			num += 0.1f;
		}
		if (this.GroundQuality <= 0f)
		{
			num += 0.1f;
		}
		if (this.TemperatureQuality <= 0f)
		{
			num += 0.1f;
		}
		base.health -= num;
	}

	// Token: 0x06002231 RID: 8753 RVA: 0x000D3E30 File Offset: 0x000D2030
	public float GetGrowthBonus(float overallQuality)
	{
		float result = 1f + (float)this.Genes.GetGeneTypeCount(global::GrowableGenetics.GeneType.GrowthSpeed) * 0.25f;
		if (overallQuality <= 0f)
		{
			result = 1f;
		}
		return result;
	}

	// Token: 0x06002232 RID: 8754 RVA: 0x000D3E68 File Offset: 0x000D2068
	public global::PlantProperties.State UpdateState()
	{
		if (this.stageAge <= this.currentStage.lifeLengthSeconds)
		{
			return this.State;
		}
		if (this.State == global::PlantProperties.State.Dying)
		{
			this.TellPlanter();
			this.Die(null);
			return global::PlantProperties.State.Dying;
		}
		if (this.currentStage.nextState <= this.State)
		{
			this.seasons++;
		}
		if (this.seasons >= this.Properties.MaxSeasons)
		{
			this.ChangeState(global::PlantProperties.State.Dying, true, false);
		}
		else
		{
			this.ChangeState(this.currentStage.nextState, true, false);
		}
		return this.State;
	}

	// Token: 0x06002233 RID: 8755 RVA: 0x000D3F04 File Offset: 0x000D2104
	public void ConsumeWater()
	{
		if (this.State == global::PlantProperties.State.Dying)
		{
			return;
		}
		if (this.GetPlanter() == null)
		{
			return;
		}
		int num = Mathf.CeilToInt(Mathf.Min((float)this.planter.soilSaturation, this.WaterConsumption));
		if ((float)num > 0f)
		{
			this.planter.ConsumeWater(num, this);
		}
	}

	// Token: 0x06002234 RID: 8756 RVA: 0x000D3F60 File Offset: 0x000D2160
	public void Fertilize()
	{
		if (this.Fertilized)
		{
			return;
		}
		this.Fertilized = true;
		this.CalculateQualities(false, false, false);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002235 RID: 8757 RVA: 0x000D3F84 File Offset: 0x000D2184
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_TakeClone(global::BaseEntity.RPCMessage msg)
	{
		this.TakeClones(msg.player);
	}

	// Token: 0x06002236 RID: 8758 RVA: 0x000D3F94 File Offset: 0x000D2194
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_TakeCloneAll(global::BaseEntity.RPCMessage msg)
	{
		if (base.GetParentEntity() != null)
		{
			List<global::GrowableEntity> list = Facepunch.Pool.Get<List<global::GrowableEntity>>();
			foreach (global::BaseEntity baseEntity in base.GetParentEntity().children)
			{
				if (baseEntity != this)
				{
					global::GrowableEntity growableEntity = baseEntity as global::GrowableEntity;
					if (growableEntity != null)
					{
						list.Add(growableEntity);
					}
				}
			}
			foreach (global::GrowableEntity growableEntity2 in list)
			{
				growableEntity2.TakeClones(msg.player);
			}
			Facepunch.Pool.FreeUnmanaged<global::GrowableEntity>(ref list);
		}
		this.TakeClones(msg.player);
	}

	// Token: 0x06002237 RID: 8759 RVA: 0x000D406C File Offset: 0x000D226C
	public void TakeClones(global::BasePlayer player)
	{
		if (player == null)
		{
			return;
		}
		if (!this.CanClone(player))
		{
			return;
		}
		if (Interface.CallHook("CanTakeCutting", player, this) != null)
		{
			return;
		}
		int num = this.Properties.BaseCloneCount + this.Genes.GetGeneTypeCount(global::GrowableGenetics.GeneType.Yield) / 2;
		if (num <= 0)
		{
			return;
		}
		global::Item item = global::ItemManager.Create(this.Properties.CloneItem, num, 0UL, true);
		item.SetItemOwnership(player, global::ItemOwnershipPhrases.Cloned);
		global::GrowableGeneEncoding.EncodeGenesToItem(this, item);
		Facepunch.Rust.Analytics.Azure.OnGatherItem(item.info.shortname, item.amount, this, player, null);
		player.GiveItem(item, global::BaseEntity.GiveItemReason.ResourceHarvested, global::GiveItemOptions.BackpackOverflow);
		if (this.Properties.pickEffect.isValid)
		{
			global::Effect.server.Run(this.Properties.pickEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		this.TellPlanter();
		this.Die(null);
	}

	// Token: 0x06002238 RID: 8760 RVA: 0x000D4154 File Offset: 0x000D2354
	public void PickFruit(global::BasePlayer player, bool eat = false)
	{
		if (!this.CanPick(player))
		{
			return;
		}
		if (Interface.CallHook("OnGrowableGather", this, player, eat) != null)
		{
			return;
		}
		this.harvests++;
		this.GiveFruit(player, this.CurrentPickAmount, eat);
		global::RandomItemDispenser randomItemDispenser = global::PrefabAttribute.server.Find<global::RandomItemDispenser>(this.prefabID);
		if (randomItemDispenser != null)
		{
			randomItemDispenser.DistributeItems(player, base.transform.position);
		}
		this.ResetSeason();
		if (this.Properties.pickEffect.isValid)
		{
			global::Effect.server.Run(this.Properties.pickEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		if (this.harvests < this.Properties.maxHarvests)
		{
			this.ChangeState(global::PlantProperties.State.Mature, true, false);
			return;
		}
		if (this.Properties.disappearAfterHarvest)
		{
			this.TellPlanter();
			this.Die(null);
			return;
		}
		this.ChangeState(global::PlantProperties.State.Dying, true, false);
	}

	// Token: 0x06002239 RID: 8761 RVA: 0x000D424C File Offset: 0x000D244C
	public void GiveFruit(global::BasePlayer player, int amount, bool eat)
	{
		if (amount <= 0)
		{
			return;
		}
		bool enabled = this.Properties.pickupItem.condition.enabled;
		if (enabled)
		{
			for (int i = 0; i < amount; i++)
			{
				this.GiveFruit(player, 1, enabled, eat);
			}
			return;
		}
		this.GiveFruit(player, amount, enabled, eat);
	}

	// Token: 0x0600223A RID: 8762 RVA: 0x000D4298 File Offset: 0x000D2498
	public void GiveFruit(global::BasePlayer player, int amount, bool applyCondition, bool eat)
	{
		global::Item item = global::ItemManager.Create(this.Properties.pickupItem, amount, 0UL, true);
		item.SetItemOwnership(player, global::ItemOwnershipPhrases.Harvested);
		if (applyCondition)
		{
			item.conditionNormalized = this.Properties.fruitVisualScaleCurve.Evaluate(this.StageProgressFraction);
		}
		if (eat && player != null && this.IsFood())
		{
			global::ItemModConsume component = item.info.GetComponent<global::ItemModConsume>();
			if (component != null)
			{
				component.DoAction(item, player);
				return;
			}
		}
		if (player != null)
		{
			Interface.CallHook("OnGrowableGathered", this, item, player);
			Facepunch.Rust.Analytics.Azure.OnGatherItem(item.info.shortname, item.amount, this, player, null);
			player.GiveItem(item, global::BaseEntity.GiveItemReason.ResourceHarvested, global::GiveItemOptions.BackpackOverflow);
			return;
		}
		item.Drop(base.transform.position + Vector3.up * 0.5f, Vector3.up * 1f, default(Quaternion));
	}

	// Token: 0x0600223B RID: 8763 RVA: 0x000D4394 File Offset: 0x000D2594
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_PickFruit(global::BaseEntity.RPCMessage msg)
	{
		this.PickFruit(msg.player, false);
	}

	// Token: 0x0600223C RID: 8764 RVA: 0x000D43A4 File Offset: 0x000D25A4
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_EatFruit(global::BaseEntity.RPCMessage msg)
	{
		this.PickFruit(msg.player, true);
	}

	// Token: 0x0600223D RID: 8765 RVA: 0x000D43B4 File Offset: 0x000D25B4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_PickFruitAll(global::BaseEntity.RPCMessage msg)
	{
		if (base.GetParentEntity() != null)
		{
			List<global::GrowableEntity> list = Facepunch.Pool.Get<List<global::GrowableEntity>>();
			foreach (global::BaseEntity baseEntity in base.GetParentEntity().children)
			{
				if (baseEntity != this)
				{
					global::GrowableEntity growableEntity = baseEntity as global::GrowableEntity;
					if (growableEntity != null)
					{
						list.Add(growableEntity);
					}
				}
			}
			foreach (global::GrowableEntity growableEntity2 in list)
			{
				growableEntity2.PickFruit(msg.player, false);
			}
			Facepunch.Pool.FreeUnmanaged<global::GrowableEntity>(ref list);
		}
		this.PickFruit(msg.player, false);
	}

	// Token: 0x0600223E RID: 8766 RVA: 0x000D448C File Offset: 0x000D268C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_RemoveDying(global::BaseEntity.RPCMessage msg)
	{
		this.RemoveDying(msg.player);
	}

	// Token: 0x0600223F RID: 8767 RVA: 0x000D449C File Offset: 0x000D269C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_RemoveDyingAll(global::BaseEntity.RPCMessage msg)
	{
		if (base.GetParentEntity() != null)
		{
			List<global::GrowableEntity> list = Facepunch.Pool.Get<List<global::GrowableEntity>>();
			foreach (global::BaseEntity baseEntity in base.GetParentEntity().children)
			{
				if (baseEntity != this)
				{
					global::GrowableEntity growableEntity = baseEntity as global::GrowableEntity;
					if (growableEntity != null)
					{
						list.Add(growableEntity);
					}
				}
			}
			foreach (global::GrowableEntity growableEntity2 in list)
			{
				growableEntity2.RemoveDying(msg.player);
			}
			Facepunch.Pool.FreeUnmanaged<global::GrowableEntity>(ref list);
		}
		this.RemoveDying(msg.player);
	}

	// Token: 0x06002240 RID: 8768 RVA: 0x000D4574 File Offset: 0x000D2774
	public void RemoveAllForce()
	{
		if (base.GetParentEntity() != null)
		{
			List<global::GrowableEntity> list = Facepunch.Pool.Get<List<global::GrowableEntity>>();
			foreach (global::BaseEntity baseEntity in base.GetParentEntity().children)
			{
				if (baseEntity != this)
				{
					global::GrowableEntity growableEntity = baseEntity as global::GrowableEntity;
					if (growableEntity != null)
					{
						list.Add(growableEntity);
					}
				}
			}
			foreach (global::GrowableEntity growableEntity2 in list)
			{
				growableEntity2.RemoveDying(null);
			}
			Facepunch.Pool.FreeUnmanaged<global::GrowableEntity>(ref list);
		}
		this.ForceRemove();
	}

	// Token: 0x06002241 RID: 8769 RVA: 0x000D4640 File Offset: 0x000D2840
	public void ForceRemove()
	{
		if (this.Properties.removeDyingItem == null)
		{
			return;
		}
		if (this.Properties.removeDyingEffect.isValid)
		{
			global::Effect.server.Run(this.Properties.removeDyingEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		this.TellPlanter();
		this.Die(null);
	}

	// Token: 0x06002242 RID: 8770 RVA: 0x000D46AC File Offset: 0x000D28AC
	public void RemoveDying(global::BasePlayer receiver)
	{
		if (this.State != global::PlantProperties.State.Dying)
		{
			return;
		}
		if (this.Properties.removeDyingItem == null)
		{
			return;
		}
		if (Interface.CallHook("OnRemoveDying", this, receiver) != null)
		{
			return;
		}
		if (this.Properties.removeDyingEffect.isValid)
		{
			global::Effect.server.Run(this.Properties.removeDyingEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		global::Item item = global::ItemManager.Create(this.Properties.removeDyingItem, 1, 0UL, true);
		if (receiver != null)
		{
			receiver.GiveItem(item, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.BackpackOverflow);
		}
		else
		{
			item.Drop(base.transform.position + Vector3.up * 0.5f, Vector3.up * 1f, default(Quaternion));
		}
		this.TellPlanter();
		this.Die(null);
	}

	// Token: 0x06002243 RID: 8771 RVA: 0x000D4798 File Offset: 0x000D2998
	private void TellPlanter()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity != null)
		{
			global::PlanterBox planterBox = parentEntity as global::PlanterBox;
			if (planterBox != null)
			{
				planterBox.OnPlantRemoved(this, null);
			}
		}
	}

	// Token: 0x06002244 RID: 8772 RVA: 0x000D47C8 File Offset: 0x000D29C8
	[ServerVar(ServerAdmin = true)]
	public static void GrowAll(ConsoleSystem.Arg arg)
	{
		global::BasePlayer basePlayer = arg.Player();
		if (!basePlayer.IsAdmin)
		{
			return;
		}
		List<global::GrowableEntity> list = Facepunch.Pool.Get<List<global::GrowableEntity>>();
		global::Vis.Entities<global::GrowableEntity>(basePlayer.ServerPosition, 6f, list, -1, QueryTriggerInteraction.Collide);
		foreach (global::GrowableEntity growableEntity in list)
		{
			if (growableEntity.isServer)
			{
				growableEntity.ChangeState(growableEntity.currentStage.nextState, false, false);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::GrowableEntity>(ref list);
	}

	// Token: 0x06002245 RID: 8773 RVA: 0x000D485C File Offset: 0x000D2A5C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void RPC_RequestQualityUpdate(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != null)
		{
			ProtoBuf.GrowableEntity growableEntity = Facepunch.Pool.Get<ProtoBuf.GrowableEntity>();
			growableEntity.lightModifier = this.LightQuality;
			growableEntity.groundModifier = this.GroundQuality;
			growableEntity.waterModifier = this.WaterQuality;
			growableEntity.happiness = this.OverallQuality;
			growableEntity.temperatureModifier = this.TemperatureQuality;
			growableEntity.waterConsumption = this.WaterConsumption;
			base.ClientRPC(global::RpcTarget.Player("RPC_ReceiveQualityUpdate", msg.player), growableEntity);
		}
	}

	// Token: 0x04001119 RID: 4377
	public global::PlantProperties Properties;

	// Token: 0x0400111A RID: 4378
	public global::ItemDefinition SourceItemDef;

	// Token: 0x04001125 RID: 4389
	public float stageAge;

	// Token: 0x04001126 RID: 4390
	public global::GrowableGenes Genes = new global::GrowableGenes();

	// Token: 0x04001127 RID: 4391
	public const float startingHealth = 10f;

	// Token: 0x04001128 RID: 4392
	public const float artificalLightQuality = 1f;

	// Token: 0x04001129 RID: 4393
	public const float planterGroundModifierBase = 0.6f;

	// Token: 0x0400112A RID: 4394
	public const float fertilizerGroundModifierBonus = 0.4f;

	// Token: 0x0400112B RID: 4395
	public const float growthGeneSpeedMultiplier = 0.25f;

	// Token: 0x0400112C RID: 4396
	public const float waterGeneRequirementMultiplier = 0.1f;

	// Token: 0x0400112D RID: 4397
	public const float hardinessGeneModifierBonus = 0.2f;

	// Token: 0x0400112E RID: 4398
	public const float hardinessGeneTemperatureModifierBonus = 0.05f;

	// Token: 0x0400112F RID: 4399
	public const float baseYieldIncreaseMultiplier = 1f;

	// Token: 0x04001130 RID: 4400
	public const float yieldGeneBonusMultiplier = 0.25f;

	// Token: 0x04001131 RID: 4401
	public const float maxNonPlanterGroundQuality = 0.6f;

	// Token: 0x04001132 RID: 4402
	public const float deathRatePerQuality = 0.1f;

	// Token: 0x04001133 RID: 4403
	public global::TimeCachedValue<float> sunExposure;

	// Token: 0x04001134 RID: 4404
	public global::TimeCachedValue<float> artificialLightExposure;

	// Token: 0x04001135 RID: 4405
	public global::TimeCachedValue<float> artificialTemperatureExposure;

	// Token: 0x04001136 RID: 4406
	[Help("How many miliseconds to budget for processing growable quality updates per frame")]
	[ServerVar]
	public static float framebudgetms = 0.25f;

	// Token: 0x04001137 RID: 4407
	public const global::BaseEntity.Flags GodSpawn = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001138 RID: 4408
	public static global::GrowableEntity.GrowableEntityUpdateQueue growableEntityUpdateQueue = new global::GrowableEntity.GrowableEntityUpdateQueue();

	// Token: 0x04001139 RID: 4409
	public bool underWater;

	// Token: 0x0400113A RID: 4410
	public int seasons;

	// Token: 0x0400113B RID: 4411
	public int harvests;

	// Token: 0x0400113C RID: 4412
	public float terrainTypeValue;

	// Token: 0x0400113D RID: 4413
	public float yieldPool;

	// Token: 0x0400113E RID: 4414
	public global::PlanterBox planter;

	// Token: 0x020001F1 RID: 497
	public class GrowableEntityUpdateQueue : ObjectWorkQueue<global::GrowableEntity>
	{
		// Token: 0x06002248 RID: 8776 RVA: 0x000D4914 File Offset: 0x000D2B14
		protected override void RunJob(global::GrowableEntity entity)
		{
			if (!this.ShouldAdd(entity))
			{
				return;
			}
			entity.CalculateQualities_Water();
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x000D4928 File Offset: 0x000D2B28
		protected override bool ShouldAdd(global::GrowableEntity entity)
		{
			return base.ShouldAdd(entity) && entity.IsValid();
		}
	}
}
