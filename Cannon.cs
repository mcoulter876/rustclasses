using System;
using ConVar;
using JetBrains.Annotations;
using Network;
using Oxide.Core;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000173 RID: 371
public class Cannon : global::BallistaGun
{
	// Token: 0x06001C4F RID: 7247 RVA: 0x000ABA50 File Offset: 0x000A9C50
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Cannon.OnRpcMessage", 0))
		{
			if (rpc == 2658947749U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestLightFuse ");
				}
				using (TimeWarning.New("RequestLightFuse", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2658947749U, "RequestLightFuse", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2658947749U, "RequestLightFuse", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2658947749U, "RequestLightFuse", this, player, 3f, false))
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
							this.RequestLightFuse(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RequestLightFuse", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001C50 RID: 7248 RVA: 0x000ABC40 File Offset: 0x000A9E40
	public bool HasAmmo()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x06001C51 RID: 7249 RVA: 0x000ABC4C File Offset: 0x000A9E4C
	protected override bool HasGround(Transform checkTransform)
	{
		Vector3 b = checkTransform.up * 0.6f;
		Vector3 start = this.middleGroundCheck.position + b;
		Vector3 end = checkTransform.position + b;
		bool flag = !UnityEngine.Physics.Linecast(start, end, 1503731969);
		bool? flag2 = null;
		if (!flag)
		{
			return false;
		}
		bool? flag3 = flag2;
		if (flag3 == null)
		{
			return base.HasGround(checkTransform);
		}
		return flag3.GetValueOrDefault();
	}

	// Token: 0x06001C52 RID: 7250 RVA: 0x000ABCBC File Offset: 0x000A9EBC
	protected override void Server_OnReloadStarted()
	{
		base.Server_OnReloadStarted();
		this.aimDir.y = this.reloadAimDirHeight;
		base.SendAimDirImmediate(true);
	}

	// Token: 0x06001C53 RID: 7251 RVA: 0x000ABCDC File Offset: 0x000A9EDC
	protected override bool UnableToStartReloadServer(global::BasePlayer player)
	{
		return base.GetAmmoFromPlayerInventory(player) == null;
	}

	// Token: 0x06001C54 RID: 7252 RVA: 0x000ABCEC File Offset: 0x000A9EEC
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[UsedImplicitly]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void RequestLightFuse(global::BaseEntity.RPCMessage msg)
	{
		global::ItemDefinition itemDefinition;
		global::ItemModProjectile itemModProjectile;
		if (this.IsFireRPCInvalid(msg, msg.player, out itemDefinition, out itemModProjectile) || !this.CanLightFuse())
		{
			return;
		}
		this.LightFuse(msg);
	}

	// Token: 0x06001C55 RID: 7253 RVA: 0x000ABD1C File Offset: 0x000A9F1C
	protected override bool IsFireRPCInvalid(global::BaseEntity.RPCMessage msg, global::BasePlayer player, out global::ItemDefinition ammoItem, out global::ItemModProjectile itemModProjectile)
	{
		return base.IsFireRPCInvalid(msg, player, out ammoItem, out itemModProjectile) || !base.CanSeeFirePoint(player, 0.05f);
	}

	// Token: 0x06001C56 RID: 7254 RVA: 0x000ABD3C File Offset: 0x000A9F3C
	private bool CanLightFuse()
	{
		object obj = Interface.CallHook("CanLightCannonFuse", this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return !base.HasFlag(global::BaseEntity.Flags.Reserved6);
	}

	// Token: 0x06001C57 RID: 7255 RVA: 0x000ABD74 File Offset: 0x000A9F74
	private void LightFuse(global::BaseEntity.RPCMessage msg)
	{
		base.SignalBroadcast(global::BaseEntity.Signal.Deploy, null);
		base.SetFlag(global::BaseEntity.Flags.Reserved6, true, false, true);
		base.Invoke(delegate()
		{
			global::ItemDefinition itemDefinition;
			global::ItemModProjectile itemModProjectile;
			if (this.IsFireRPCInvalid(msg, msg.player, out itemDefinition, out itemModProjectile))
			{
				this.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
				return;
			}
			this.Fire(msg.player);
			this.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
			this.SignalBroadcast(global::BaseEntity.Signal.Attack, null);
		}, this.fuseLightTime);
	}

	// Token: 0x06001C58 RID: 7256 RVA: 0x000ABDC4 File Offset: 0x000A9FC4
	private void Fire(global::BasePlayer firingPlayer)
	{
		global::ServerProjectile serverProjectile;
		if (base.FireProjectile(this.AmmoPrefab, this.FirePoint.position, this.FirePoint.forward, firingPlayer, 0.25f, 100f, out serverProjectile))
		{
			base.SERVER_OnProjectileFired(firingPlayer.Connection, firingPlayer);
		}
	}

	// Token: 0x06001C59 RID: 7257 RVA: 0x000ABE10 File Offset: 0x000AA010
	[ServerVar]
	public static string AdminFire(ConsoleSystem.Arg arg)
	{
		if (arg.Player() == null)
		{
			return "Player is null";
		}
		foreach (global::Cannon cannon in global::BaseEntity.Util.FindAll<global::Cannon>())
		{
			if (cannon.IsLoaded())
			{
				cannon.Fire(arg.Player());
			}
		}
		global::Cannon[] array;
		return string.Format("Fired {0} cannons.", array.Length);
	}

	// Token: 0x06001C5A RID: 7258 RVA: 0x000ABE70 File Offset: 0x000AA070
	public override void StopReload()
	{
		base.StopReload();
		if (!Mathf.Approximately(this.reloadProgress, 1f))
		{
			this.reloadProgress = 0f;
		}
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06001C5B RID: 7259 RVA: 0x000ABE9C File Offset: 0x000AA09C
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return base.ShouldDisplayPickupOption(player) && !global::PlayerBoat.IsChildOfFinishedPlayerBoat(this);
	}

	// Token: 0x06001C5C RID: 7260 RVA: 0x000ABEB4 File Offset: 0x000AA0B4
	public override bool OwnerIsWaterlogged()
	{
		return this.WaterFactor() >= 1f;
	}

	// Token: 0x06001C5D RID: 7261 RVA: 0x000ABEC8 File Offset: 0x000AA0C8
	public override float WaterFactorForPlayer(global::BasePlayer player, out global::WaterLevel.WaterInfo info)
	{
		return player.GetUnmountedWaterFactor(out info);
	}

	// Token: 0x04000CBF RID: 3263
	public global::GameObjectRef AmmoPrefab;

	// Token: 0x04000CC0 RID: 3264
	public Transform FirePoint;

	// Token: 0x04000CC1 RID: 3265
	public Transform backBlockTargetHeight;

	// Token: 0x04000CC2 RID: 3266
	public Transform backBlockVisual;

	// Token: 0x04000CC3 RID: 3267
	public Transform backBlockHandle;

	// Token: 0x04000CC4 RID: 3268
	public float handleSpinAmount = 1f;

	// Token: 0x04000CC5 RID: 3269
	public AnimationClip playerModelRecoilOneShot;

	// Token: 0x04000CC6 RID: 3270
	public AnimationClip playerModelReloadAnimation;

	// Token: 0x04000CC7 RID: 3271
	public global::GameObjectRef fireEffect;

	// Token: 0x04000CC8 RID: 3272
	public float reloadAimDirHeight;

	// Token: 0x04000CC9 RID: 3273
	public float fuseLightTime = 3f;

	// Token: 0x04000CCA RID: 3274
	public ParticleSystem fuseEffect;

	// Token: 0x04000CCB RID: 3275
	public Renderer fuseBurnRenderer;

	// Token: 0x04000CCC RID: 3276
	public Transform middleGroundCheck;

	// Token: 0x04000CCD RID: 3277
	[Header("Player Camera Animation")]
	public Transform cameraAnimation;

	// Token: 0x04000CCE RID: 3278
	public Animator cameraAnimationController;

	// Token: 0x04000CCF RID: 3279
	private Vector3 defaultLocalEyePosition;

	// Token: 0x04000CD0 RID: 3280
	private Quaternion defaultLocalEyeRotation;

	// Token: 0x04000CD1 RID: 3281
	[Header("Cannon ball reload settings")]
	public Vector2 reloadProgressCannonBallVisibilityRange;

	// Token: 0x04000CD2 RID: 3282
	public GameObject cannonBallVisualPrefab;

	// Token: 0x04000CD3 RID: 3283
	public float3x2 reloadCannonBallPositionScaleOffset;

	// Token: 0x04000CD4 RID: 3284
	private GameObject cannonBallVisualInstance;

	// Token: 0x04000CD5 RID: 3285
	public bool allowOnLand;

	// Token: 0x04000CD6 RID: 3286
	private global::PlayerAnimationHandle? reloadAnimationHandle;

	// Token: 0x04000CD7 RID: 3287
	private const global::BaseEntity.Signal Signal_LightFuse = global::BaseEntity.Signal.Deploy;

	// Token: 0x04000CD8 RID: 3288
	private const global::BaseEntity.Flags Flag_FuseLit = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04000CD9 RID: 3289
	private const float fuseAnimationTime = 3f;

	// Token: 0x04000CDA RID: 3290
	private static readonly int AlphaCutoff = Shader.PropertyToID("_Cutoff");

	// Token: 0x04000CDB RID: 3291
	private MaterialPropertyBlock fuseBurnAlphaPropBlock;

	// Token: 0x04000CDC RID: 3292
	public Transform[] wheelTransforms;

	// Token: 0x04000CDD RID: 3293
	[ServerVar(Help = "Allows mounting cannons outside of boats for testing.")]
	public static bool ignore_boat_mount_restrictions = false;
}
