using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002A6 RID: 678
public class Shield : global::HeldEntity
{
	// Token: 0x06002C58 RID: 11352 RVA: 0x0011962C File Offset: 0x0011782C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Shield.OnRpcMessage", 0))
		{
			if (rpc == 2238556937U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerToggleBlock ");
				}
				using (TimeWarning.New("ServerToggleBlock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2238556937U, "ServerToggleBlock", this, player, 10UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(2238556937U, "ServerToggleBlock", this, player, false))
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
							this.ServerToggleBlock(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ServerToggleBlock", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06002C59 RID: 11353 RVA: 0x001197F8 File Offset: 0x001179F8
	public override bool IsShield
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002C5A RID: 11354 RVA: 0x001197FC File Offset: 0x001179FC
	public bool IsBlocking()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved6);
	}

	// Token: 0x06002C5B RID: 11355 RVA: 0x0011980C File Offset: 0x00117A0C
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (base.isServer)
		{
			this.ServerSideAttack(info);
		}
	}

	// Token: 0x06002C5C RID: 11356 RVA: 0x00119824 File Offset: 0x00117A24
	public bool RaycastAgainstColliders(Ray r, float maxDistance)
	{
		RaycastHit raycastHit;
		return this.ShieldCollider != null && this.ShieldCollider.Raycast(r, out raycastHit, maxDistance);
	}

	// Token: 0x06002C5D RID: 11357 RVA: 0x00119850 File Offset: 0x00117A50
	public bool SphereCastAgainstColliders(Vector3 center, float radius)
	{
		return Vector3.Distance(base.ClosestPoint(center), center) <= radius;
	}

	// Token: 0x06002C5E RID: 11358 RVA: 0x00119868 File Offset: 0x00117A68
	public string GetHitMaterialString()
	{
		return this.ShieldCollider.sharedMaterial.GetName();
	}

	// Token: 0x06002C5F RID: 11359 RVA: 0x0011987C File Offset: 0x00117A7C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(10UL)]
	private void ServerToggleBlock(global::BaseEntity.RPCMessage msg)
	{
		bool flag = msg.read.Bit();
		this.serverWantsBlock = flag;
		if (this.shieldBlockTick == null)
		{
			this.shieldBlockTick = new Action(this.ShieldBlockTick);
		}
		if (!base.IsInvoking(this.shieldBlockTick))
		{
			base.InvokeRepeating(this.shieldBlockTick, 0f, 0f);
		}
	}

	// Token: 0x06002C60 RID: 11360 RVA: 0x001198DC File Offset: 0x00117ADC
	private void ServerSideAttack(global::HitInfo info)
	{
		global::Item item = this.GetItem();
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (this.IsBlocking() && ownerPlayer != null)
		{
			float num = info.damageTypes.Total();
			this.serverSideBlockPower = Mathf.Clamp(this.serverSideBlockPower + num / this.damageToLoseOneSecond, 0f, this.MaxBlockTime);
			base.ClientRPC(global::RpcTarget.Player("ClientUpdateShieldPowerTime", ownerPlayer), this.serverSideBlockPower / this.MaxBlockTime);
		}
		if (item != null)
		{
			this.Protection.Scale(info.damageTypes, 1f);
			info.HitBone = 0U;
			float num2 = info.damageTypes.Total();
			info.damageTypes.ScaleAll(Mathf.Clamp01(1f - this.DamageMitigationFactor));
			float amount = num2 - info.damageTypes.Total();
			if (ownerPlayer != null)
			{
				ownerPlayer.OnAttacked(info);
			}
			item.LoseCondition(amount);
		}
		bool arg = info.Weapon != null && info.Weapon is global::BaseMelee;
		if (ownerPlayer != null)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("ClientShieldHit", ownerPlayer), arg, (info.InitiatorPlayer != null) ? info.InitiatorPlayer.userID.Get() : 0UL);
		}
	}

	// Token: 0x06002C61 RID: 11361 RVA: 0x00119A24 File Offset: 0x00117C24
	private void DestroyShield()
	{
		List<global::BaseEntity> list = Facepunch.Pool.GetList<global::BaseEntity>();
		foreach (global::BaseEntity item in this.children)
		{
			list.Add(item);
		}
		foreach (global::BaseEntity baseEntity in list)
		{
			baseEntity.SetParent(null, true, false);
		}
		Facepunch.Pool.FreeList<global::BaseEntity>(ref list);
	}

	// Token: 0x06002C62 RID: 11362 RVA: 0x00119AC4 File Offset: 0x00117CC4
	public override float AntiHackPadding()
	{
		if (base.GetOwnerPlayer() != null && base.GetOwnerPlayer().IsBot)
		{
			return 3f;
		}
		return 0.75f;
	}

	// Token: 0x06002C63 RID: 11363 RVA: 0x00119AEC File Offset: 0x00117CEC
	public override void SetHeld(bool bHeld)
	{
		base.SetHeld(bHeld);
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer != null)
		{
			ownerPlayer.modelState.blocking = false;
		}
	}

	// Token: 0x06002C64 RID: 11364 RVA: 0x00119B1C File Offset: 0x00117D1C
	private void ShieldBlockTick()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (base.IsDisabled() || ownerPlayer == null)
		{
			return;
		}
		global::HeldEntity heldEntity = ownerPlayer.GetHeldEntity();
		if (heldEntity != this.tickingHeldEntity)
		{
			this.tickingHeldEntity = heldEntity;
			this.serverSideBlockPower = 0f;
		}
		if (this.serverWantsBlock)
		{
			if (!this.IsBlocking() && this.serverSideBlockPower < this.MaxBlockTime - this.MinBlockTime)
			{
				this.serverSideShieldBlockStarted = 0f;
				base.SetFlag(global::BaseEntity.Flags.Reserved6, true, false, true);
			}
		}
		else if (this.IsBlocking() && this.serverSideShieldBlockStarted > this.MinBlockTime)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
		}
		ownerPlayer.modelState.blocking = this.IsBlocking();
		if (this.IsBlocking())
		{
			this.lastBlockTime = UnityEngine.Time.realtimeSinceStartup;
		}
		bool flag = UnityEngine.Time.realtimeSinceStartup >= this.lastBlockTime + this.chargeDelay;
		this.serverSideBlockPower = Mathf.MoveTowards(this.serverSideBlockPower, this.IsBlocking() ? this.MaxBlockTime : (flag ? 0f : this.serverSideBlockPower), UnityEngine.Time.deltaTime);
		if (this.lastLocalPlayerUpdateTick > 0.5f)
		{
			base.ClientRPC(global::RpcTarget.Player("ClientUpdateShieldPowerTime", ownerPlayer), this.serverSideBlockPower / this.MaxBlockTime);
			this.lastLocalPlayerUpdateTick = 0f;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved6) && this.serverSideBlockPower >= this.MaxBlockTime && !global::Shield.InfiniteShieldBlock)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
		}
		if (!this.IsBlocking() && this.serverSideBlockPower <= 0f)
		{
			base.CancelInvoke(this.shieldBlockTick);
		}
	}

	// Token: 0x06002C65 RID: 11365 RVA: 0x00119CDC File Offset: 0x00117EDC
	public override void ServerTick(global::BasePlayer byPlayer)
	{
		base.ServerTick(byPlayer);
		if (base.IsDisabled())
		{
			return;
		}
		if (byPlayer.modelState != null)
		{
			Vector3 vector = byPlayer.modelState.localShieldPos;
			if (vector.IsNaNOrInfinity())
			{
				vector = Vector3.Lerp(global::Shield.MinimumLocalPosition, global::Shield.MaximumLocalPosition, 0.5f);
			}
			Vector3 vector2 = byPlayer.modelState.localShieldRot;
			if (vector2.IsNaNOrInfinity())
			{
				vector2 = Vector3.Lerp(global::Shield.MinimumLocalRotation, global::Shield.MaximumLocalRotation, 0.5f);
			}
			vector.x = Mathf.Clamp(vector.x, global::Shield.MinimumLocalPosition.x, global::Shield.MaximumLocalPosition.x);
			vector.y = Mathf.Clamp(vector.y, global::Shield.MinimumLocalPosition.y, global::Shield.MaximumLocalPosition.y);
			vector.z = Mathf.Clamp(vector.z, global::Shield.MinimumLocalPosition.z, global::Shield.MaximumLocalPosition.z);
			vector2.x = Mathf.Clamp(vector2.x, global::Shield.MinimumLocalRotation.x, global::Shield.MaximumLocalRotation.x);
			vector2.y = Mathf.Clamp(vector2.y, global::Shield.MinimumLocalRotation.y, global::Shield.MaximumLocalRotation.y);
			vector2.z = Mathf.Clamp(vector2.z, global::Shield.MinimumLocalRotation.z, global::Shield.MaximumLocalRotation.z);
			base.transform.SetLocalPositionAndRotation(vector, Quaternion.Euler(vector2));
		}
	}

	// Token: 0x06002C66 RID: 11366 RVA: 0x00119E4C File Offset: 0x0011804C
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer)
		{
			if (old.HasFlag(global::BaseEntity.Flags.Broken) != next.HasFlag(global::BaseEntity.Flags.Broken))
			{
				global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
				if (ownerPlayer != null)
				{
					global::HeldEntity heldEntity = ownerPlayer.GetHeldEntity();
					if (heldEntity != null)
					{
						heldEntity.UpdateShieldState(true);
					}
					if (next.HasFlag(global::BaseEntity.Flags.Broken))
					{
						this.DestroyShield();
						if (heldEntity != null)
						{
							heldEntity.UpdateShieldState(false);
						}
					}
				}
			}
			else if (old.HasFlag(global::BaseEntity.Flags.Reserved4) && !next.HasFlag(global::BaseEntity.Flags.Reserved4))
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
				this.serverWantsBlock = false;
			}
			if (old.HasFlag(global::BaseEntity.Flags.Reserved6) != next.HasFlag(global::BaseEntity.Flags.Reserved6))
			{
				this.SetColliderState(next.HasFlag(global::BaseEntity.Flags.Reserved6));
			}
		}
	}

	// Token: 0x06002C67 RID: 11367 RVA: 0x00119F7C File Offset: 0x0011817C
	public void SetColliderState(bool isBlocking)
	{
		if (this.sideShieldCollider)
		{
			this.sideShieldCollider.enabled = !isBlocking;
			this.ShieldCollider.enabled = isBlocking;
		}
	}

	// Token: 0x040018BE RID: 6334
	public const global::BaseEntity.Flags Blocking = global::BaseEntity.Flags.Reserved6;

	// Token: 0x040018BF RID: 6335
	public float DeployDelay = 1f;

	// Token: 0x040018C0 RID: 6336
	public global::ProtectionProperties Protection;

	// Token: 0x040018C1 RID: 6337
	[Range(0f, 1f)]
	public float DamageMitigationFactor;

	// Token: 0x040018C2 RID: 6338
	public Collider ShieldCollider;

	// Token: 0x040018C3 RID: 6339
	[Tooltip("This is the collider for the shield when not actively in use")]
	public Collider sideShieldCollider;

	// Token: 0x040018C4 RID: 6340
	public float MaxBlockTime = 4f;

	// Token: 0x040018C5 RID: 6341
	public float MinBlockTime = 1f;

	// Token: 0x040018C6 RID: 6342
	public float damageToLoseOneSecond = 50f;

	// Token: 0x040018C7 RID: 6343
	[Tooltip("How long after we stop blocking before we begin charging our block")]
	public float chargeDelay = 1f;

	// Token: 0x040018C8 RID: 6344
	public global::GameObjectRef MeleeLocalPlayerImpactFxPrefab;

	// Token: 0x040018C9 RID: 6345
	public global::GameObjectRef RangedLocalPlayerImpactFxPrefab;

	// Token: 0x040018CA RID: 6346
	private float lastBlockTime;

	// Token: 0x040018CB RID: 6347
	[ReplicatedVar]
	public static bool InfiniteShieldBlock = false;

	// Token: 0x040018CC RID: 6348
	private Action shieldBlockTick;

	// Token: 0x040018CD RID: 6349
	private bool serverWantsBlock;

	// Token: 0x040018CE RID: 6350
	private static Vector3 MaximumLocalPosition = new Vector3(0.39f, 1.62f, 0.41f);

	// Token: 0x040018CF RID: 6351
	private static Vector3 MinimumLocalPosition = new Vector3(-0.66f, 0.66f, -0.44f);

	// Token: 0x040018D0 RID: 6352
	private static Vector3 MaximumLocalRotation = new Vector3(360f, 360f, 360f);

	// Token: 0x040018D1 RID: 6353
	private static Vector3 MinimumLocalRotation = new Vector3(2.5f, 2.14f, 0.04f);

	// Token: 0x040018D2 RID: 6354
	private TimeSince serverSideShieldBlockStarted;

	// Token: 0x040018D3 RID: 6355
	private float serverSideBlockPower;

	// Token: 0x040018D4 RID: 6356
	private TimeSince lastLocalPlayerUpdateTick;

	// Token: 0x040018D5 RID: 6357
	private global::HeldEntity tickingHeldEntity;
}
