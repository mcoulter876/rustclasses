using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;
using VLB;

// Token: 0x020002A3 RID: 675
public class SearchLight : global::IOEntity
{
	// Token: 0x06002C3A RID: 11322 RVA: 0x00118D44 File Offset: 0x00116F44
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SearchLight.OnRpcMessage", 0))
		{
			if (rpc == 3611615802U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_UseLight ");
				}
				using (TimeWarning.New("RPC_UseLight", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3611615802U, "RPC_UseLight", this, player, 3f, false))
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
							this.RPC_UseLight(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_UseLight", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002C3B RID: 11323 RVA: 0x00118EF8 File Offset: 0x001170F8
	public override void ResetState()
	{
		this.aimDir = Vector3.zero;
	}

	// Token: 0x06002C3C RID: 11324 RVA: 0x00118F08 File Offset: 0x00117108
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer && !old.HasFlag(global::BaseEntity.Flags.Reserved8) && next.HasFlag(global::BaseEntity.Flags.Reserved8) && base.IsFlickering())
		{
			base.Hurt(25f);
		}
	}

	// Token: 0x06002C3D RID: 11325 RVA: 0x00118F68 File Offset: 0x00117168
	public override int ConsumptionAmount()
	{
		return 10;
	}

	// Token: 0x06002C3E RID: 11326 RVA: 0x00118F6C File Offset: 0x0011716C
	public void Update()
	{
		if (base.isServer && this.IsMounted())
		{
			this.MountedUpdate();
		}
	}

	// Token: 0x06002C3F RID: 11327 RVA: 0x00118F84 File Offset: 0x00117184
	public void PlayerEnter(global::BasePlayer player)
	{
		if (this.IsMounted() && player != this.mountedPlayer)
		{
			return;
		}
		this.PlayerExit();
		if (player != null)
		{
			this.mountedPlayer = player;
			base.SetFlag(global::BaseEntity.Flags.Reserved5, true, false, true);
		}
	}

	// Token: 0x06002C40 RID: 11328 RVA: 0x00118FC4 File Offset: 0x001171C4
	public void PlayerExit()
	{
		if (this.mountedPlayer)
		{
			this.mountedPlayer = null;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
	}

	// Token: 0x06002C41 RID: 11329 RVA: 0x00118FE8 File Offset: 0x001171E8
	public void MountedUpdate()
	{
		if (this.mountedPlayer == null || this.mountedPlayer.IsSleeping() || !this.mountedPlayer.IsAlive() || this.mountedPlayer.IsWounded() || Vector3.Distance(this.mountedPlayer.transform.position, base.transform.position) > 2f)
		{
			this.PlayerExit();
			return;
		}
		Vector3 targetAimpoint = this.eyePoint.transform.position + this.mountedPlayer.eyes.BodyForward() * 100f;
		this.SetTargetAimpoint(targetAimpoint);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002C42 RID: 11330 RVA: 0x00119098 File Offset: 0x00117298
	public void SetTargetAimpoint(Vector3 worldPos)
	{
		this.aimDir = (worldPos - this.eyePoint.transform.position).normalized;
	}

	// Token: 0x06002C43 RID: 11331 RVA: 0x001190CC File Offset: 0x001172CC
	public bool IsMounted()
	{
		return this.mountedPlayer != null;
	}

	// Token: 0x06002C44 RID: 11332 RVA: 0x001190DC File Offset: 0x001172DC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_UseLight(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		bool flag = msg.read.Bit();
		if (flag && this.IsMounted())
		{
			return;
		}
		if (this.needsBuildingPrivilegeToUse && !msg.player.CanBuild())
		{
			return;
		}
		if (flag)
		{
			this.PlayerEnter(player);
			return;
		}
		this.PlayerExit();
	}

	// Token: 0x06002C45 RID: 11333 RVA: 0x00119130 File Offset: 0x00117330
	public override void OnDied(global::HitInfo info)
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		base.OnDied(info);
	}

	// Token: 0x06002C46 RID: 11334 RVA: 0x00119144 File Offset: 0x00117344
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.autoturret = Facepunch.Pool.Get<ProtoBuf.AutoTurret>();
		info.msg.autoturret.aimDir = this.aimDir;
	}

	// Token: 0x06002C47 RID: 11335 RVA: 0x00119174 File Offset: 0x00117374
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.autoturret != null)
		{
			this.aimDir = info.msg.autoturret.aimDir;
		}
	}

	// Token: 0x040018A6 RID: 6310
	public GameObject pitchObject;

	// Token: 0x040018A7 RID: 6311
	public GameObject yawObject;

	// Token: 0x040018A8 RID: 6312
	public GameObject eyePoint;

	// Token: 0x040018A9 RID: 6313
	public global::SoundPlayer turnLoop;

	// Token: 0x040018AA RID: 6314
	public bool needsBuildingPrivilegeToUse = true;

	// Token: 0x040018AB RID: 6315
	[SerializeField]
	private GameObject lightParent;

	// Token: 0x040018AC RID: 6316
	[SerializeField]
	private Light[] lights;

	// Token: 0x040018AD RID: 6317
	[SerializeField]
	private float[] initialLightIntensity;

	// Token: 0x040018AE RID: 6318
	[SerializeField]
	private VLB.VolumetricLightBeam vlb;

	// Token: 0x040018AF RID: 6319
	[SerializeField]
	private GameObject flare;

	// Token: 0x040018B0 RID: 6320
	[SerializeField]
	private global::SoundPlayer humLoopSound;

	// Token: 0x040018B1 RID: 6321
	[SerializeField]
	private global::SoundPlayer turnOffSound;

	// Token: 0x040018B2 RID: 6322
	[SerializeField]
	private global::SoundPlayer turnOnSound;

	// Token: 0x040018B3 RID: 6323
	[SerializeField]
	private AnimationCurve lightLerpCurve;

	// Token: 0x040018B4 RID: 6324
	public Vector3 aimDir = Vector3.zero;

	// Token: 0x040018B5 RID: 6325
	public global::BasePlayer mountedPlayer;

	// Token: 0x020002A4 RID: 676
	public static class SearchLightFlags
	{
		// Token: 0x040018B6 RID: 6326
		public const global::BaseEntity.Flags PlayerUsing = global::BaseEntity.Flags.Reserved5;
	}
}
