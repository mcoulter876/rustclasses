using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001F8 RID: 504
public class HeldEntity : global::BaseEntity
{
	// Token: 0x060022A6 RID: 8870 RVA: 0x000D6E1C File Offset: 0x000D501C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("HeldEntity.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x060022A7 RID: 8871 RVA: 0x000D6E5C File Offset: 0x000D505C
	public bool hostile
	{
		get
		{
			return this.hostileScore > 0f;
		}
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x060022A8 RID: 8872 RVA: 0x000D6E6C File Offset: 0x000D506C
	public virtual Transform MuzzleTransform
	{
		get
		{
			return null;
		}
	}

	// Token: 0x060022A9 RID: 8873 RVA: 0x000D6E70 File Offset: 0x000D5070
	public bool LightsOn()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved5);
	}

	// Token: 0x060022AA RID: 8874 RVA: 0x000D6E80 File Offset: 0x000D5080
	public bool IsDeployed()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved4);
	}

	// Token: 0x060022AB RID: 8875 RVA: 0x000D6E90 File Offset: 0x000D5090
	public bool HasShieldEquipped()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved13);
	}

	// Token: 0x060022AC RID: 8876 RVA: 0x000D6EA0 File Offset: 0x000D50A0
	public global::BasePlayer GetOwnerPlayer()
	{
		if (this.forcedOwner != null)
		{
			return this.forcedOwner;
		}
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (!parentEntity.IsValid())
		{
			return null;
		}
		global::BasePlayer basePlayer = parentEntity.ToPlayer();
		if (basePlayer == null)
		{
			return null;
		}
		if (basePlayer.IsDead())
		{
			return null;
		}
		return basePlayer;
	}

	// Token: 0x060022AD RID: 8877 RVA: 0x000D6EF0 File Offset: 0x000D50F0
	public bool TryGetOwnerPlayer(out global::BasePlayer ownerPlayer)
	{
		ownerPlayer = this.GetOwnerPlayer();
		return ownerPlayer != null;
	}

	// Token: 0x060022AE RID: 8878 RVA: 0x000D6F04 File Offset: 0x000D5104
	public Connection GetOwnerConnection()
	{
		global::BasePlayer ownerPlayer = this.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return null;
		}
		if (ownerPlayer.net == null)
		{
			return null;
		}
		return ownerPlayer.net.connection;
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x060022AF RID: 8879 RVA: 0x000D6F38 File Offset: 0x000D5138
	public virtual global::ItemModWearable WearableWhileEquipped
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700022B RID: 555
	// (get) Token: 0x060022B0 RID: 8880 RVA: 0x000D6F3C File Offset: 0x000D513C
	public virtual bool IsShield
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x060022B1 RID: 8881 RVA: 0x000D6F40 File Offset: 0x000D5140
	protected bool UsingInfiniteAmmoCheat
	{
		get
		{
			global::BasePlayer ownerPlayer = this.GetOwnerPlayer();
			return !(ownerPlayer == null) && (ownerPlayer.IsAdmin || ownerPlayer.IsDeveloper) && ownerPlayer.GetInfoBool("player.infiniteammo", false);
		}
	}

	// Token: 0x060022B2 RID: 8882 RVA: 0x000D6F7C File Offset: 0x000D517C
	public virtual void SetOwnerPlayer(global::BasePlayer player)
	{
		Assert.IsTrue(base.isServer, "Should be server!");
		Assert.IsTrue(player.isServer, "Player should be serverside!");
		base.gameObject.Identity(true);
		base.SetParent(player, this.handBone, false, false);
		if (!this.IsShield)
		{
			this.SetHeld(false);
		}
	}

	// Token: 0x060022B3 RID: 8883 RVA: 0x000D6FD4 File Offset: 0x000D51D4
	public virtual void ClearOwnerPlayer()
	{
		Assert.IsTrue(base.isServer, "Should be server!");
		this.SetHeld(false);
		base.SetParent(null, false, false);
	}

	// Token: 0x060022B4 RID: 8884 RVA: 0x000D6FF8 File Offset: 0x000D51F8
	public virtual void SetVisibleWhileHolstered(bool visible)
	{
		if (!this.holsterInfo.displayWhenHolstered)
		{
			return;
		}
		this.holsterVisible = visible;
		this.genericVisible = false;
		this.UpdateHeldItemVisibility();
	}

	// Token: 0x060022B5 RID: 8885 RVA: 0x000D701C File Offset: 0x000D521C
	public virtual void SetGenericVisible(bool wantsVis)
	{
		this.genericVisible = wantsVis;
		base.SetFlag(global::BaseEntity.Flags.Reserved8, wantsVis, false, true);
		this.UpdateHeldItemVisibility();
	}

	// Token: 0x060022B6 RID: 8886 RVA: 0x000D703C File Offset: 0x000D523C
	public uint GetBone(string bone)
	{
		return global::StringPool.Get(bone);
	}

	// Token: 0x060022B7 RID: 8887 RVA: 0x000D7044 File Offset: 0x000D5244
	public virtual void SetLightsOn(bool isOn)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved5, isOn, false, true);
	}

	// Token: 0x060022B8 RID: 8888 RVA: 0x000D7054 File Offset: 0x000D5254
	public void UpdateHeldItemVisibility()
	{
		bool flag = false;
		if (!this.genericVisible && this.GetOwnerPlayer())
		{
			bool flag2 = this.GetOwnerPlayer().GetHeldEntity() == this || this.IsShield;
			if (!ConVar.Server.showHolsteredItems && !flag2)
			{
				flag = this.UpdateVisiblity_Invis();
			}
			else if (flag2)
			{
				flag = this.UpdateVisibility_Hand();
			}
			else if (this.holsterVisible)
			{
				flag = this.UpdateVisiblity_Holster();
			}
			else
			{
				flag = this.UpdateVisiblity_Invis();
			}
		}
		else if (this.genericVisible)
		{
			flag = this.UpdateVisibility_GenericVis();
		}
		else if (!this.genericVisible)
		{
			flag = this.UpdateVisiblity_Invis();
		}
		if (flag)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x060022B9 RID: 8889 RVA: 0x000D70F8 File Offset: 0x000D52F8
	public bool UpdateVisibility_Hand()
	{
		if (this.currentVisState == global::HeldEntity.heldEntityVisState.Hand)
		{
			return false;
		}
		this.currentVisState = global::HeldEntity.heldEntityVisState.Hand;
		base.limitNetworking = false;
		base.SetFlag(global::BaseEntity.Flags.Disabled, false, false, true);
		base.SetParent(this.GetOwnerPlayer(), this.GetBone(this.handBone), false, false);
		return true;
	}

	// Token: 0x060022BA RID: 8890 RVA: 0x000D7144 File Offset: 0x000D5344
	public bool UpdateVisibility_GenericVis()
	{
		if (this.currentVisState == global::HeldEntity.heldEntityVisState.GenericVis)
		{
			return false;
		}
		this.currentVisState = global::HeldEntity.heldEntityVisState.GenericVis;
		base.limitNetworking = false;
		base.SetFlag(global::BaseEntity.Flags.Disabled, false, false, true);
		return true;
	}

	// Token: 0x060022BB RID: 8891 RVA: 0x000D716C File Offset: 0x000D536C
	public bool UpdateVisiblity_Holster()
	{
		if (this.currentVisState == global::HeldEntity.heldEntityVisState.Holster)
		{
			return false;
		}
		this.currentVisState = global::HeldEntity.heldEntityVisState.Holster;
		base.limitNetworking = false;
		base.SetFlag(global::BaseEntity.Flags.Disabled, false, false, true);
		base.SetParent(this.GetOwnerPlayer(), this.GetBone(this.holsterInfo.holsterBone), false, false);
		return true;
	}

	// Token: 0x060022BC RID: 8892 RVA: 0x000D71C0 File Offset: 0x000D53C0
	public bool UpdateVisiblity_Invis()
	{
		if (this.currentVisState == global::HeldEntity.heldEntityVisState.Invis)
		{
			return false;
		}
		this.currentVisState = global::HeldEntity.heldEntityVisState.Invis;
		base.SetParent(this.GetOwnerPlayer(), this.GetBone(this.handBone), false, false);
		base.limitNetworking = true;
		base.SetFlag(global::BaseEntity.Flags.Disabled, true, false, true);
		return true;
	}

	// Token: 0x060022BD RID: 8893 RVA: 0x000D720C File Offset: 0x000D540C
	public virtual void SetHeld(bool bHeld)
	{
		Assert.IsTrue(base.isServer, "Should be server!");
		bool flag = base.HasFlag(global::BaseEntity.Flags.Reserved4);
		base.SetFlag(global::BaseEntity.Flags.Reserved4, bHeld, false, true);
		if (!bHeld)
		{
			this.UpdateVisiblity_Invis();
		}
		if (flag || bHeld)
		{
			this.UpdateShieldState(bHeld && this.canBeUsedWithShield);
		}
		base.limitNetworking = !bHeld;
		base.SetFlag(global::BaseEntity.Flags.Disabled, !bHeld, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.OnHeldChanged();
	}

	// Token: 0x060022BE RID: 8894 RVA: 0x000D7288 File Offset: 0x000D5488
	public void UpdateShieldState(bool bHeld)
	{
		global::BasePlayer ownerPlayer = this.GetOwnerPlayer();
		if (ownerPlayer != null)
		{
			global::Item anyBackpack = ownerPlayer.inventory.GetAnyBackpack();
			global::ItemModShield itemModShield;
			if (this.canBeUsedWithShield && anyBackpack != null && anyBackpack.info.TryGetComponent<global::ItemModShield>(out itemModShield))
			{
				global::HeldEntity heldEntity = anyBackpack.GetHeldEntity() as global::HeldEntity;
				if (anyBackpack.isBroken)
				{
					bHeld = false;
				}
				if (heldEntity != null && bHeld)
				{
					heldEntity.UpdateVisibility_Hand();
					heldEntity.SetFlag(global::BaseEntity.Flags.Reserved4, true, false, true);
					base.SetFlag(global::BaseEntity.Flags.Reserved13, true, false, true);
					return;
				}
				if (heldEntity != null)
				{
					heldEntity.UpdateVisiblity_Holster();
					heldEntity.SetFlag(global::BaseEntity.Flags.Reserved4, false, false, true);
				}
				base.SetFlag(global::BaseEntity.Flags.Reserved13, false, false, true);
				return;
			}
			else
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved13, false, false, true);
			}
		}
	}

	// Token: 0x060022BF RID: 8895 RVA: 0x000D7358 File Offset: 0x000D5558
	public virtual void OnHeldChanged()
	{
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x060022C0 RID: 8896 RVA: 0x000D735C File Offset: 0x000D555C
	public virtual bool IsUsableByTurret
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060022C1 RID: 8897 RVA: 0x000D7360 File Offset: 0x000D5560
	public virtual bool CanBeUsedInWater()
	{
		return false;
	}

	// Token: 0x060022C2 RID: 8898 RVA: 0x000D7364 File Offset: 0x000D5564
	public virtual bool BlocksGestures()
	{
		return false;
	}

	// Token: 0x060022C3 RID: 8899 RVA: 0x000D7368 File Offset: 0x000D5568
	protected global::Item GetOwnerItem()
	{
		global::BasePlayer ownerPlayer = this.GetOwnerPlayer();
		if (ownerPlayer == null || ownerPlayer.inventory == null)
		{
			return null;
		}
		return ownerPlayer.inventory.FindItemByUID(this.ownerItemUID);
	}

	// Token: 0x060022C4 RID: 8900 RVA: 0x000D73A8 File Offset: 0x000D55A8
	public override global::Item GetItem()
	{
		return this.GetOwnerItem();
	}

	// Token: 0x060022C5 RID: 8901 RVA: 0x000D73B0 File Offset: 0x000D55B0
	public global::ItemDefinition GetOwnerItemDefinition()
	{
		global::Item ownerItem = this.GetOwnerItem();
		if (ownerItem == null)
		{
			Debug.LogWarning("GetOwnerItem - null!", this);
			return null;
		}
		return ownerItem.info;
	}

	// Token: 0x060022C6 RID: 8902 RVA: 0x000D73DC File Offset: 0x000D55DC
	public virtual void CollectedForCrafting(global::Item item, global::BasePlayer crafter)
	{
	}

	// Token: 0x060022C7 RID: 8903 RVA: 0x000D73E0 File Offset: 0x000D55E0
	public virtual void ReturnedFromCancelledCraft(global::Item item, global::BasePlayer crafter)
	{
	}

	// Token: 0x060022C8 RID: 8904 RVA: 0x000D73E4 File Offset: 0x000D55E4
	public virtual void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
	}

	// Token: 0x060022C9 RID: 8905 RVA: 0x000D73E8 File Offset: 0x000D55E8
	public virtual void SetupHeldEntity(global::Item item)
	{
		this.ownerItemUID = item.uid;
		this.InitOwnerPlayer();
	}

	// Token: 0x060022CA RID: 8906 RVA: 0x000D73FC File Offset: 0x000D55FC
	public global::Item GetCachedItem()
	{
		return this.cachedItem;
	}

	// Token: 0x060022CB RID: 8907 RVA: 0x000D7404 File Offset: 0x000D5604
	public void OnItemChanged(global::Item item)
	{
		this.cachedItem = item;
	}

	// Token: 0x060022CC RID: 8908 RVA: 0x000D7410 File Offset: 0x000D5610
	public override void PostServerLoad()
	{
		this.InitOwnerPlayer();
	}

	// Token: 0x060022CD RID: 8909 RVA: 0x000D7418 File Offset: 0x000D5618
	private void InitOwnerPlayer()
	{
		global::BasePlayer ownerPlayer = this.GetOwnerPlayer();
		if (ownerPlayer != null)
		{
			this.SetOwnerPlayer(ownerPlayer);
			return;
		}
		this.ClearOwnerPlayer();
	}

	// Token: 0x060022CE RID: 8910 RVA: 0x000D7444 File Offset: 0x000D5644
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.heldEntity = Facepunch.Pool.Get<ProtoBuf.HeldEntity>();
		info.msg.heldEntity.itemUID = this.ownerItemUID;
	}

	// Token: 0x060022CF RID: 8911 RVA: 0x000D7474 File Offset: 0x000D5674
	public void DestroyThis()
	{
		global::Item ownerItem = this.GetOwnerItem();
		if (ownerItem != null)
		{
			ownerItem.Remove(0f);
		}
	}

	// Token: 0x060022D0 RID: 8912 RVA: 0x000D7498 File Offset: 0x000D5698
	protected bool HasItemAmount()
	{
		global::Item ownerItem = this.GetOwnerItem();
		return ownerItem != null && ownerItem.amount > 0;
	}

	// Token: 0x060022D1 RID: 8913 RVA: 0x000D74BC File Offset: 0x000D56BC
	protected bool UseItemAmount(int iAmount, bool reduceItemOwnership = true)
	{
		if (iAmount <= 0)
		{
			return true;
		}
		global::Item ownerItem = this.GetOwnerItem();
		if (ownerItem == null)
		{
			this.DestroyThis();
			return true;
		}
		ownerItem.amount -= iAmount;
		ownerItem.MarkDirty();
		if (reduceItemOwnership)
		{
			ownerItem.ReduceItemOwnership(iAmount);
		}
		if (ownerItem.amount <= 0)
		{
			this.DestroyThis();
			return true;
		}
		return false;
	}

	// Token: 0x060022D2 RID: 8914 RVA: 0x000D7514 File Offset: 0x000D5714
	public virtual void ServerUse(float damageModifier = 1f, float speedModifier = 1f, Matrix4x4? originOverride = null, bool useBulletThickness = true)
	{
	}

	// Token: 0x060022D3 RID: 8915 RVA: 0x000D7518 File Offset: 0x000D5718
	public virtual void ServerTick(global::BasePlayer byPlayer)
	{
	}

	// Token: 0x060022D4 RID: 8916 RVA: 0x000D751C File Offset: 0x000D571C
	public virtual bool IsInstrument()
	{
		return false;
	}

	// Token: 0x060022D5 RID: 8917 RVA: 0x000D7520 File Offset: 0x000D5720
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.heldEntity != null)
		{
			this.ownerItemUID = info.msg.heldEntity.itemUID;
		}
	}

	// Token: 0x060022D6 RID: 8918 RVA: 0x000D754C File Offset: 0x000D574C
	public void SendPunch(Vector3 amount, float duration)
	{
		base.ClientRPC(global::RpcTarget.Player("CL_Punch", this.GetOwnerPlayer()), amount, duration);
	}

	// Token: 0x0400117D RID: 4477
	private static int param_deploy = Animator.StringToHash("deploy");

	// Token: 0x0400117E RID: 4478
	public Animator worldModelAnimator;

	// Token: 0x0400117F RID: 4479
	public global::SoundDefinition thirdPersonDeploySound;

	// Token: 0x04001180 RID: 4480
	public global::SoundDefinition thirdPersonAimSound;

	// Token: 0x04001181 RID: 4481
	public global::SoundDefinition thirdPersonAimEndSound;

	// Token: 0x04001182 RID: 4482
	public const global::BaseEntity.Flags Flag_ForceVisible = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04001183 RID: 4483
	[Header("Held Entity")]
	public string handBone = "r_prop";

	// Token: 0x04001184 RID: 4484
	public AnimatorOverrideController HoldAnimationOverride;

	// Token: 0x04001185 RID: 4485
	public bool isBuildingTool;

	// Token: 0x04001186 RID: 4486
	public bool canBeUsedWithShield;

	// Token: 0x04001187 RID: 4487
	public global::BasePlayer forcedOwner;

	// Token: 0x04001188 RID: 4488
	public bool useOwnerForward = true;

	// Token: 0x04001189 RID: 4489
	public global::HeldEntity.HolsterInfo holsterInfo;

	// Token: 0x0400118A RID: 4490
	[Header("Hostility")]
	public float hostileScore;

	// Token: 0x0400118B RID: 4491
	[Header("Camera")]
	public global::BasePlayer.CameraMode HeldCameraMode;

	// Token: 0x0400118C RID: 4492
	public Vector3 FirstPersonArmOffset;

	// Token: 0x0400118D RID: 4493
	public Vector3 FirstPersonArmRotation;

	// Token: 0x0400118E RID: 4494
	[Range(0f, 1f)]
	public float FirstPersonRotationStrength = 1f;

	// Token: 0x0400118F RID: 4495
	public bool holsterVisible;

	// Token: 0x04001190 RID: 4496
	public bool genericVisible;

	// Token: 0x04001191 RID: 4497
	private global::HeldEntity.heldEntityVisState currentVisState;

	// Token: 0x04001192 RID: 4498
	public ItemId ownerItemUID;

	// Token: 0x04001193 RID: 4499
	private global::Item cachedItem;

	// Token: 0x020001F9 RID: 505
	[Serializable]
	public class HolsterInfo
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060022D9 RID: 8921 RVA: 0x000D75A4 File Offset: 0x000D57A4
		public Quaternion holsterRotationOffsetQ
		{
			get
			{
				if (!(this.holsterRotationOffset == Vector3.zero))
				{
					return Quaternion.Euler(this.holsterRotationOffset);
				}
				return Quaternion.identity;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060022DA RID: 8922 RVA: 0x000D75CC File Offset: 0x000D57CC
		public Quaternion backpackHolsterRotationOffsetQ
		{
			get
			{
				if (!(this.backpackHolsterRotationOffset == Vector3.zero))
				{
					return Quaternion.Euler(this.backpackHolsterRotationOffset);
				}
				return Quaternion.identity;
			}
		}

		// Token: 0x04001194 RID: 4500
		public global::HeldEntity.HolsterInfo.HolsterSlot slot;

		// Token: 0x04001195 RID: 4501
		public global::HeldEntity.HolsterInfo.BackpackSlot backpackSlot;

		// Token: 0x04001196 RID: 4502
		public bool displayWhenHolstered;

		// Token: 0x04001197 RID: 4503
		public string holsterBone = "spine3";

		// Token: 0x04001198 RID: 4504
		public Vector3 holsterOffset;

		// Token: 0x04001199 RID: 4505
		public Vector3 holsterRotationOffset;

		// Token: 0x0400119A RID: 4506
		public Vector3 backpackHolsterOffset;

		// Token: 0x0400119B RID: 4507
		public Vector3 backpackHolsterRotationOffset;

		// Token: 0x020001FA RID: 506
		public enum HolsterSlot
		{
			// Token: 0x0400119D RID: 4509
			BACK,
			// Token: 0x0400119E RID: 4510
			RIGHT_THIGH,
			// Token: 0x0400119F RID: 4511
			LEFT_THIGH,
			// Token: 0x040011A0 RID: 4512
			BACK_SHIELD
		}

		// Token: 0x020001FB RID: 507
		public enum BackpackSlot
		{
			// Token: 0x040011A2 RID: 4514
			LEFT,
			// Token: 0x040011A3 RID: 4515
			RIGHT
		}
	}

	// Token: 0x020001FC RID: 508
	public static class HeldEntityFlags
	{
		// Token: 0x040011A4 RID: 4516
		public const global::BaseEntity.Flags Deployed = global::BaseEntity.Flags.Reserved4;

		// Token: 0x040011A5 RID: 4517
		public const global::BaseEntity.Flags LightsOn = global::BaseEntity.Flags.Reserved5;

		// Token: 0x040011A6 RID: 4518
		public const global::BaseEntity.Flags ShieldEquipped = global::BaseEntity.Flags.Reserved13;
	}

	// Token: 0x020001FD RID: 509
	public enum heldEntityVisState
	{
		// Token: 0x040011A8 RID: 4520
		UNSET,
		// Token: 0x040011A9 RID: 4521
		Invis,
		// Token: 0x040011AA RID: 4522
		Hand,
		// Token: 0x040011AB RID: 4523
		Holster,
		// Token: 0x040011AC RID: 4524
		GenericVis
	}
}
