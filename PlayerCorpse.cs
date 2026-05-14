using System;
using Facepunch;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000903 RID: 2307
public class PlayerCorpse : global::LootableCorpse
{
	// Token: 0x06004CE9 RID: 19689 RVA: 0x001BF15C File Offset: 0x001BD35C
	public bool IsBuoyant()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved6);
	}

	// Token: 0x170005D6 RID: 1494
	// (get) Token: 0x06004CEA RID: 19690 RVA: 0x001BF16C File Offset: 0x001BD36C
	// (set) Token: 0x06004CEB RID: 19691 RVA: 0x001BF174 File Offset: 0x001BD374
	public global::Ragdoll CorpseRagdollScript { get; private set; }

	// Token: 0x170005D7 RID: 1495
	// (get) Token: 0x06004CEC RID: 19692 RVA: 0x001BF180 File Offset: 0x001BD380
	public override bool CorpseIsRagdoll
	{
		get
		{
			return this.CorpseRagdollScript != null;
		}
	}

	// Token: 0x170005D8 RID: 1496
	// (get) Token: 0x06004CED RID: 19693 RVA: 0x001BF190 File Offset: 0x001BD390
	protected override float PositionTickRate
	{
		get
		{
			return 0.05f;
		}
	}

	// Token: 0x170005D9 RID: 1497
	// (get) Token: 0x06004CEE RID: 19694 RVA: 0x001BF198 File Offset: 0x001BD398
	protected override bool PositionTickFixedTime
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004CEF RID: 19695 RVA: 0x001BF19C File Offset: 0x001BD39C
	public override bool OnStartBeingLooted(global::BasePlayer baseEntity)
	{
		return ((!baseEntity.InSafeZone() && !this.InSafeZone()) || baseEntity.userID == this.playerSteamID) && base.OnStartBeingLooted(baseEntity);
	}

	// Token: 0x06004CF0 RID: 19696 RVA: 0x001BF1CC File Offset: 0x001BD3CC
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.buoyancy == null)
		{
			Debug.LogWarning("Player corpse has no buoyancy assigned, searching at runtime :" + base.name);
			this.buoyancy = base.GetComponent<global::Buoyancy>();
		}
		if (this.buoyancy != null)
		{
			this.buoyancy.SubmergedChanged = new Action<bool>(this.BuoyancyChanged);
			this.buoyancy.forEntity = this;
		}
		if (Rust.Application.isLoadingSave)
		{
			this.CorpseRagdollScript = base.GetComponent<global::Ragdoll>();
		}
		if (this.CorpseIsRagdoll)
		{
			this.CorpseRagdollScript.simOnServer = true;
			this.CorpseRagdollScript.ServerInit();
			base.InvokeRandomized(new Action(this.SleepCheck), 5f, 10f, UnityEngine.Random.Range(-1f, 1f));
		}
	}

	// Token: 0x06004CF1 RID: 19697 RVA: 0x001BF29C File Offset: 0x001BD49C
	public override void ServerInitCorpse(global::BaseEntity pr, Vector3 posOnDeah, Quaternion rotOnDeath, global::BasePlayer.PlayerFlags playerFlagsOnDeath, ModelState modelState)
	{
		this.parentEnt = pr;
		global::BasePlayer basePlayer = (global::BasePlayer)pr;
		this.CorpseRagdollScript = base.GetComponent<global::Ragdoll>();
		global::SpawnPointInstance component = base.GetComponent<global::SpawnPointInstance>();
		if (component != null)
		{
			this.spawnGroup = (component.parentSpawnPointUser as global::SpawnGroup);
		}
		Skeleton component2 = base.GetComponent<Skeleton>();
		if (component2 != null)
		{
			global::PlayerBonePosData.BonePosData bonePositionData = this.bonePosData.GetBonePositionData(playerFlagsOnDeath, modelState);
			if (bonePositionData != null)
			{
				component2.CopyFrom(bonePositionData.bonePositions, bonePositionData.boneRotations, true);
				component2.Bones[0].transform.localEulerAngles += bonePositionData.rootRotationOffset;
			}
		}
		if (this.CorpseIsRagdoll)
		{
			Quaternion rotation = ((playerFlagsOnDeath & global::BasePlayer.PlayerFlags.Sleeping) > (global::BasePlayer.PlayerFlags)0) ? Quaternion.identity : rotOnDeath;
			base.transform.SetPositionAndRotation(posOnDeah, rotation);
			return;
		}
		base.transform.SetPositionAndRotation(this.parentEnt.CenterPoint(), basePlayer.eyes.bodyRotation);
	}

	// Token: 0x06004CF2 RID: 19698 RVA: 0x001BF38C File Offset: 0x001BD58C
	public void BuoyancyChanged(bool isSubmerged)
	{
		if (this.IsBuoyant())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved6, isSubmerged, false, false);
		base.SendNetworkUpdate_Flags();
	}

	// Token: 0x06004CF3 RID: 19699 RVA: 0x001BF3AC File Offset: 0x001BD5AC
	public void BecomeActive()
	{
		if (!this.CorpseIsRagdoll)
		{
			return;
		}
		this.CorpseRagdollScript.BecomeActive();
		this.prevLocalPos = base.transform.localPosition;
	}

	// Token: 0x06004CF4 RID: 19700 RVA: 0x001BF3D4 File Offset: 0x001BD5D4
	public void BecomeInactive()
	{
		if (!this.CorpseIsRagdoll)
		{
			return;
		}
		this.CorpseRagdollScript.BecomeInactive();
	}

	// Token: 0x06004CF5 RID: 19701 RVA: 0x001BF3EC File Offset: 0x001BD5EC
	protected override void PushRagdoll(global::HitInfo info)
	{
		if (this.CorpseIsRagdoll)
		{
			this.BecomeActive();
			base.PushRigidbodies(this.CorpseRagdollScript.rigidbodies, info.HitPositionWorld, info.attackNormal);
			return;
		}
		base.PushRagdoll(info);
	}

	// Token: 0x06004CF6 RID: 19702 RVA: 0x001BF424 File Offset: 0x001BD624
	private void SleepCheck()
	{
		if (!this.CorpseIsRagdoll)
		{
			return;
		}
		if (this.CorpseRagdollScript.IsKinematic)
		{
			RaycastHit raycastHit;
			if (!global::GamePhysics.Trace(new Ray(base.CenterPoint(), Vector3.down), 0f, out raycastHit, 0.25f, -928830701, QueryTriggerInteraction.Ignore, this))
			{
				this.BecomeActive();
			}
		}
		else if (!this.rigidBody.IsSleeping() && !this.buoyancy.ShouldWake() && Vector3.SqrMagnitude(base.transform.localPosition - this.prevLocalPos) < 0.1f)
		{
			this.BecomeInactive();
		}
		this.prevLocalPos = base.transform.localPosition;
	}

	// Token: 0x06004CF7 RID: 19703 RVA: 0x001BF4D4 File Offset: 0x001BD6D4
	public override bool BuoyancySleep(bool inWater)
	{
		if (this.CorpseIsRagdoll)
		{
			if (!this.rigidBody.IsSleeping())
			{
				this.BecomeInactive();
			}
			return true;
		}
		return base.BuoyancySleep(inWater);
	}

	// Token: 0x06004CF8 RID: 19704 RVA: 0x001BF4FC File Offset: 0x001BD6FC
	public override bool BuoyancyWake()
	{
		if (this.CorpseIsRagdoll)
		{
			this.BecomeActive();
			return true;
		}
		return base.BuoyancyWake();
	}

	// Token: 0x06004CF9 RID: 19705 RVA: 0x001BF514 File Offset: 0x001BD714
	public override float AntiHackPadding()
	{
		return 0.9f;
	}

	// Token: 0x06004CFA RID: 19706 RVA: 0x001BF51C File Offset: 0x001BD71C
	private void OnPhysicsNeighbourChanged()
	{
		this.BecomeActive();
	}

	// Token: 0x06004CFB RID: 19707 RVA: 0x001BF524 File Offset: 0x001BD724
	public override void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
	}

	// Token: 0x06004CFC RID: 19708 RVA: 0x001BF528 File Offset: 0x001BD728
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.lootableCorpse != null)
		{
			info.msg.lootableCorpse.underwearSkin = this.underwearSkin;
			info.msg.lootableCorpse.paintballColor = this.paintballColor;
		}
		if (base.isServer && this.containers != null && this.containers.Length > 1 && !info.forDisk)
		{
			info.msg.storageBox = Pool.Get<StorageBox>();
			info.msg.storageBox.contents = this.containers[1].Save(true);
		}
	}

	// Token: 0x06004CFD RID: 19709 RVA: 0x001BF5C8 File Offset: 0x001BD7C8
	public override string Categorize()
	{
		return "playercorpse";
	}

	// Token: 0x04003A36 RID: 14902
	public global::Buoyancy buoyancy;

	// Token: 0x04003A37 RID: 14903
	public const global::BaseEntity.Flags Flag_Buoyant = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04003A38 RID: 14904
	public uint underwearSkin;

	// Token: 0x04003A39 RID: 14905
	public int paintballColor;

	// Token: 0x04003A3A RID: 14906
	public global::PlayerBonePosData bonePosData;

	// Token: 0x04003A3C RID: 14908
	public const global::BaseEntity.Flags BlockClothingRebuild = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04003A3D RID: 14909
	private Vector3 prevLocalPos;

	// Token: 0x04003A3E RID: 14910
	private const float SLEEP_CHECK_FREQUENCY = 10f;
}
