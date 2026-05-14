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

// Token: 0x020001B4 RID: 436
public class DecayEntity : global::BaseCombatEntity
{
	// Token: 0x06001E9B RID: 7835 RVA: 0x000BE2CC File Offset: 0x000BC4CC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DecayEntity.OnRpcMessage", 0))
		{
			if (rpc == 2858062413U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoDemolish ");
				}
				using (TimeWarning.New("DoDemolish", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2858062413U, "DoDemolish", this, player, 3f, false))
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
							this.DoDemolish(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DoDemolish", true);
					}
				}
				return true;
			}
			if (rpc == 216608990U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoImmediateDemolish ");
				}
				using (TimeWarning.New("DoImmediateDemolish", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(216608990U, "DoImmediateDemolish", this, player, 3f, false))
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
							this.DoImmediateDemolish(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in DoImmediateDemolish", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x06001E9C RID: 7836 RVA: 0x000BE5E8 File Offset: 0x000BC7E8
	public global::Upkeep Upkeep
	{
		get
		{
			return this.upkeep;
		}
	}

	// Token: 0x06001E9D RID: 7837 RVA: 0x000BE5F0 File Offset: 0x000BC7F0
	public override void ResetState()
	{
		base.ResetState();
		this.buildingID = 0U;
		if (base.isServer)
		{
			this.decayTimer = 0f;
		}
	}

	// Token: 0x06001E9E RID: 7838 RVA: 0x000BE614 File Offset: 0x000BC814
	public void AttachToBuilding(uint id)
	{
		if (base.isServer)
		{
			global::BuildingManager.server.Remove(this);
			this.buildingID = id;
			global::BuildingManager.server.Add(this);
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06001E9F RID: 7839 RVA: 0x000BE644 File Offset: 0x000BC844
	public global::BuildingManager.Building GetBuilding()
	{
		if (base.isServer)
		{
			return global::BuildingManager.server.GetBuilding(this.buildingID);
		}
		return null;
	}

	// Token: 0x06001EA0 RID: 7840 RVA: 0x000BE660 File Offset: 0x000BC860
	public override global::BuildingPrivlidge GetBuildingPrivilege()
	{
		global::BuildingManager.Building building = this.GetBuilding();
		if (building != null)
		{
			global::BuildingPrivlidge dominatingBuildingPrivilege = building.GetDominatingBuildingPrivilege();
			if (dominatingBuildingPrivilege != null || this.CanReturnEmptyBuildingPrivilege())
			{
				return dominatingBuildingPrivilege;
			}
		}
		return base.GetBuildingPrivilege();
	}

	// Token: 0x06001EA1 RID: 7841 RVA: 0x000BE698 File Offset: 0x000BC898
	public virtual bool CanReturnEmptyBuildingPrivilege()
	{
		return false;
	}

	// Token: 0x06001EA2 RID: 7842 RVA: 0x000BE69C File Offset: 0x000BC89C
	public void CalculateUpkeepCostAmounts(List<global::ItemAmount> itemAmounts, float multiplier)
	{
		if (this.upkeep == null)
		{
			return;
		}
		float num = this.upkeep.upkeepMultiplier * multiplier;
		if (num == 0f)
		{
			return;
		}
		List<global::ItemAmount> list = this.BuildCost();
		if (list == null)
		{
			return;
		}
		foreach (global::ItemAmount itemAmount in list)
		{
			if (itemAmount.itemDef.category == global::ItemCategory.Resources)
			{
				float num2 = itemAmount.amount * num;
				bool flag = false;
				foreach (global::ItemAmount itemAmount2 in itemAmounts)
				{
					if (itemAmount2.itemDef == itemAmount.itemDef)
					{
						itemAmount2.amount += num2;
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					itemAmounts.Add(new global::ItemAmount(itemAmount.itemDef, num2));
				}
			}
		}
	}

	// Token: 0x06001EA3 RID: 7843 RVA: 0x000BE7B0 File Offset: 0x000BC9B0
	public override void ServerInit()
	{
		base.ServerInit();
		this.decayVariance = UnityEngine.Random.Range(0.95f, 1f);
		this.decay = global::PrefabAttribute.server.Find<global::Decay>(this.prefabID);
		this.decayPoints = global::PrefabAttribute.server.FindAll<global::DecayPoint>(this.prefabID);
		this.upkeep = global::PrefabAttribute.server.Find<global::Upkeep>(this.prefabID);
		global::BuildingManager.server.Add(this);
		if (!Rust.Application.isLoadingSave)
		{
			global::BuildingManager.server.CheckMerge(this);
		}
		this.lastDecayTick = UnityEngine.Time.time;
		if (this.IsDemolishSupported && (base.HasFlag(global::BaseEntity.Flags.Reserved2) || !Rust.Application.isLoadingSave))
		{
			this.StartBeingDemolishable();
		}
	}

	// Token: 0x06001EA4 RID: 7844 RVA: 0x000BE864 File Offset: 0x000BCA64
	public override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::BuildingManager.server.Remove(this);
		global::BuildingManager.server.CheckSplit(this);
	}

	// Token: 0x06001EA5 RID: 7845 RVA: 0x000BE884 File Offset: 0x000BCA84
	public override bool ShouldUseCastNoClipChecks()
	{
		return UnityEngine.Time.time - this.timePlaced <= 5f;
	}

	// Token: 0x06001EA6 RID: 7846 RVA: 0x000BE89C File Offset: 0x000BCA9C
	public virtual void AttachToBuilding(global::DecayEntity other)
	{
		if (other != null)
		{
			this.AttachToBuilding(other.buildingID);
			global::BuildingManager.server.CheckMerge(this);
			return;
		}
		global::BuildingBlock nearbyBuildingBlock = this.GetNearbyBuildingBlock();
		if (nearbyBuildingBlock)
		{
			this.AttachToBuilding(nearbyBuildingBlock.buildingID);
		}
	}

	// Token: 0x06001EA7 RID: 7847 RVA: 0x000BE8E8 File Offset: 0x000BCAE8
	public global::BuildingBlock GetNearbyBuildingBlock()
	{
		float num = float.MaxValue;
		global::BuildingBlock result = null;
		Vector3 position = base.PivotPoint();
		List<global::BuildingBlock> list = Facepunch.Pool.Get<List<global::BuildingBlock>>();
		global::Vis.Entities<global::BuildingBlock>(position, 1.5f, list, 2097152, QueryTriggerInteraction.Collide);
		for (int i = 0; i < list.Count; i++)
		{
			global::BuildingBlock buildingBlock = list[i];
			if (buildingBlock.isServer == base.isServer)
			{
				float num2 = buildingBlock.SqrDistance(position);
				if (!buildingBlock.grounded)
				{
					num2 += 1f;
				}
				if (num2 < num)
				{
					num = num2;
					result = buildingBlock;
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BuildingBlock>(ref list);
		return result;
	}

	// Token: 0x06001EA8 RID: 7848 RVA: 0x000BE97C File Offset: 0x000BCB7C
	public void ResetUpkeepTime()
	{
		this.upkeepTimer = 0f;
	}

	// Token: 0x06001EA9 RID: 7849 RVA: 0x000BE98C File Offset: 0x000BCB8C
	public void DecayTouch()
	{
		this.decayTimer = 0f;
	}

	// Token: 0x06001EAA RID: 7850 RVA: 0x000BE99C File Offset: 0x000BCB9C
	public void AddUpkeepTime(float time)
	{
		this.upkeepTimer -= time;
	}

	// Token: 0x06001EAB RID: 7851 RVA: 0x000BE9AC File Offset: 0x000BCBAC
	public float GetProtectedSeconds()
	{
		return Mathf.Max(0f, -this.upkeepTimer);
	}

	// Token: 0x06001EAC RID: 7852 RVA: 0x000BE9C0 File Offset: 0x000BCBC0
	public virtual float GetEntityDecayDuration()
	{
		return this.decay.GetDecayDuration(this);
	}

	// Token: 0x06001EAD RID: 7853 RVA: 0x000BE9D0 File Offset: 0x000BCBD0
	public virtual float GetEntityHealScale()
	{
		return this.decay.GetHealScale(this);
	}

	// Token: 0x06001EAE RID: 7854 RVA: 0x000BE9E0 File Offset: 0x000BCBE0
	public virtual float GetEntityDecayDelay()
	{
		return this.decay.GetDecayDelay(this);
	}

	// Token: 0x06001EAF RID: 7855 RVA: 0x000BE9F0 File Offset: 0x000BCBF0
	public virtual void DecayTick()
	{
		if (this.decay == null)
		{
			return;
		}
		float num = this.decay.GetDecayTickOverride();
		if (num == 0f)
		{
			num = ConVar.Decay.tick;
		}
		float num2 = UnityEngine.Time.time - this.lastDecayTick;
		if (num2 < num)
		{
			return;
		}
		this.OnDecay(this.decay, num2);
	}

	// Token: 0x06001EB0 RID: 7856 RVA: 0x000BEA48 File Offset: 0x000BCC48
	public virtual void OnDecay(global::Decay decay, float decayDeltaTime)
	{
		this.lastDecayTick = UnityEngine.Time.time;
		if (base.HasParent())
		{
			return;
		}
		if (!decay.ShouldDecay(this))
		{
			return;
		}
		float num = decayDeltaTime * ConVar.Decay.scale;
		if (ConVar.Decay.upkeep)
		{
			this.upkeepTimer += num;
			if (this.upkeepTimer > 0f)
			{
				global::BuildingPrivlidge buildingPrivilege = this.GetBuildingPrivilege();
				if (buildingPrivilege != null)
				{
					this.upkeepTimer -= buildingPrivilege.PurchaseUpkeepTime(this, Mathf.Max(this.upkeepTimer, 600f));
				}
			}
			if (this.upkeepTimer < 1f)
			{
				if (base.healthFraction < 1f && this.GetEntityHealScale() > 0f && base.SecondsSinceAttacked > 600f)
				{
					if (Interface.CallHook("OnDecayHeal", this) != null)
					{
						return;
					}
					float num2 = decayDeltaTime / this.GetEntityDecayDuration() * this.GetEntityHealScale();
					this.Heal(this.MaxHealth() * num2);
				}
				return;
			}
			this.upkeepTimer = 1f;
		}
		this.decayTimer += num;
		if (this.decayTimer < this.GetEntityDecayDelay())
		{
			return;
		}
		using (TimeWarning.New("DecayTick", 0))
		{
			float num3 = 1f;
			if (ConVar.Decay.upkeep)
			{
				if (!this.BypassInsideDecayMultiplier && !this.IsOutside())
				{
					num3 *= ConVar.Decay.upkeep_inside_decay_scale;
				}
			}
			else
			{
				for (int i = 0; i < this.decayPoints.Length; i++)
				{
					global::DecayPoint decayPoint = this.decayPoints[i];
					if (decayPoint.IsOccupied(this))
					{
						num3 -= decayPoint.protection;
					}
				}
			}
			if (Interface.CallHook("OnDecayDamage", this) != null)
			{
				return;
			}
			if (num3 > 0f)
			{
				float num4 = num / this.GetEntityDecayDuration() * this.MaxHealth();
				base.Hurt(num4 * num3 * this.decayVariance, Rust.DamageType.Decay, null, true);
			}
		}
	}

	// Token: 0x06001EB1 RID: 7857 RVA: 0x000BEC28 File Offset: 0x000BCE28
	public override void OnRepairFinished(global::BasePlayer player)
	{
		base.OnRepairFinished(player);
		this.DecayTouch();
	}

	// Token: 0x06001EB2 RID: 7858 RVA: 0x000BEC38 File Offset: 0x000BCE38
	public override void OnDied(global::HitInfo info)
	{
		if (this.debrisPrefab.isValid)
		{
			if (this.DebrisPositions != null && this.DebrisPositions.Length != 0)
			{
				foreach (global::DecayEntity.DebrisPosition debrisPosition in this.DebrisPositions)
				{
					this.SpawnDebris(debrisPosition.Position, Quaternion.Euler(debrisPosition.Rotation), debrisPosition.dropToTerrain);
				}
			}
			else
			{
				this.SpawnDebris(Vector3.zero, Quaternion.Euler(this.debrisRotationOffset), false);
			}
		}
		base.OnDied(info);
	}

	// Token: 0x06001EB3 RID: 7859 RVA: 0x000BECC0 File Offset: 0x000BCEC0
	private void SpawnDebris(Vector3 localPos, Quaternion rot, bool dropToTerrain)
	{
		if (Interface.CallHook("OnDebrisSpawn", this, localPos, rot, dropToTerrain) != null)
		{
			return;
		}
		Vector3 vector = base.transform.TransformPoint(localPos);
		RaycastHit raycastHit;
		if (dropToTerrain && UnityEngine.Physics.Raycast(vector, Vector3.down, out raycastHit, 6f, 8388608))
		{
			float num = vector.y - raycastHit.point.y;
			vector.y = raycastHit.point.y;
			localPos.y -= num;
		}
		List<global::DebrisEntity> list = Facepunch.Pool.Get<List<global::DebrisEntity>>();
		global::Vis.Entities<global::DebrisEntity>(vector, 0.1f, list, 256, QueryTriggerInteraction.Collide);
		if (list.Count > 0)
		{
			Facepunch.Pool.FreeUnmanaged<global::DebrisEntity>(ref list);
			return;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.debrisPrefab.resourcePath, base.transform.TransformPoint(localPos), base.transform.rotation * rot, true);
		if (baseEntity)
		{
			baseEntity.SetParent(this.parentEntity.Get(true), true, false);
			baseEntity.Spawn();
		}
		Facepunch.Pool.FreeUnmanaged<global::DebrisEntity>(ref list);
	}

	// Token: 0x170001CF RID: 463
	// (get) Token: 0x06001EB4 RID: 7860 RVA: 0x000BEDD4 File Offset: 0x000BCFD4
	public virtual bool BypassInsideDecayMultiplier
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x06001EB5 RID: 7861 RVA: 0x000BEDD8 File Offset: 0x000BCFD8
	public virtual bool AllowOnCargoShip
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001EB6 RID: 7862 RVA: 0x000BEDDC File Offset: 0x000BCFDC
	public override bool SupportsChildDeployables()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		return parentEntity != null && parentEntity.ForceDeployableSetParent();
	}

	// Token: 0x06001EB7 RID: 7863 RVA: 0x000BEE04 File Offset: 0x000BD004
	public override bool ForceDeployableSetParent()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		return parentEntity != null && parentEntity.ForceDeployableSetParent();
	}

	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x000BEE2C File Offset: 0x000BD02C
	public virtual bool IsDemolishSupported
	{
		get
		{
			return this.canBeDemolished;
		}
	}

	// Token: 0x06001EB9 RID: 7865 RVA: 0x000BEE34 File Offset: 0x000BD034
	public bool CanDemolish(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanDemolish", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.IsDemolishSupported && this.IsDemolishable() && this.HasDemolishPrivilege(player);
	}

	// Token: 0x06001EBA RID: 7866 RVA: 0x000BEE78 File Offset: 0x000BD078
	public bool IsDemolishable()
	{
		return ConVar.Server.pve || base.HasFlag(global::BaseEntity.Flags.Reserved2);
	}

	// Token: 0x06001EBB RID: 7867 RVA: 0x000BEE94 File Offset: 0x000BD094
	public virtual bool HasDemolishPrivilege(global::BasePlayer player)
	{
		return player.IsBuildingAuthed(base.transform.position, base.transform.rotation, this.bounds);
	}

	// Token: 0x06001EBC RID: 7868 RVA: 0x000BEEB8 File Offset: 0x000BD0B8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void DoDemolish(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.CanDemolish(msg.player))
		{
			return;
		}
		if (Interface.CallHook("OnStructureDemolish", this, msg.player, false) != null)
		{
			return;
		}
		global::StabilityEntity stabilityEntity = this as global::StabilityEntity;
		if (stabilityEntity != null)
		{
			Facepunch.Rust.Analytics.Azure.OnBuildingBlockDemolished(msg.player, stabilityEntity);
		}
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x06001EBD RID: 7869 RVA: 0x000BEF20 File Offset: 0x000BD120
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void DoImmediateDemolish(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!msg.player.IsAdmin)
		{
			return;
		}
		if (Interface.CallHook("OnStructureDemolish", this, msg.player, true) != null)
		{
			return;
		}
		global::StabilityEntity stabilityEntity = this as global::StabilityEntity;
		if (stabilityEntity != null)
		{
			Facepunch.Rust.Analytics.Azure.OnBuildingBlockDemolished(msg.player, stabilityEntity);
		}
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x06001EBE RID: 7870 RVA: 0x000BEF88 File Offset: 0x000BD188
	public void StopBeingDemolishable()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001EBF RID: 7871 RVA: 0x000BEFA0 File Offset: 0x000BD1A0
	public void StartBeingDemolishable()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		base.Invoke(new Action(this.StopBeingDemolishable), (float)global::DecayEntity.demolish_seconds);
	}

	// Token: 0x06001EC0 RID: 7872 RVA: 0x000BEFC8 File Offset: 0x000BD1C8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.decayEntity = Facepunch.Pool.Get<ProtoBuf.DecayEntity>();
		info.msg.decayEntity.buildingID = this.buildingID;
		if (info.forDisk)
		{
			info.msg.decayEntity.decayTimer = this.decayTimer;
			info.msg.decayEntity.upkeepTimer = this.upkeepTimer;
		}
	}

	// Token: 0x06001EC1 RID: 7873 RVA: 0x000BF038 File Offset: 0x000BD238
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.decayEntity != null)
		{
			this.decayTimer = info.msg.decayEntity.decayTimer;
			this.upkeepTimer = info.msg.decayEntity.upkeepTimer;
			if (this.buildingID != info.msg.decayEntity.buildingID)
			{
				this.AttachToBuilding(info.msg.decayEntity.buildingID);
				if (info.fromDisk)
				{
					global::BuildingManager.server.LoadBuildingID(this.buildingID);
				}
			}
		}
		if (info.fromDisk && this.IsDemolishSupported)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		}
	}

	// Token: 0x04000EE9 RID: 3817
	public static readonly Translate.Phrase CancelTitle = new Translate.Phrase("cancel", "Cancel");

	// Token: 0x04000EEA RID: 3818
	public static readonly Translate.Phrase CancelDesc = new Translate.Phrase("cancel_desc", "");

	// Token: 0x04000EEB RID: 3819
	public global::GameObjectRef debrisPrefab;

	// Token: 0x04000EEC RID: 3820
	public Vector3 debrisRotationOffset = Vector3.zero;

	// Token: 0x04000EED RID: 3821
	public global::DecayEntity.DebrisPosition[] DebrisPositions;

	// Token: 0x04000EEE RID: 3822
	[NonSerialized]
	public uint buildingID;

	// Token: 0x04000EEF RID: 3823
	public float timePlaced;

	// Token: 0x04000EF0 RID: 3824
	public float decayTimer;

	// Token: 0x04000EF1 RID: 3825
	public float upkeepTimer;

	// Token: 0x04000EF2 RID: 3826
	public global::Upkeep upkeep;

	// Token: 0x04000EF3 RID: 3827
	public global::Decay decay;

	// Token: 0x04000EF4 RID: 3828
	public global::DecayPoint[] decayPoints;

	// Token: 0x04000EF5 RID: 3829
	public float lastDecayTick;

	// Token: 0x04000EF6 RID: 3830
	public float decayVariance = 1f;

	// Token: 0x04000EF7 RID: 3831
	public static readonly Translate.Phrase DemolishTitle = new Translate.Phrase("demolish", "Demolish");

	// Token: 0x04000EF8 RID: 3832
	public static readonly Translate.Phrase DemolishDesc = new Translate.Phrase("demolish_desc", "Slowly and automatically dismantle this block");

	// Token: 0x04000EF9 RID: 3833
	[ServerVar]
	public static int demolish_seconds = 600;

	// Token: 0x04000EFA RID: 3834
	public const global::BaseEntity.Flags DemolishFlag = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04000EFB RID: 3835
	[Header("Demolish")]
	public bool canBeDemolished;

	// Token: 0x020001B5 RID: 437
	[Serializable]
	public struct DebrisPosition
	{
		// Token: 0x04000EFC RID: 3836
		public Vector3 Position;

		// Token: 0x04000EFD RID: 3837
		public Vector3 Rotation;

		// Token: 0x04000EFE RID: 3838
		public bool dropToTerrain;
	}
}
