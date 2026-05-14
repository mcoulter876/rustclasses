using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200015D RID: 349
public class BoatBuildingBlock : global::BuildingBlock, global::IPlacementDirectionProvider
{
	// Token: 0x06001AC5 RID: 6853 RVA: 0x000A0194 File Offset: 0x0009E394
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BoatBuildingBlock.OnRpcMessage", 0))
		{
			if (rpc == 2419844654U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_WantsPushParentBoat ");
				}
				using (TimeWarning.New("RPC_WantsPushParentBoat", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2419844654U, "RPC_WantsPushParentBoat", this, player, 5f, false))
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
							this.RPC_WantsPushParentBoat(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_WantsPushParentBoat", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000196 RID: 406
	// (get) Token: 0x06001AC6 RID: 6854 RVA: 0x000A0348 File Offset: 0x0009E548
	public override bool AlsoVisCheckParent
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001AC7 RID: 6855 RVA: 0x000A034C File Offset: 0x0009E54C
	public override bool HasAnySlot()
	{
		return false;
	}

	// Token: 0x06001AC8 RID: 6856 RVA: 0x000A0350 File Offset: 0x0009E550
	public Vector3 GetDismountCheckStart()
	{
		return base.transform.position + Vector3.up * 1f;
	}

	// Token: 0x06001AC9 RID: 6857 RVA: 0x000A0374 File Offset: 0x0009E574
	public List<Vector3> GetSnapForwardDirections()
	{
		return this.CachedLocalSnapCardinalDirections;
	}

	// Token: 0x06001ACA RID: 6858 RVA: 0x000A037C File Offset: 0x0009E57C
	public bool IsFullyInsideOBB(OBB otherOBB)
	{
		OBB obb = this.WorldSpaceBounds();
		return otherOBB.Contains(obb.GetPoint(-1f, 0f, -1f)) && otherOBB.Contains(obb.GetPoint(1f, 0f, -1f)) && otherOBB.Contains(obb.GetPoint(1f, 0f, 1f)) && otherOBB.Contains(obb.GetPoint(-1f, 0f, 1f));
	}

	// Token: 0x06001ACB RID: 6859 RVA: 0x000A0418 File Offset: 0x0009E618
	public override float MaxHealth()
	{
		if (this.maxHealthOverride > 0f)
		{
			return this.maxHealthOverride;
		}
		return this.ContributingHealth;
	}

	// Token: 0x06001ACC RID: 6860 RVA: 0x000A0434 File Offset: 0x0009E634
	public override bool Interactable()
	{
		return this.parentEntity.Get(base.isServer) == null;
	}

	// Token: 0x06001ACD RID: 6861 RVA: 0x000A0450 File Offset: 0x0009E650
	public void SwitchToVehicle(bool loading)
	{
		if (!loading)
		{
			this.damageTaken = 0f;
		}
		if (this.currentSkin == null)
		{
			base.UpdateSkin(true);
		}
	}

	// Token: 0x06001ACE RID: 6862 RVA: 0x000A0478 File Offset: 0x0009E678
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		global::BaseEntity baseEntity = this.parentEntity.Get(base.isServer);
		if (baseEntity != null)
		{
			global::PlayerBoat playerBoat = baseEntity as global::PlayerBoat;
			if (playerBoat != null)
			{
				playerBoat.OnSubChildAdded(child);
			}
		}
	}

	// Token: 0x06001ACF RID: 6863 RVA: 0x000A04B8 File Offset: 0x0009E6B8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && info.fromDisk && !global::PlayerBoat.IsChildOfFinishedPlayerBoat(this))
		{
			this.DisableParentTrigger();
		}
		if (info.msg.boatBuildingBlock != null)
		{
			this.damageTaken = info.msg.boatBuildingBlock.damageTaken;
		}
	}

	// Token: 0x06001AD0 RID: 6864 RVA: 0x000A0510 File Offset: 0x0009E710
	public override void ServerInit()
	{
		base.ServerInit();
		if (!Rust.Application.isLoadingSave)
		{
			this.DisableParentTrigger();
		}
		base.SetMaxHealth(this.ContributingHealth);
		base.SetHealthToMax();
	}

	// Token: 0x06001AD1 RID: 6865 RVA: 0x000A0538 File Offset: 0x0009E738
	private void DisableParentTrigger()
	{
		this.EnsurePopulatedTriggersList();
		foreach (global::TriggerParent triggerParent in this.parentTriggers)
		{
			triggerParent.gameObject.SetActive(false);
		}
	}

	// Token: 0x06001AD2 RID: 6866 RVA: 0x000A0594 File Offset: 0x0009E794
	private void EnsurePopulatedTriggersList()
	{
		List<global::TriggerParent> list = this.parentTriggers;
		if (list != null && list.Count > 0)
		{
			bool flag = false;
			using (List<global::TriggerParent>.Enumerator enumerator = this.parentTriggers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == null)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return;
			}
		}
		global::BoatConstructionSkin boatConstructionSkin = this.currentSkin as global::BoatConstructionSkin;
		Debug.Assert(boatConstructionSkin);
		if (this.parentTriggers == null)
		{
			this.parentTriggers = new List<global::TriggerParent>();
		}
		this.parentTriggers.Clear();
		if (boatConstructionSkin.parentTrigger)
		{
			this.parentTriggers.Add(boatConstructionSkin.parentTrigger);
		}
		using (List<GameObject>.Enumerator enumerator2 = boatConstructionSkin.conditionals.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				global::BoatConstructionSkin boatConstructionSkin2;
				if (enumerator2.Current.TryGetComponent<global::BoatConstructionSkin>(out boatConstructionSkin2) && boatConstructionSkin2.parentTrigger)
				{
					this.parentTriggers.Add(boatConstructionSkin2.parentTrigger);
				}
			}
		}
	}

	// Token: 0x06001AD3 RID: 6867 RVA: 0x000A06BC File Offset: 0x0009E8BC
	public List<global::TriggerParent> SetTriggerParent(global::PlayerBoat boat)
	{
		global::BoatConstructionSkin boatConstructionSkin = this.currentSkin as global::BoatConstructionSkin;
		Debug.Assert(boatConstructionSkin);
		global::TriggerHurtNotChild hurtTrigger = boatConstructionSkin.hurtTrigger;
		if (hurtTrigger)
		{
			hurtTrigger.SetSourceEntity(boat);
		}
		this.EnsurePopulatedTriggersList();
		foreach (global::TriggerParent triggerParent in this.parentTriggers)
		{
			triggerParent.gameObject.SetActive(true);
		}
		this.originalTriggerParents = new List<Transform>(this.parentTriggers.Count);
		for (int i = 0; i < this.parentTriggers.Count; i++)
		{
			this.originalTriggerParents.Add((this.parentTriggers[i] != null) ? this.parentTriggers[i].transform.parent : null);
		}
		foreach (global::TriggerParent triggerParent2 in this.parentTriggers)
		{
			triggerParent2.transform.SetParent(boat.transform);
			triggerParent2.associatedMountable = boat;
		}
		return this.parentTriggers;
	}

	// Token: 0x06001AD4 RID: 6868 RVA: 0x000A0800 File Offset: 0x0009EA00
	public void ResetTriggerParent()
	{
		Debug.Assert(this.parentTriggers.Count == this.originalTriggerParents.Count);
		for (int i = 0; i < this.parentTriggers.Count; i++)
		{
			this.parentTriggers[i].transform.SetParent(this.originalTriggerParents[i]);
			this.parentTriggers[i].gameObject.SetActive(false);
		}
		global::BoatConstructionSkin boatConstructionSkin = this.currentSkin as global::BoatConstructionSkin;
		global::TriggerHurtNotChild triggerHurtNotChild = (boatConstructionSkin != null) ? boatConstructionSkin.hurtTrigger : null;
		if (triggerHurtNotChild)
		{
			triggerHurtNotChild.ClearSourceEntity();
		}
	}

	// Token: 0x06001AD5 RID: 6869 RVA: 0x000A08A0 File Offset: 0x0009EAA0
	public override void Hurt(global::HitInfo info)
	{
		global::PlayerBoat parentPlayerBoat = global::PlayerBoat.GetParentPlayerBoat(this, false);
		if (global::BoatBuildingBlock.ForwardDamageToParentBoat && parentPlayerBoat != null)
		{
			parentPlayerBoat.OnBuildingBlockHurt(this, info);
			return;
		}
		base.Hurt(info);
	}

	// Token: 0x06001AD6 RID: 6870 RVA: 0x000A08D8 File Offset: 0x0009EAD8
	public void RecordDamageTaken(float amount)
	{
		this.damageTaken += Mathf.Abs(amount);
	}

	// Token: 0x06001AD7 RID: 6871 RVA: 0x000A08F0 File Offset: 0x0009EAF0
	[global::BaseEntity.RPC_Server.MaxDistance(5f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_WantsPushParentBoat(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		global::PlayerBoat parentPlayerBoat = global::PlayerBoat.GetParentPlayerBoat(this, false);
		if (parentPlayerBoat == null)
		{
			return;
		}
		parentPlayerBoat.RPC_WantsPush(msg);
	}

	// Token: 0x06001AD8 RID: 6872 RVA: 0x000A0928 File Offset: 0x0009EB28
	public override void AdminKill()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity != null)
		{
			parentEntity.AdminKill();
		}
	}

	// Token: 0x06001AD9 RID: 6873 RVA: 0x000A094C File Offset: 0x0009EB4C
	public override void DoRepair(global::BasePlayer player)
	{
		if (global::PlayerBoat.IsChildOfFinishedPlayerBoat(this) && !global::PlayerBoat.HammerRepairEnabled)
		{
			return;
		}
		base.DoRepair(player);
	}

	// Token: 0x06001ADA RID: 6874 RVA: 0x000A0968 File Offset: 0x0009EB68
	public override bool ShouldRepairViaParent()
	{
		return global::PlayerBoat.HammerRepairEnabled && global::PlayerBoat.GetParentPlayerBoat(this, false) != null;
	}

	// Token: 0x06001ADB RID: 6875 RVA: 0x000A0980 File Offset: 0x0009EB80
	public override global::BaseCombatEntity GetRepairableParent()
	{
		return global::PlayerBoat.GetParentPlayerBoat(this, false);
	}

	// Token: 0x06001ADC RID: 6876 RVA: 0x000A098C File Offset: 0x0009EB8C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.boatBuildingBlock = Facepunch.Pool.Get<ProtoBuf.BoatBuildingBlock>();
			info.msg.boatBuildingBlock.damageTaken = this.damageTaken;
		}
	}

	// Token: 0x06001ADD RID: 6877 RVA: 0x000A09C4 File Offset: 0x0009EBC4
	public override void OnHealthChanged(float oldvalue, float newvalue)
	{
		if (!base.isServer)
		{
			return;
		}
		if (Mathf.RoundToInt(oldvalue) == Mathf.RoundToInt(newvalue))
		{
			return;
		}
		if (this.SendNetworkUpdateOnHealthChanged)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.UpdateDistance);
		}
	}

	// Token: 0x06001ADE RID: 6878 RVA: 0x000A09F0 File Offset: 0x0009EBF0
	public override bool HasDemolishPrivilege(global::BasePlayer player)
	{
		if (global::PlayerBoat.GetParentPlayerBoat(this, false) != null)
		{
			return false;
		}
		if (!base.isServer)
		{
			return false;
		}
		if (base.OwnerID == player.userID)
		{
			return true;
		}
		global::BoatBuildingStation forPlayer = global::BoatBuildingStation.GetForPlayer(player);
		return forPlayer != null && forPlayer.CanPlayerDemolish(player);
	}

	// Token: 0x04000BA4 RID: 2980
	public List<Transform> SnapCardinalDirections;

	// Token: 0x04000BA5 RID: 2981
	public List<Vector3> CachedLocalSnapCardinalDirections;

	// Token: 0x04000BA6 RID: 2982
	[ServerVar]
	public static bool ForwardDamageToParentBoat = true;

	// Token: 0x04000BA7 RID: 2983
	public bool ProvidesParentingTrigger;

	// Token: 0x04000BA8 RID: 2984
	public bool Hull;

	// Token: 0x04000BA9 RID: 2985
	public bool Floor;

	// Token: 0x04000BAA RID: 2986
	public float ContributingMass = 100f;

	// Token: 0x04000BAB RID: 2987
	public float ContributingHealth = 50f;

	// Token: 0x04000BAC RID: 2988
	public Transform[] DismountPoints;

	// Token: 0x04000BAD RID: 2989
	public float damageTaken;

	// Token: 0x04000BAE RID: 2990
	public ParticleSystem[] CardinalSplashFx = new ParticleSystem[0];

	// Token: 0x04000BAF RID: 2991
	public GameObject WaterDisplacement;

	// Token: 0x04000BB0 RID: 2992
	public bool SendNetworkUpdateOnHealthChanged = true;

	// Token: 0x04000BB1 RID: 2993
	private List<global::TriggerParent> parentTriggers;

	// Token: 0x04000BB2 RID: 2994
	private List<Transform> originalTriggerParents;
}
