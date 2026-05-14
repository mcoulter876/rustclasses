using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x0200007E RID: 126
public class AttackHelicopterRockets : global::StorageContainer
{
	// Token: 0x06000E9E RID: 3742 RVA: 0x0004D684 File Offset: 0x0004B884
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("AttackHelicopterRockets.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x06000E9F RID: 3743 RVA: 0x0004D6C4 File Offset: 0x0004B8C4
	public bool CanFireRocket
	{
		get
		{
			return !this.IsReloading && this.timeSinceRocketFired >= this.timeBetweenRockets && this.GetRocketAmount() > 0;
		}
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x0004D6EC File Offset: 0x0004B8EC
	public bool IsReloading
	{
		get
		{
			return this.rocketsSinceReload >= this.rocketsPerReload && this.timeSinceRocketFired < this.reloadTime && this.GetRocketAmount() > 0;
		}
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x0004D71C File Offset: 0x0004B91C
	public bool CanFireFlare
	{
		get
		{
			return this.timeSinceFlareFired >= this.timeBetweenFlares && this.HasFlareAmmo();
		}
	}

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x0004D73C File Offset: 0x0004B93C
	private bool HasOwner
	{
		get
		{
			return this.owner != null;
		}
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x0004D74C File Offset: 0x0004B94C
	public override void InitShared()
	{
		base.InitShared();
		this.ResetFiringTimes();
	}

	// Token: 0x06000EA4 RID: 3748 RVA: 0x0004D75C File Offset: 0x0004B95C
	public int GetRocketAmount()
	{
		if (!base.isServer)
		{
			return 0;
		}
		if (this.preferredRocketType == global::AttackHelicopter.PreferredRocketType.HV)
		{
			return base.inventory.GetAmmoAmount(this.hvRocketDef);
		}
		if (this.preferredRocketType == global::AttackHelicopter.PreferredRocketType.Incendiary)
		{
			return base.inventory.GetAmmoAmount(this.incendiaryRocketDef);
		}
		return base.inventory.GetAmmoAmount(AmmoTypes.ROCKET);
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x0004D7B8 File Offset: 0x0004B9B8
	public bool HasFlareAmmo()
	{
		return base.isServer && base.inventory.HasAny(this.flareItemDef);
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x0004D7D8 File Offset: 0x0004B9D8
	public int GetAmmoBeforeReload()
	{
		int b = (this.rocketsSinceReload >= this.rocketsPerReload) ? this.rocketsSinceReload : (this.rocketsPerReload - this.rocketsSinceReload);
		return Mathf.Min(this.GetRocketAmount(), b);
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x0004D818 File Offset: 0x0004BA18
	public bool TryGetAmmoDef(out global::ItemDefinition ammoDef)
	{
		ammoDef = null;
		if (base.isServer)
		{
			List<global::Item> list = Pool.Get<List<global::Item>>();
			base.inventory.FindAmmo(list, AmmoTypes.ROCKET);
			if (list.Count > 0)
			{
				ammoDef = list[list.Count - 1].info;
			}
			Pool.Free<global::Item>(ref list, false);
		}
		return ammoDef != null;
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x0004D874 File Offset: 0x0004BA74
	public Vector3 MuzzleMidPoint()
	{
		return (this.rocketMuzzlePositions[1].position + this.rocketMuzzlePositions[0].position) * 0.5f;
	}

	// Token: 0x06000EA9 RID: 3753 RVA: 0x0004D8A0 File Offset: 0x0004BAA0
	public float GetMinRocketSpeed()
	{
		return this.owner.GetSpeed() + 2f;
	}

	// Token: 0x06000EAA RID: 3754 RVA: 0x0004D8B4 File Offset: 0x0004BAB4
	public Vector3 GetProjectedHitPos()
	{
		Vector3 vector = this.MuzzleMidPoint() + this.rocketMuzzlePositions[0].forward * 1f;
		Vector3 forward = this.owner.transform.forward;
		global::ItemDefinition itemDefinition;
		if (this.TryGetAmmoDef(out itemDefinition))
		{
			global::ItemModProjectile component = itemDefinition.GetComponent<global::ItemModProjectile>();
			global::ServerProjectile component2 = component.projectileObject.Get().GetComponent<global::ServerProjectile>();
			if (component != null && component2 != null)
			{
				float minRocketSpeed = this.GetMinRocketSpeed();
				float gravity = Physics.gravity.y * component2.gravityModifier;
				Vector3 vector2 = component2.initialVelocity + forward * component2.speed;
				if (minRocketSpeed > 0f)
				{
					float num = Vector3.Dot(vector2, forward) - minRocketSpeed;
					if (num < 0f)
					{
						vector2 += forward * -num;
					}
				}
				Vector3 result;
				if (global::Ballistics.TryGetPhysicsProjectileHitPos(vector, vector2.normalized, vector2.magnitude, gravity, out result, 1.5f, 0.5f, 32f, this.owner))
				{
					return result;
				}
			}
		}
		return vector + forward * 1000f;
	}

	// Token: 0x06000EAB RID: 3755 RVA: 0x0004D9D8 File Offset: 0x0004BBD8
	private void ResetFiringTimes()
	{
		this.timeSinceRocketFired = 9999f;
		this.timeSinceFlareFired = 9999f;
	}

	// Token: 0x06000EAC RID: 3756 RVA: 0x0004D9FC File Offset: 0x0004BBFC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.attackHeliRockets = Pool.Get<AttackHeliRockets>();
		info.msg.attackHeliRockets.totalAmmo = this.GetRocketAmount();
		info.msg.attackHeliRockets.hasFlares = this.HasFlareAmmo();
		info.msg.attackHeliRockets.rocketsSinceReload = this.rocketsSinceReload;
		info.msg.attackHeliRockets.preferredAmmoType = (int)this.preferredRocketType;
		global::ItemDefinition itemDefinition;
		if (this.TryGetAmmoDef(out itemDefinition))
		{
			info.msg.attackHeliRockets.ammoItemID = itemDefinition.itemid;
		}
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x0004DA98 File Offset: 0x0004BC98
	public override global::BasePlayer ToPlayer()
	{
		if (this.HasOwner)
		{
			return this.owner.GetPassenger();
		}
		return null;
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x0004DAB0 File Offset: 0x0004BCB0
	public override bool ItemFilter(global::Item item, int targetSlot)
	{
		global::AttackHelicopterRockets.<>c__DisplayClass37_0 CS$<>8__locals1;
		CS$<>8__locals1.item = item;
		CS$<>8__locals1.<>4__this = this;
		if (!base.ItemFilter(CS$<>8__locals1.item, targetSlot))
		{
			return false;
		}
		if (targetSlot == -1)
		{
			if (this.<ItemFilter>g__IsValidFlare|37_1(ref CS$<>8__locals1))
			{
				for (int i = 12; i < base.inventory.capacity; i++)
				{
					if (!base.inventory.SlotTaken(CS$<>8__locals1.item, i))
					{
						targetSlot = i;
						break;
					}
				}
			}
			else
			{
				if (!this.<ItemFilter>g__IsValidRocket|37_0(ref CS$<>8__locals1))
				{
					return false;
				}
				for (int j = 0; j < 12; j++)
				{
					if (!base.inventory.SlotTaken(CS$<>8__locals1.item, j))
					{
						targetSlot = j;
						break;
					}
				}
			}
		}
		if (targetSlot < 12)
		{
			return this.<ItemFilter>g__IsValidRocket|37_0(ref CS$<>8__locals1);
		}
		return this.<ItemFilter>g__IsValidFlare|37_1(ref CS$<>8__locals1);
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x0004DB6C File Offset: 0x0004BD6C
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		if (added)
		{
			this.rocketsSinceReload = 0;
			if (this.timeSinceFlareFired < this.timeBetweenFlares || this.timeSinceRocketFired < this.timeBetweenRockets)
			{
				this.ResetFiringTimes();
				base.ClientRPC(global::RpcTarget.NetworkGroup("ResetFiringTimes"));
			}
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x0004DBC8 File Offset: 0x0004BDC8
	public bool InputTick(global::AttackHelicopter.GunnerInputState input, global::BasePlayer gunner)
	{
		if (!this.owner.GunnerIsInGunnerView)
		{
			return false;
		}
		bool result = false;
		if (input.fire2)
		{
			result = this.TryFireRocket(gunner);
		}
		return result;
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x0004DBF8 File Offset: 0x0004BDF8
	public bool TryFireRocket(global::BasePlayer shooter)
	{
		if (!this.CanFireRocket)
		{
			return false;
		}
		if (this.owner == null)
		{
			return false;
		}
		if (this.owner.InSafeZone())
		{
			return false;
		}
		int num = this.leftSide ? 0 : 1;
		Vector3 position = this.rocketMuzzlePositions[num].position;
		Vector3 forward = this.rocketMuzzlePositions[num].forward;
		float minRocketSpeed = this.GetMinRocketSpeed();
		global::ServerProjectile serverProjectile;
		if (this.owner.TryFireProjectile(this, AmmoTypes.ROCKET, position, forward, shooter, 1f, minRocketSpeed, out serverProjectile))
		{
			global::Effect.server.Run(this.rocketFireTubeFX.resourcePath, this, global::StringPool.Get(this.rocketMuzzlePositions[num].name), Vector3.zero, Vector3.zero, null, true, null, 0, global::Effect.Type.Generic);
			this.leftSide = !this.leftSide;
			global::ItemDefinition itemDefinition;
			int arg = this.TryGetAmmoDef(out itemDefinition) ? itemDefinition.itemid : 0;
			this.timeSinceRocketFired = 0f;
			if (this.rocketsSinceReload < this.rocketsPerReload)
			{
				this.rocketsSinceReload++;
			}
			else
			{
				this.rocketsSinceReload = 1;
			}
			base.ClientRPC(global::RpcTarget.NetworkGroup("RPCRocketFired"), (short)this.GetRocketAmount(), arg, this.rocketsSinceReload);
			return true;
		}
		return false;
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x0004DD2C File Offset: 0x0004BF2C
	public bool TryFireFlare()
	{
		if (!this.CanFireFlare)
		{
			return false;
		}
		if (this.owner == null)
		{
			return false;
		}
		global::Item item;
		if (!base.inventory.TryTakeOne(this.flareItemDef.itemid, out item))
		{
			return false;
		}
		item.Remove(0f);
		this.timeSinceFlareFired = 0f;
		this.owner.LaunchFlare();
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPCFlareFired"), this.HasFlareAmmo());
		return true;
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x0004DDAC File Offset: 0x0004BFAC
	public void SetAmmoType(global::AttackHelicopter.PreferredRocketType type)
	{
		this.preferredRocketType = type;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x0004DDBC File Offset: 0x0004BFBC
	public void StartReload()
	{
		if (this.rocketsSinceReload == 0 || this.rocketsSinceReload == this.rocketsPerReload)
		{
			return;
		}
		if (this.GetRocketAmount() == 0)
		{
			return;
		}
		if (this.IsReloading)
		{
			return;
		}
		this.rocketsSinceReload = this.rocketsPerReload;
		global::ItemDefinition itemDefinition;
		int arg = this.TryGetAmmoDef(out itemDefinition) ? itemDefinition.itemid : 0;
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPCRocketFired"), (short)this.GetRocketAmount(), arg, this.rocketsSinceReload);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x0004DE68 File Offset: 0x0004C068
	[CompilerGenerated]
	private bool <ItemFilter>g__IsValidRocket|37_0(ref global::AttackHelicopterRockets.<>c__DisplayClass37_0 A_1)
	{
		return A_1.item.info == this.incendiaryRocketDef || A_1.item.info == this.hvRocketDef;
	}

	// Token: 0x06000EB7 RID: 3767 RVA: 0x0004DE9C File Offset: 0x0004C09C
	[CompilerGenerated]
	private bool <ItemFilter>g__IsValidFlare|37_1(ref global::AttackHelicopterRockets.<>c__DisplayClass37_0 A_1)
	{
		return A_1.item.info == this.flareItemDef;
	}

	// Token: 0x040002DC RID: 732
	[SerializeField]
	private Transform[] rocketMuzzlePositions;

	// Token: 0x040002DD RID: 733
	[SerializeField]
	private global::GameObjectRef rocketFireTubeFX;

	// Token: 0x040002DE RID: 734
	[SerializeField]
	public float timeBetweenRockets = 0.5f;

	// Token: 0x040002DF RID: 735
	[SerializeField]
	private float timeBetweenFlares = 30f;

	// Token: 0x040002E0 RID: 736
	[SerializeField]
	public float reloadTime = 8f;

	// Token: 0x040002E1 RID: 737
	[SerializeField]
	public int rocketsPerReload = 6;

	// Token: 0x040002E2 RID: 738
	[SerializeField]
	public global::ItemDefinition incendiaryRocketDef;

	// Token: 0x040002E3 RID: 739
	[SerializeField]
	public global::ItemDefinition hvRocketDef;

	// Token: 0x040002E4 RID: 740
	[SerializeField]
	private global::ItemDefinition flareItemDef;

	// Token: 0x040002E5 RID: 741
	[NonSerialized]
	public global::AttackHelicopter owner;

	// Token: 0x040002E6 RID: 742
	private const AmmoTypes ammoType = AmmoTypes.ROCKET;

	// Token: 0x040002E7 RID: 743
	public TimeSince timeSinceRocketFired;

	// Token: 0x040002E8 RID: 744
	private TimeSince timeSinceFlareFired;

	// Token: 0x040002E9 RID: 745
	[NonSerialized]
	public global::AttackHelicopter.PreferredRocketType preferredRocketType;

	// Token: 0x040002EA RID: 746
	private const float ROCKET_LAUNCH_OFFSET = 1f;

	// Token: 0x040002EB RID: 747
	private int rocketsSinceReload;

	// Token: 0x040002EC RID: 748
	private bool leftSide;
}
