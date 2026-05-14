using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Network.Visibility;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000086 RID: 134
public class AutoTurret : global::ContainerIOEntity, global::IRemoteControllable, global::IHostileWarningEntity, global::IAdminUpdatableIdentifier
{
	// Token: 0x06000EDF RID: 3807 RVA: 0x0004ED1C File Offset: 0x0004CF1C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("AutoTurret.OnRpcMessage", 0))
		{
			if (rpc == 1092560690U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - AddSelfAuthorize ");
				}
				using (TimeWarning.New("AddSelfAuthorize", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1092560690U, "AddSelfAuthorize", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.AddSelfAuthorize(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in AddSelfAuthorize", true);
					}
				}
				return true;
			}
			if (rpc == 3057055788U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - AssignToFriend ");
				}
				using (TimeWarning.New("AssignToFriend", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3057055788U, "AssignToFriend", this, player, 3f))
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
							this.AssignToFriend(msg2);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in AssignToFriend", true);
					}
				}
				return true;
			}
			if (rpc == 253307592U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ClearList ");
				}
				using (TimeWarning.New("ClearList", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(253307592U, "ClearList", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.ClearList(rpc3);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in ClearList", true);
					}
				}
				return true;
			}
			if (rpc == 1500257773U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - FlipAim ");
				}
				using (TimeWarning.New("FlipAim", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1500257773U, "FlipAim", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.FlipAim(rpc4);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in FlipAim", true);
					}
				}
				return true;
			}
			if (rpc == 3617985969U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RemoveSelfAuthorize ");
				}
				using (TimeWarning.New("RemoveSelfAuthorize", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3617985969U, "RemoveSelfAuthorize", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RemoveSelfAuthorize(rpc5);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in RemoveSelfAuthorize", true);
					}
				}
				return true;
			}
			if (rpc == 2025588587U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_AdminUpdateIdentifier ");
				}
				using (TimeWarning.New("Server_AdminUpdateIdentifier", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2025588587U, "Server_AdminUpdateIdentifier", this, player, 3f, false))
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
							this.Server_AdminUpdateIdentifier(msg3);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in Server_AdminUpdateIdentifier", true);
					}
				}
				return true;
			}
			if (rpc == 1770263114U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_AttackAll ");
				}
				using (TimeWarning.New("SERVER_AttackAll", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1770263114U, "SERVER_AttackAll", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SERVER_AttackAll(rpc6);
						}
					}
					catch (Exception exception7)
					{
						Debug.LogException(exception7);
						player.Kick("RPC Error in SERVER_AttackAll", true);
					}
				}
				return true;
			}
			if (rpc == 3265538831U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_Peacekeeper ");
				}
				using (TimeWarning.New("SERVER_Peacekeeper", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3265538831U, "SERVER_Peacekeeper", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc7 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SERVER_Peacekeeper(rpc7);
						}
					}
					catch (Exception exception8)
					{
						Debug.LogException(exception8);
						player.Kick("RPC Error in SERVER_Peacekeeper", true);
					}
				}
				return true;
			}
			if (rpc == 1677685895U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_RequestOpenRCPanel ");
				}
				using (TimeWarning.New("SERVER_RequestOpenRCPanel", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1677685895U, "SERVER_RequestOpenRCPanel", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1677685895U, "SERVER_RequestOpenRCPanel", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1677685895U, "SERVER_RequestOpenRCPanel", this, player, 3f, false))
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
							this.SERVER_RequestOpenRCPanel(msg4);
						}
					}
					catch (Exception exception9)
					{
						Debug.LogException(exception9);
						player.Kick("RPC Error in SERVER_RequestOpenRCPanel", true);
					}
				}
				return true;
			}
			if (rpc == 1053317251U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetID ");
				}
				using (TimeWarning.New("Server_SetID", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1053317251U, "Server_SetID", this, player, 3f, false))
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
							this.Server_SetID(msg5);
						}
					}
					catch (Exception exception10)
					{
						Debug.LogException(exception10);
						player.Kick("RPC Error in Server_SetID", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700006D RID: 109
	// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x0004FBB4 File Offset: 0x0004DDB4
	public bool CanPing
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000EE1 RID: 3809 RVA: 0x0004FBB8 File Offset: 0x0004DDB8
	public bool IsOnline()
	{
		return base.IsOn();
	}

	// Token: 0x06000EE2 RID: 3810 RVA: 0x0004FBC0 File Offset: 0x0004DDC0
	public bool IsOffline()
	{
		return !this.IsOnline();
	}

	// Token: 0x06000EE3 RID: 3811 RVA: 0x0004FBCC File Offset: 0x0004DDCC
	public override void ResetState()
	{
		base.ResetState();
	}

	// Token: 0x06000EE4 RID: 3812 RVA: 0x0004FBD4 File Offset: 0x0004DDD4
	public virtual Matrix4x4 GetCenterMuzzle()
	{
		if (!base.isServer)
		{
			return this.gun_pitch.localToWorldMatrix;
		}
		Matrix4x4 localToWorldMatrix = this.cachedTransf.localToWorldMatrix;
		if (this.rotateMode == global::AutoTurret.YawPitchMode.Separate)
		{
			return localToWorldMatrix * this.toYawFromRoot * Matrix4x4.Rotate(this.gunAimYawRotLS) * this.toPitchFromRootOrYaw * Matrix4x4.Rotate(this.gunAimPitchOrTotalRotLS);
		}
		return localToWorldMatrix * this.toPitchFromRootOrYaw * Matrix4x4.Rotate(this.gunAimPitchOrTotalRotLS);
	}

	// Token: 0x06000EE5 RID: 3813 RVA: 0x0004FC60 File Offset: 0x0004DE60
	public float AngleToTarget(global::BaseCombatEntity potentialtarget, bool use2D = false)
	{
		use2D = true;
		Matrix4x4 centerMuzzle = this.GetCenterMuzzle();
		Vector3 position = centerMuzzle.GetPosition();
		Vector3 vector = this.AimOffset(potentialtarget);
		Vector3 to = Vector3.zero;
		if (use2D)
		{
			to = Vector3Ex.Direction2D(vector, position);
		}
		else
		{
			to = (vector - position).normalized;
		}
		Vector3 vector2 = centerMuzzle.MultiplyVector(Vector3.forward);
		return Vector3.Angle(use2D ? vector2.XZ3D().normalized : vector2, to);
	}

	// Token: 0x06000EE6 RID: 3814 RVA: 0x0004FCD8 File Offset: 0x0004DED8
	public virtual bool InFiringArc(global::BaseCombatEntity potentialtarget)
	{
		return Mathf.Abs(this.AngleToTarget(potentialtarget, false)) <= 90f;
	}

	// Token: 0x06000EE7 RID: 3815 RVA: 0x0004FCF4 File Offset: 0x0004DEF4
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return this.IsAuthed(player) && base.ShouldDisplayPickupOption(player);
	}

	// Token: 0x06000EE8 RID: 3816 RVA: 0x0004FD08 File Offset: 0x0004DF08
	protected override bool CanCompletePickup(global::BasePlayer player)
	{
		if (this.IsOnline())
		{
			this.pickupErrorToFormat = new ValueTuple<Translate.Phrase, Translate.Phrase>(global::BaseCombatEntity.PickupErrors.ItemIsOnline, this.pickup.itemTarget.displayName);
			return false;
		}
		return base.CanCompletePickup(player);
	}

	// Token: 0x06000EE9 RID: 3817 RVA: 0x0004FD3C File Offset: 0x0004DF3C
	public override bool CanUseNetworkCache(Connection connection)
	{
		return false;
	}

	// Token: 0x06000EEA RID: 3818 RVA: 0x0004FD40 File Offset: 0x0004DF40
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.autoturret = Facepunch.Pool.Get<ProtoBuf.AutoTurret>();
		info.msg.autoturret.aimDir = this.aimDir;
		if (info.forDisk || this.IsAuthed(info.forConnection.userid))
		{
			info.msg.autoturret.users = Facepunch.Pool.Get<List<PlayerNameID>>();
			foreach (ulong userid in this.authorizedPlayers)
			{
				PlayerNameID playerNameID = Facepunch.Pool.Get<PlayerNameID>();
				playerNameID.userid = userid;
				info.msg.autoturret.users.Add(playerNameID);
			}
		}
		if (info.forDisk)
		{
			this.Save_Interference(info.msg.autoturret);
		}
		if (info.forDisk)
		{
			info.msg.rcEntity = Facepunch.Pool.Get<RCEntity>();
			info.msg.rcEntity.identifier = this.GetIdentifier();
		}
	}

	// Token: 0x06000EEB RID: 3819 RVA: 0x0004FE54 File Offset: 0x0004E054
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.autoturret != null)
		{
			this.authorizedPlayers.Clear();
			if (info.msg.autoturret.users != null)
			{
				foreach (PlayerNameID playerNameID in info.msg.autoturret.users)
				{
					this.authorizedPlayers.Add(playerNameID.userid);
				}
			}
			info.msg.autoturret.users = null;
			this.aimDir = info.msg.autoturret.aimDir;
			if (base.isServer)
			{
				this.Load_Interference(info.msg.autoturret);
			}
		}
		if (info.msg.rcEntity != null)
		{
			this.UpdateIdentifier(info.msg.rcEntity.identifier, false);
		}
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x0004FF54 File Offset: 0x0004E154
	public Vector3 AimOffset(global::BaseCombatEntity aimat)
	{
		global::BasePlayer basePlayer = aimat as global::BasePlayer;
		if (!basePlayer.IsUnityNull<global::BasePlayer>())
		{
			if (basePlayer.IsSleeping())
			{
				return basePlayer.transform.position + Vector3.up * 0.1f;
			}
			if (basePlayer.IsWounded())
			{
				return basePlayer.transform.position + Vector3.up * 0.25f;
			}
			global::Shield shield;
			if (basePlayer.GetActiveShield(out shield) && shield.IsBlocking())
			{
				return shield.transform.position;
			}
			if (!basePlayer.eyes.IsUnityNull<global::PlayerEyes>())
			{
				return basePlayer.eyes.position;
			}
			return basePlayer.GetCenter();
		}
		else
		{
			if (!aimat.IsUnityNull<global::BaseCombatEntity>())
			{
				return aimat.CenterPoint();
			}
			return Vector3.zero;
		}
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x00050018 File Offset: 0x0004E218
	public float GetAimSpeed()
	{
		if (this.HasTarget())
		{
			return 5f;
		}
		return 1f;
	}

	// Token: 0x06000EEE RID: 3822 RVA: 0x00050030 File Offset: 0x0004E230
	public void UpdateAiming(float dt)
	{
		if (this.aimDir == Vector3.zero)
		{
			return;
		}
		float speed = 5f;
		if (base.isServer && !this.IsBeingControlled)
		{
			if (this.HasTarget())
			{
				speed = 35f;
			}
			else
			{
				speed = 15f;
			}
		}
		Quaternion quaternion = Quaternion.LookRotation(this.aimDir);
		if (base.isServer)
		{
			Quaternion rotation = this.cachedTransf.rotation;
			if (this.rotateMode == global::AutoTurret.YawPitchMode.Merged)
			{
				Quaternion quaternion2 = Quaternion.Inverse(rotation * this.gunAimInitialPitchOrTotalRot) * quaternion;
				if (this.gunAimPitchOrTotalRotLS != quaternion2)
				{
					this.gunAimPitchOrTotalRotLS = Mathx.Lerp(this.gunAimPitchOrTotalRotLS, quaternion2, speed, dt);
					return;
				}
			}
			else if (this.gunAimTotalRotWS != quaternion)
			{
				this.gunAimTotalRotWS = Mathx.Lerp(this.gunAimTotalRotWS, quaternion, speed, dt);
				Vector3 eulerAngles = (Quaternion.Inverse(rotation * this.gunAimInitialYawRot) * this.gunAimTotalRotWS).eulerAngles;
				this.gunAimYawRotLS = Quaternion.Euler(0f, eulerAngles.y, 0f);
				this.gunAimPitchOrTotalRotLS = Quaternion.Euler(eulerAngles.x, 0f, 0f);
			}
		}
	}

	// Token: 0x06000EEF RID: 3823 RVA: 0x00050168 File Offset: 0x0004E368
	public bool IsAuthed(ulong id)
	{
		return this.authorizedPlayers.Contains(id);
	}

	// Token: 0x06000EF0 RID: 3824 RVA: 0x00050178 File Offset: 0x0004E378
	public bool IsAuthed(global::BasePlayer player)
	{
		return this.IsAuthed(player.userID);
	}

	// Token: 0x06000EF1 RID: 3825 RVA: 0x0005018C File Offset: 0x0004E38C
	public bool AnyAuthed()
	{
		return this.authorizedPlayers.Count > 0;
	}

	// Token: 0x06000EF2 RID: 3826 RVA: 0x0005019C File Offset: 0x0004E39C
	public virtual bool CanChangeSettings(global::BasePlayer player)
	{
		return this.IsAuthed(player) && player.CanBuild() && this.IsOffline();
	}

	// Token: 0x06000EF3 RID: 3827 RVA: 0x000501B8 File Offset: 0x0004E3B8
	bool global::IHostileWarningEntity.WarningEnabled(global::BaseEntity forEntity)
	{
		if (!this.IsPowered())
		{
			return false;
		}
		if (!this.PeacekeeperMode())
		{
			return false;
		}
		global::BasePlayer basePlayer = forEntity as global::BasePlayer;
		return !(basePlayer == null) && !this.IsAuthed(basePlayer);
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x000501F8 File Offset: 0x0004E3F8
	float global::IHostileWarningEntity.WarningRange()
	{
		return this.sightRange * 2f;
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x00050208 File Offset: 0x0004E408
	public bool IsServer
	{
		get
		{
			return base.isServer;
		}
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x00050210 File Offset: 0x0004E410
	public bool IsClient
	{
		get
		{
			return base.isClient;
		}
	}

	// Token: 0x06000EF7 RID: 3831 RVA: 0x00050218 File Offset: 0x0004E418
	public bool PeacekeeperMode()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x00050228 File Offset: 0x0004E428
	private int interferenceCount
	{
		get
		{
			return this.interferringTurrets.Count;
		}
	}

	// Token: 0x06000EF9 RID: 3833 RVA: 0x00050238 File Offset: 0x0004E438
	private void ServerInit_Interference()
	{
		if (!Rust.Application.isLoadingSave)
		{
			this.AddNearbyTurrets();
		}
	}

	// Token: 0x06000EFA RID: 3834 RVA: 0x00050248 File Offset: 0x0004E448
	private void ServerDestroy_Interference()
	{
		this.RemoveFromNeabyTurrets();
	}

	// Token: 0x06000EFB RID: 3835 RVA: 0x00050250 File Offset: 0x0004E450
	private void PostServerLoad_Interference()
	{
		this.AddNearbyTurrets();
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x00050258 File Offset: 0x0004E458
	private void OnTurretPowerChanged(bool online)
	{
		if (online)
		{
			this.PowerOrder = global::AutoTurret.GlobalPowerCounter++;
			this.RecalculateInterference();
			return;
		}
		this.OnTurretDisabled();
		this.SetInterferenceEnabled(false);
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x00050288 File Offset: 0x0004E488
	private void Save_Interference(ProtoBuf.AutoTurret data)
	{
		data.powerOrder = this.PowerOrder;
		data.interferenceList = Facepunch.Pool.Get<List<NetworkableId>>();
		foreach (global::AutoTurret autoTurret in this.interferringTurrets)
		{
			if (autoTurret.IsValid())
			{
				data.interferenceList.Add(autoTurret.net.ID);
			}
		}
	}

	// Token: 0x06000EFE RID: 3838 RVA: 0x0005030C File Offset: 0x0004E50C
	private void Load_Interference(ProtoBuf.AutoTurret data)
	{
		this.PowerOrder = data.powerOrder;
		if (this.PowerOrder > global::AutoTurret.GlobalPowerCounter)
		{
			global::AutoTurret.GlobalPowerCounter = this.PowerOrder;
		}
		this.interferringTurrets.Clear();
		if (data.interferenceList != null)
		{
			foreach (NetworkableId uid in data.interferenceList)
			{
				global::AutoTurret autoTurret = global::BaseNetworkable.serverEntities.Find(uid) as global::AutoTurret;
				if (autoTurret != null && autoTurret != this && !autoTurret.IsDestroyed)
				{
					this.interferringTurrets.Add(autoTurret);
				}
			}
		}
	}

	// Token: 0x06000EFF RID: 3839 RVA: 0x000503C8 File Offset: 0x0004E5C8
	private void AddNearbyTurrets()
	{
		this.nearbyTurrets.Clear();
		List<global::AutoTurret> list = Facepunch.Pool.Get<List<global::AutoTurret>>();
		if (Interface.CallHook("OnNearbyTurretsScan", this, list) == null)
		{
			global::Vis.Entities<global::AutoTurret>(base.transform.position, ConVar.Sentry.interferenceradius, list, 256, QueryTriggerInteraction.Ignore);
		}
		foreach (global::AutoTurret autoTurret in list)
		{
			if (autoTurret.IsServer && !(autoTurret == this) && !autoTurret.IsDestroyed)
			{
				autoTurret.nearbyTurrets.Add(this);
				this.nearbyTurrets.Add(autoTurret);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::AutoTurret>(ref list);
	}

	// Token: 0x06000F00 RID: 3840 RVA: 0x00050484 File Offset: 0x0004E684
	private void RemoveFromNeabyTurrets()
	{
		foreach (global::AutoTurret autoTurret in this.nearbyTurrets)
		{
			autoTurret.nearbyTurrets.Remove(this);
		}
		this.nearbyTurrets.Clear();
	}

	// Token: 0x06000F01 RID: 3841 RVA: 0x000504E8 File Offset: 0x0004E6E8
	private bool ShouldTurretOverload(out int estimatedInterference)
	{
		estimatedInterference = 0;
		foreach (global::AutoTurret autoTurret in this.nearbyTurrets)
		{
			if (autoTurret.IsOn() && !autoTurret.HasInterference())
			{
				if (autoTurret.interferringTurrets.Count + 1 == ConVar.Sentry.maxinterference)
				{
					return true;
				}
				estimatedInterference++;
				if (estimatedInterference >= ConVar.Sentry.maxinterference)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000F02 RID: 3842 RVA: 0x00050578 File Offset: 0x0004E778
	private bool RecalculateInterference()
	{
		object obj = Interface.CallHook("OnInterferenceUpdate", this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		bool flag = this.HasInterference();
		int num;
		if (this.ShouldTurretOverload(out num))
		{
			this.SetInterferenceEnabled(true);
			return flag != this.HasInterference();
		}
		this.SetInterferenceEnabled(false);
		foreach (global::AutoTurret autoTurret in this.nearbyTurrets)
		{
			if (autoTurret.IsOn() && !autoTurret.HasInterference())
			{
				autoTurret.interferringTurrets.Add(this);
				this.interferringTurrets.Add(autoTurret);
			}
		}
		return flag != this.HasInterference();
	}

	// Token: 0x06000F03 RID: 3843 RVA: 0x00050648 File Offset: 0x0004E848
	private void OnTurretDisabled()
	{
		if (this.HasInterference())
		{
			return;
		}
		this.interferringTurrets.Clear();
		List<global::AutoTurret> list = Facepunch.Pool.Get<List<global::AutoTurret>>();
		foreach (global::AutoTurret autoTurret in this.nearbyTurrets)
		{
			autoTurret.interferringTurrets.Remove(this);
			if (autoTurret.HasInterference() && autoTurret.interferenceCount < ConVar.Sentry.maxinterference)
			{
				list.Add(autoTurret);
			}
		}
		this.SortTurretsByInterferenceLevel(list);
		foreach (global::AutoTurret autoTurret2 in list)
		{
			autoTurret2.SetInterferenceEnabled(false);
			autoTurret2.RecalculateInterference();
		}
		Facepunch.Pool.FreeUnmanaged<global::AutoTurret>(ref list);
	}

	// Token: 0x06000F04 RID: 3844 RVA: 0x00050728 File Offset: 0x0004E928
	private void ClearInterference()
	{
		foreach (global::AutoTurret autoTurret in this.interferringTurrets)
		{
			autoTurret.interferringTurrets.Remove(this);
		}
		this.interferringTurrets.Clear();
	}

	// Token: 0x06000F05 RID: 3845 RVA: 0x0005078C File Offset: 0x0004E98C
	private void SortTurretsByPowerOnTime(List<global::AutoTurret> turrets)
	{
		turrets.Sort((global::AutoTurret a, global::AutoTurret b) => a.PowerOrder.CompareTo(b.PowerOrder));
	}

	// Token: 0x06000F06 RID: 3846 RVA: 0x000507B4 File Offset: 0x0004E9B4
	private void SortTurretsByInterferenceLevel(List<global::AutoTurret> turrets)
	{
		List<global::AutoTurret> list = Facepunch.Pool.Get<List<global::AutoTurret>>();
		list.AddRange(from x in turrets
		orderby x.nearbyTurrets.Count((global::AutoTurret y) => y.IsOn() && !y.HasInterference())
		select x);
		turrets.Clear();
		turrets.AddRange(list);
		Facepunch.Pool.FreeUnmanaged<global::AutoTurret>(ref list);
	}

	// Token: 0x06000F07 RID: 3847 RVA: 0x00050808 File Offset: 0x0004EA08
	private void SetInterferenceEnabled(bool state)
	{
		base.SetFlag(global::BaseEntity.Flags.OnFire, state, false, true);
	}

	// Token: 0x06000F08 RID: 3848 RVA: 0x00050814 File Offset: 0x0004EA14
	public bool HasInterference()
	{
		return base.IsOnFire();
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x0005081C File Offset: 0x0004EA1C
	public Transform GetEyes()
	{
		return this.RCEyes;
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x00050824 File Offset: 0x0004EA24
	public float GetFovScale()
	{
		return 1f;
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x0005082C File Offset: 0x0004EA2C
	public global::BaseEntity GetEnt()
	{
		return this;
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x00050830 File Offset: 0x0004EA30
	public virtual bool CanControl(ulong playerID)
	{
		object obj = Interface.CallHook("OnEntityControl", this, playerID);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return !this.booting && this.IsPowered() && !this.PeacekeeperMode();
	}

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x06000F0D RID: 3853 RVA: 0x0005087C File Offset: 0x0004EA7C
	public virtual bool RequiresMouse
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000072 RID: 114
	// (get) Token: 0x06000F0E RID: 3854 RVA: 0x00050880 File Offset: 0x0004EA80
	public float MaxRange
	{
		get
		{
			return 10000f;
		}
	}

	// Token: 0x17000073 RID: 115
	// (get) Token: 0x06000F0F RID: 3855 RVA: 0x00050888 File Offset: 0x0004EA88
	public global::RemoteControllableControls RequiredControls
	{
		get
		{
			return this.rcControls;
		}
	}

	// Token: 0x17000074 RID: 116
	// (get) Token: 0x06000F10 RID: 3856 RVA: 0x00050890 File Offset: 0x0004EA90
	// (set) Token: 0x06000F11 RID: 3857 RVA: 0x00050898 File Offset: 0x0004EA98
	public int ViewerCount { get; set; }

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x06000F12 RID: 3858 RVA: 0x000508A4 File Offset: 0x0004EAA4
	// (set) Token: 0x06000F13 RID: 3859 RVA: 0x000508AC File Offset: 0x0004EAAC
	public global::CameraViewerId? ControllingViewerId { get; set; }

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x06000F14 RID: 3860 RVA: 0x000508B8 File Offset: 0x0004EAB8
	public bool IsBeingControlled
	{
		get
		{
			return this.ViewerCount > 0 && this.ControllingViewerId != null;
		}
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x000508E0 File Offset: 0x0004EAE0
	public bool InitializeControl(global::CameraViewerId viewerID)
	{
		int viewerCount = this.ViewerCount;
		this.ViewerCount = viewerCount + 1;
		if (this.ControllingViewerId == null)
		{
			this.ControllingViewerId = new global::CameraViewerId?(viewerID);
			this.SetTarget(null);
			this.SendAimDirImmediate();
			return true;
		}
		return false;
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x0005092C File Offset: 0x0004EB2C
	public void StopControl(global::CameraViewerId viewerID)
	{
		int viewerCount = this.ViewerCount;
		this.ViewerCount = viewerCount - 1;
		global::CameraViewerId? controllingViewerId = this.ControllingViewerId;
		if (controllingViewerId != null && (controllingViewerId == null || controllingViewerId.GetValueOrDefault() == viewerID))
		{
			this.ControllingViewerId = null;
		}
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x00050988 File Offset: 0x0004EB88
	public void UserInput(global::InputState inputState, global::CameraViewerId viewerID)
	{
		if (viewerID != this.ControllingViewerId)
		{
			return;
		}
		this.UpdateManualAim(inputState);
		double timeAsDouble = UnityEngine.Time.timeAsDouble;
		if (timeAsDouble < this.nextShotTime)
		{
			return;
		}
		if (inputState.WasJustPressed(global::BUTTON.RELOAD))
		{
			this.Reload();
			return;
		}
		if (this.EnsureReloaded(true))
		{
			return;
		}
		global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
		if (!inputState.IsDown(global::BUTTON.FIRE_PRIMARY))
		{
			if (attachedWeapon)
			{
				global::ITurretNotify turretNotify = attachedWeapon as global::ITurretNotify;
				if (turretNotify != null)
				{
					turretNotify.WarmupTick(false);
				}
			}
			return;
		}
		if (attachedWeapon)
		{
			global::ITurretNotify turretNotify2 = attachedWeapon as global::ITurretNotify;
			if (turretNotify2 != null)
			{
				turretNotify2.WarmupTick(true);
			}
			float damageModifier = 1f;
			float speedModifier = 1f;
			global::ItemDefinition ammoType = attachedWeapon.primaryMagazine.ammoType;
			if (ammoType)
			{
				global::ItemModProjectile component = ammoType.GetComponent<global::ItemModProjectile>();
				if (component && component.projectileVelocity < 100f)
				{
					speedModifier = 2f;
				}
			}
			if (attachedWeapon.primaryMagazine.contents > 0)
			{
				this.FireAttachedGun(Vector3.zero, this.aimCone, null, damageModifier, speedModifier);
				float num = attachedWeapon.isSemiAuto ? (attachedWeapon.repeatDelay * 1.5f) : attachedWeapon.repeatDelay;
				num = attachedWeapon.ScaleRepeatDelay(num);
				this.nextShotTime = timeAsDouble + (double)num;
				return;
			}
			this.nextShotTime = timeAsDouble + 5.0;
			return;
		}
		else
		{
			if (this.HasGenericFireable())
			{
				this.AttachedWeapon.ServerUse(1f, 1f, null, true);
				this.nextShotTime = timeAsDouble + 0.11500000208616257;
				return;
			}
			this.nextShotTime = timeAsDouble + 1.0;
			return;
		}
	}

	// Token: 0x06000F18 RID: 3864 RVA: 0x00050B44 File Offset: 0x0004ED44
	public bool UpdateManualAim(global::InputState inputState)
	{
		float x = -inputState.current.mouseDelta.y * this.rcTurnSensitivity;
		float y = inputState.current.mouseDelta.x * this.rcTurnSensitivity;
		Vector3 vector = Quaternion.LookRotation(this.aimDir, base.transform.up).eulerAngles + new Vector3(x, y, 0f);
		if (vector.x >= 0f && vector.x <= 135f)
		{
			vector.x = Mathf.Clamp(vector.x, 0f, 45f);
		}
		if (vector.x >= 225f && vector.x <= 360f)
		{
			vector.x = Mathf.Clamp(vector.x, 285f, 360f);
		}
		Vector3 vector2 = Quaternion.Euler(vector) * Vector3.forward;
		bool result = !Mathf.Approximately(this.aimDir.x, vector2.x) || !Mathf.Approximately(this.aimDir.y, vector2.y) || !Mathf.Approximately(this.aimDir.z, vector2.z);
		this.aimDir = vector2;
		return result;
	}

	// Token: 0x06000F19 RID: 3865 RVA: 0x00050C84 File Offset: 0x0004EE84
	public override void InitShared()
	{
		base.InitShared();
		this.RCSetup();
	}

	// Token: 0x06000F1A RID: 3866 RVA: 0x00050C94 File Offset: 0x0004EE94
	public override void DestroyShared()
	{
		this.RCShutdown();
		base.DestroyShared();
	}

	// Token: 0x06000F1B RID: 3867 RVA: 0x00050CA4 File Offset: 0x0004EEA4
	public void RCSetup()
	{
		if (base.isServer)
		{
			global::RemoteControlEntity.InstallControllable(this);
		}
	}

	// Token: 0x06000F1C RID: 3868 RVA: 0x00050CB8 File Offset: 0x0004EEB8
	public void RCShutdown()
	{
		if (base.isServer)
		{
			global::RemoteControlEntity.RemoveControllable(this);
		}
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x00050CCC File Offset: 0x0004EECC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void Server_SetID(global::BaseEntity.RPCMessage msg)
	{
		string oldID = msg.read.String(256, false);
		string newID = msg.read.String(256, false);
		this.SetID(msg.player, oldID, newID, false);
	}

	// Token: 0x06000F1E RID: 3870 RVA: 0x00050D0C File Offset: 0x0004EF0C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void Server_AdminUpdateIdentifier(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null || (!msg.player.IsAdmin && !msg.player.IsDeveloper))
		{
			return;
		}
		string oldID = msg.read.String(256, false);
		string newID = msg.read.String(256, false);
		this.SetID(msg.player, oldID, newID, true);
	}

	// Token: 0x06000F1F RID: 3871 RVA: 0x00050D78 File Offset: 0x0004EF78
	public void SetID(global::BasePlayer player, string oldID, string newID, bool bypassChecks = false)
	{
		if (!this.CanChangeID(player) && !bypassChecks)
		{
			return;
		}
		if (!string.IsNullOrEmpty(oldID) && !global::ComputerStation.IsValidIdentifier(oldID))
		{
			return;
		}
		if (!global::ComputerStation.IsValidIdentifier(newID))
		{
			return;
		}
		if (oldID == this.GetIdentifier())
		{
			if (Interface.CallHook("OnTurretIdentifierSet", this, player, newID) != null)
			{
				return;
			}
			Debug.Log("SetID success!");
			this.UpdateIdentifier(newID, false);
		}
	}

	// Token: 0x06000F20 RID: 3872 RVA: 0x00050DE0 File Offset: 0x0004EFE0
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_RequestOpenRCPanel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (this.CanChangeID(player))
		{
			base.ClientRPC(global::RpcTarget.Player("CLIENT_OpenRCPanel", player), this.GetIdentifier());
		}
	}

	// Token: 0x06000F21 RID: 3873 RVA: 0x00050E20 File Offset: 0x0004F020
	public void UpdateIdentifier(string newID, bool clientSend = false)
	{
		string text = this.rcIdentifier;
		if (base.isServer)
		{
			if (!global::RemoteControlEntity.IDInUse(newID))
			{
				this.rcIdentifier = newID;
			}
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06000F22 RID: 3874 RVA: 0x00050E48 File Offset: 0x0004F048
	public string GetIdentifier()
	{
		return this.rcIdentifier;
	}

	// Token: 0x06000F23 RID: 3875 RVA: 0x00050E50 File Offset: 0x0004F050
	public virtual bool CanChangeID(global::BasePlayer player)
	{
		return player != null && this.CanChangeSettings(player);
	}

	// Token: 0x06000F24 RID: 3876 RVA: 0x00050E64 File Offset: 0x0004F064
	public override int ConsumptionAmount()
	{
		return this.consumptionAmount;
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x06000F26 RID: 3878 RVA: 0x00050E78 File Offset: 0x0004F078
	// (set) Token: 0x06000F25 RID: 3877 RVA: 0x00050E6C File Offset: 0x0004F06C
	public double nextShotTime { get; private set; }

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x06000F28 RID: 3880 RVA: 0x00050E8C File Offset: 0x0004F08C
	// (set) Token: 0x06000F27 RID: 3879 RVA: 0x00050E80 File Offset: 0x0004F080
	public double lastShotTime { get; private set; }

	// Token: 0x06000F29 RID: 3881 RVA: 0x00050E94 File Offset: 0x0004F094
	public void SetOnline()
	{
		this.SetIsOnline(true);
	}

	// Token: 0x06000F2A RID: 3882 RVA: 0x00050EA0 File Offset: 0x0004F0A0
	public void SetIsOnline(bool online)
	{
		global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
		if (attachedWeapon)
		{
			global::ITurretNotify turretNotify = attachedWeapon as global::ITurretNotify;
			if (turretNotify != null)
			{
				turretNotify.OnAddedRemovedToTurret(online);
			}
		}
		if (online == base.IsOn())
		{
			return;
		}
		if (Interface.CallHook("OnTurretToggle", this) != null)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, online, false, true);
		this.OnTurretPowerChanged(online);
		this.booting = false;
		global::BaseProjectile attachedWeapon2 = this.GetAttachedWeapon();
		if (attachedWeapon2)
		{
			attachedWeapon2.SetLightsOn(online);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		if (this.IsOffline())
		{
			this.SetTarget(null);
			this.isLootable = true;
			return;
		}
		this.isLootable = false;
		this.authDirty = true;
	}

	// Token: 0x06000F2B RID: 3883 RVA: 0x00050F40 File Offset: 0x0004F140
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		int result = Mathf.Min(1, this.GetCurrentEnergy());
		if (outputSlot == 0)
		{
			if (!this.HasTarget())
			{
				return 0;
			}
			return result;
		}
		else if (outputSlot == 1)
		{
			if (this.totalAmmo > 50)
			{
				return 0;
			}
			return result;
		}
		else
		{
			if (outputSlot != 2)
			{
				return 0;
			}
			if (this.totalAmmo != 0)
			{
				return 0;
			}
			return result;
		}
	}

	// Token: 0x06000F2C RID: 3884 RVA: 0x00050F8C File Offset: 0x0004F18C
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		if (this.IsPowered() && !base.IsOn())
		{
			this.InitiateStartup();
			return;
		}
		if ((!this.IsPowered() && base.IsOn()) || this.booting)
		{
			this.InitiateShutdown();
		}
	}

	// Token: 0x06000F2D RID: 3885 RVA: 0x00050FCC File Offset: 0x0004F1CC
	public void InitiateShutdown()
	{
		if (this.IsOffline() && !this.booting)
		{
			return;
		}
		if (Interface.CallHook("OnTurretShutdown", this) != null)
		{
			return;
		}
		base.CancelInvoke(new Action(this.SetOnline));
		this.booting = false;
		global::Effect.server.Run(this.offlineSound.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		this.SetIsOnline(false);
	}

	// Token: 0x06000F2E RID: 3886 RVA: 0x0005103C File Offset: 0x0004F23C
	public void InitiateStartup()
	{
		if (this.IsOnline() || this.booting)
		{
			return;
		}
		if (Interface.CallHook("OnTurretStartup", this) != null)
		{
			return;
		}
		global::Effect.server.Run(this.onlineSound.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		base.Invoke(new Action(this.SetOnline), 2f);
		this.booting = true;
	}

	// Token: 0x06000F2F RID: 3887 RVA: 0x000510A8 File Offset: 0x0004F2A8
	public void SetPeacekeepermode(bool isOn)
	{
		if (this.PeacekeeperMode() == isOn)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved1, isOn, false, true);
		global::Effect.server.Run(this.peacekeeperToggleSound.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06000F30 RID: 3888 RVA: 0x000510F0 File Offset: 0x0004F2F0
	public static bool IsValidWeapon(global::ItemDefinition itemDef)
	{
		global::ItemModEntity component = itemDef.GetComponent<global::ItemModEntity>();
		if (component == null)
		{
			return false;
		}
		global::HeldEntity component2 = component.entityPrefab.Get().GetComponent<global::HeldEntity>();
		return !(component2 == null) && component2.IsUsableByTurret;
	}

	// Token: 0x06000F31 RID: 3889 RVA: 0x00051138 File Offset: 0x0004F338
	public bool IsValidWeapon(global::Item item)
	{
		return !item.isBroken && global::AutoTurret.IsValidWeapon(item.info);
	}

	// Token: 0x06000F32 RID: 3890 RVA: 0x00051150 File Offset: 0x0004F350
	public bool CanAcceptItem(global::Item item, int targetSlot)
	{
		global::Item slot = base.inventory.GetSlot(0);
		if (this.IsValidWeapon(item) && targetSlot == 0)
		{
			return true;
		}
		if (item.info.category == global::ItemCategory.Ammunition)
		{
			global::ItemModProjectile component = item.info.GetComponent<global::ItemModProjectile>();
			global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
			return slot != null && !(attachedWeapon == null) && !(component == null) && (attachedWeapon.primaryMagazine.definition.ammoTypes & component.ammoType) != (AmmoTypes)0 && targetSlot != 0;
		}
		return false;
	}

	// Token: 0x06000F33 RID: 3891 RVA: 0x000511D4 File Offset: 0x0004F3D4
	public bool AtMaxAuthCapacity()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved4);
	}

	// Token: 0x06000F34 RID: 3892 RVA: 0x000511E4 File Offset: 0x0004F3E4
	public void UpdateMaxAuthCapacity()
	{
		if (this.authorizedPlayers.Count >= 200)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved4, true, false, true);
			return;
		}
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		bool b = activeGameMode != null && activeGameMode.limitTeamAuths && this.authorizedPlayers.Count >= activeGameMode.GetMaxRelationshipTeamSize();
		base.SetFlag(global::BaseEntity.Flags.Reserved4, b, false, true);
	}

	// Token: 0x06000F35 RID: 3893 RVA: 0x00051254 File Offset: 0x0004F454
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void FlipAim(global::BaseEntity.RPCMessage rpc)
	{
		if (this.IsOnline() || !this.IsAuthed(rpc.player) || this.booting)
		{
			return;
		}
		if (Interface.CallHook("OnTurretRotate", this, rpc.player) != null)
		{
			return;
		}
		base.transform.rotation = Quaternion.LookRotation(-base.transform.forward, base.transform.up);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06000F36 RID: 3894 RVA: 0x000512C8 File Offset: 0x0004F4C8
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void AddSelfAuthorize(global::BaseEntity.RPCMessage rpc)
	{
		this.AddSelfAuthorize(rpc.player);
	}

	// Token: 0x06000F37 RID: 3895 RVA: 0x000512D8 File Offset: 0x0004F4D8
	public void AddSelfAuthorize(global::BasePlayer player)
	{
		if (this.IsOnline() || !player.CanBuild())
		{
			return;
		}
		if (this.AtMaxAuthCapacity())
		{
			return;
		}
		if (Interface.CallHook("OnTurretAuthorize", this, player) != null)
		{
			return;
		}
		this.authorizedPlayers.Add(player.userID);
		Facepunch.Rust.Analytics.Azure.OnEntityAuthChanged(this, player, this.authorizedPlayers, "added", player.userID);
		this.UpdateMaxAuthCapacity();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06000F38 RID: 3896 RVA: 0x00051350 File Offset: 0x0004F550
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void RemoveSelfAuthorize(global::BaseEntity.RPCMessage rpc)
	{
		if (this.booting || this.IsOnline() || !this.IsAuthed(rpc.player))
		{
			return;
		}
		if (Interface.CallHook("OnTurretDeauthorize", this, rpc.player) != null)
		{
			return;
		}
		this.authorizedPlayers.Remove(rpc.player.userID);
		this.authDirty = true;
		Facepunch.Rust.Analytics.Azure.OnEntityAuthChanged(this, rpc.player, this.authorizedPlayers, "removed", rpc.player.userID);
		this.UpdateMaxAuthCapacity();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06000F39 RID: 3897 RVA: 0x000513E8 File Offset: 0x0004F5E8
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void ClearList(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		if (this.booting || this.IsOnline() || !player.CanBuild())
		{
			return;
		}
		if (Interface.CallHook("OnTurretClearList", this, rpc.player) != null)
		{
			return;
		}
		this.authorizedPlayers.Clear();
		this.authDirty = true;
		Facepunch.Rust.Analytics.Azure.OnEntityAuthChanged(this, rpc.player, this.authorizedPlayers, "clear", rpc.player.userID);
		this.UpdateMaxAuthCapacity();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06000F3A RID: 3898 RVA: 0x0005147C File Offset: 0x0004F67C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void AssignToFriend(global::BaseEntity.RPCMessage msg)
	{
		if (this.AtMaxAuthCapacity())
		{
			return;
		}
		if (msg.player == null)
		{
			return;
		}
		if (!msg.player.CanInteract())
		{
			return;
		}
		if (!this.CanChangeSettings(msg.player))
		{
			return;
		}
		ulong num = msg.read.UInt64();
		if (num == 0UL || this.IsAuthed(num))
		{
			return;
		}
		if (Interface.CallHook("OnTurretAssign", this, num, msg.player) != null)
		{
			return;
		}
		Facepunch.Rust.Analytics.Azure.OnEntityAuthChanged(this, msg.player, this.authorizedPlayers, "added", num);
		this.authorizedPlayers.Add(num);
		this.UpdateMaxAuthCapacity();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		Interface.CallHook("OnTurretAssigned", this, num, msg.player);
	}

	// Token: 0x06000F3B RID: 3899 RVA: 0x0005153C File Offset: 0x0004F73C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void SERVER_Peacekeeper(global::BaseEntity.RPCMessage rpc)
	{
		if (this.IsAuthed(rpc.player))
		{
			if (Interface.CallHook("OnTurretModeToggle", this, rpc.player) != null)
			{
				return;
			}
			this.SetPeacekeepermode(true);
		}
	}

	// Token: 0x06000F3C RID: 3900 RVA: 0x00051568 File Offset: 0x0004F768
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void SERVER_AttackAll(global::BaseEntity.RPCMessage rpc)
	{
		if (this.IsAuthed(rpc.player))
		{
			if (Interface.CallHook("OnTurretModeToggle", this, rpc.player) != null)
			{
				return;
			}
			this.SetPeacekeepermode(false);
		}
	}

	// Token: 0x06000F3D RID: 3901 RVA: 0x00051594 File Offset: 0x0004F794
	public virtual float TargetScanRate()
	{
		return 1f;
	}

	// Token: 0x06000F3E RID: 3902 RVA: 0x0005159C File Offset: 0x0004F79C
	public override void ServerInit()
	{
		base.ServerInit();
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptItem));
		if (this.targetTrigger != null)
		{
			global::TargetTrigger targetTrigger = this.targetTrigger;
			targetTrigger.OnEntityEnterTrigger = (Action<global::BaseNetworkable>)Delegate.Combine(targetTrigger.OnEntityEnterTrigger, new Action<global::BaseNetworkable>(this.OnEntityEnterTrigger));
			this.targetTrigger.GetComponent<SphereCollider>().radius = this.sightRange;
		}
		base.InvokeRepeating(new Action(this.ServerThink), UnityEngine.Random.Range(0f, 1f), 0.2f);
		base.InvokeRandomized(new Action(this.ServerDo), UnityEngine.Random.Range(0f, 1f), 0.03f, 0.05f);
		base.InvokeRandomized(new Action(this.SendAimDir), UnityEngine.Random.Range(0f, 1f), 0.2f, 0.05f);
		global::AutoTurret.updateAutoTurretScanQueue.Add(this);
		this.ServerInit_Interference();
		this.cachedTransf = base.transform;
		this.rotateMode = ((this.gun_pitch.localPosition.x == 0f && this.gun_pitch.localPosition.z == 0f) ? global::AutoTurret.YawPitchMode.Merged : global::AutoTurret.YawPitchMode.Separate);
		if (this.rotateMode == global::AutoTurret.YawPitchMode.Merged)
		{
			this.toPitchFromRootOrYaw = this.cachedTransf.worldToLocalMatrix * this.gun_pitch.localToWorldMatrix;
			this.gunAimInitialPitchOrTotalRot = this.toPitchFromRootOrYaw.rotation;
		}
		else
		{
			this.toYawFromRoot = base.transform.root.worldToLocalMatrix * this.gun_yaw.localToWorldMatrix;
			this.gunAimInitialYawRot = this.toYawFromRoot.rotation;
			this.toPitchFromRootOrYaw = this.gun_yaw.worldToLocalMatrix * this.gun_pitch.localToWorldMatrix;
			this.gunAimInitialPitchOrTotalRot = this.toPitchFromRootOrYaw.rotation;
			this.gunAimTotalRotWS = this.gun_pitch.rotation;
		}
		if (this.RCEyes)
		{
			this.toRCEyesFromPitch = this.gun_pitch.worldToLocalMatrix * this.RCEyes.localToWorldMatrix;
		}
		this.ServerInit_Interference();
	}

	// Token: 0x06000F3F RID: 3903 RVA: 0x000517E0 File Offset: 0x0004F9E0
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::AutoTurret.updateAutoTurretScanQueue.Remove(this);
		this.ServerDestroy_Interference();
	}

	// Token: 0x06000F40 RID: 3904 RVA: 0x000517FC File Offset: 0x0004F9FC
	public void OnEntityEnterTrigger(global::BaseNetworkable entity)
	{
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		if (basePlayer != null && !this.IsAuthed(basePlayer))
		{
			this.authDirty = true;
		}
	}

	// Token: 0x06000F41 RID: 3905 RVA: 0x00051824 File Offset: 0x0004FA24
	public void SendAimDir()
	{
		if (this.net != null && this.net.group != null && !global::BaseNetworkable.HasConnections(this.net.group, base.transform.position))
		{
			return;
		}
		if (this.HasTarget() || Vector3.Angle(this.lastSentAimDir, this.aimDir) > 1f)
		{
			this.SendAimDirImmediate();
		}
	}

	// Token: 0x06000F42 RID: 3906 RVA: 0x0005188C File Offset: 0x0004FA8C
	public void SendAimDirImmediate()
	{
		this.lastSentAimDir = this.aimDir;
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_ReceiveAimDir"), this.aimDir);
	}

	// Token: 0x06000F43 RID: 3907 RVA: 0x000518B0 File Offset: 0x0004FAB0
	public void SetTarget(global::BaseCombatEntity targ)
	{
		if (Interface.CallHook("OnTurretTarget", this, targ) != null)
		{
			return;
		}
		if (targ != this.target || targ.IsRealNull() != this.target.IsRealNull())
		{
			global::Effect.server.Run((targ == null) ? this.targetLostEffect.resourcePath : this.targetAcquiredEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
			if (this.outputs != null && this.outputs.Length != 0 && this.outputs[0].connectedTo.Get(true) != null)
			{
				base.MarkDirtyForceUpdateOutputs();
			}
			this.nextShotTime += 0.10000000149011612;
			this.authDirty = true;
		}
		this.target = targ;
		if (this.target.IsRealNull())
		{
			this.targetVisible = false;
			this.nextVisCheck = 0.0;
		}
	}

	// Token: 0x06000F44 RID: 3908 RVA: 0x000519A8 File Offset: 0x0004FBA8
	public virtual bool CheckPeekers()
	{
		return true;
	}

	// Token: 0x06000F45 RID: 3909 RVA: 0x000519AC File Offset: 0x0004FBAC
	public bool ObjectVisible(global::BaseCombatEntity obj)
	{
		object obj2 = Interface.CallHook("CanBeTargeted", obj, this);
		if (obj2 is bool)
		{
			return (bool)obj2;
		}
		Vector3 position = this.eyePos.transform.position;
		if (global::GamePhysics.CheckSphere(position, 0.1f, 2097152, QueryTriggerInteraction.UseGlobal))
		{
			return false;
		}
		Vector3 a = this.AimOffset(obj);
		float num = Vector3.Distance(a, position);
		Vector3 a2 = Vector3.Cross((a - position).normalized, Vector3.up);
		if (num > this.sightRange)
		{
			return false;
		}
		List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
		int num2 = (obj is global::BasePlayer) ? 3 : 1;
		for (int i = 0; i < num2; i++)
		{
			Vector3 normalized = (a + a2 * global::AutoTurret.visibilityOffsets[i] - position).normalized;
			list.Clear();
			global::GamePhysics.TraceAllUnordered(new Ray(position, normalized), 0f, list, num * 1.1f, 1218652417, QueryTriggerInteraction.UseGlobal, null);
			for (int j = 0; j < list.Count; j++)
			{
				global::BaseEntity entity = list[j].GetEntity();
				if ((!(entity != null) || !entity.isClient) && (!(entity != null) || !(entity.ToPlayer() != null) || entity.EqualNetID(obj)) && (!(entity != null) || !entity.EqualNetID(this)))
				{
					if (entity != null && (entity == obj || entity.EqualNetID(obj)))
					{
						Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
						this.peekIndex = i;
						return true;
					}
					if (!(entity != null) || entity.ShouldBlockProjectiles())
					{
						break;
					}
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
		return false;
	}

	// Token: 0x06000F46 RID: 3910 RVA: 0x00051B74 File Offset: 0x0004FD74
	public virtual void FireAttachedGun(Vector3 targetPos, float aimCone, global::BaseCombatEntity target = null, float damageModifier = 1f, float speedModifier = 1f)
	{
		global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
		if (attachedWeapon == null)
		{
			return;
		}
		if (this.IsOffline())
		{
			return;
		}
		global::ITurretNotify turretNotify = attachedWeapon as global::ITurretNotify;
		if (turretNotify != null && !turretNotify.CanShoot())
		{
			return;
		}
		Matrix4x4 matrix4x = this.GetCenterMuzzle();
		if (this.IsBeingControlled)
		{
			matrix4x *= this.toRCEyesFromPitch;
		}
		attachedWeapon.ServerUse(damageModifier, speedModifier, new Matrix4x4?(matrix4x), false);
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x00051BDC File Offset: 0x0004FDDC
	public virtual void FireGun(Vector3 targetPos, float aimCone, Transform muzzleToUse = null, global::BaseCombatEntity target = null)
	{
		if (this.IsOffline())
		{
			return;
		}
		if (muzzleToUse == null)
		{
			muzzleToUse = this.muzzlePos;
		}
		Matrix4x4 centerMuzzle = this.GetCenterMuzzle();
		Vector3 vector = centerMuzzle.MultiplyVector(Vector3.forward);
		Vector3 vector2 = centerMuzzle.GetPosition() - vector * 0.25f;
		Vector3 vector3 = vector;
		Vector3 modifiedAimConeDirection = global::AimConeUtil.GetModifiedAimConeDirection(aimCone, vector3, true);
		targetPos = vector2 + modifiedAimConeDirection * 300f;
		List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
		global::GamePhysics.TraceAll(new Ray(vector2, modifiedAimConeDirection), 0f, list, 300f, 1220225809, QueryTriggerInteraction.UseGlobal, null);
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			RaycastHit hit = list[i];
			global::BaseEntity entity = hit.GetEntity();
			if ((!(entity != null) || (!(entity == this) && !entity.EqualNetID(this))) && (!this.PeacekeeperMode() || !(target != null) || !(entity != null) || !(entity.GetComponent<global::BasePlayer>() != null) || entity.EqualNetID(target)))
			{
				global::BaseCombatEntity baseCombatEntity = entity as global::BaseCombatEntity;
				if (baseCombatEntity != null)
				{
					this.ApplyDamage(baseCombatEntity, hit.point, modifiedAimConeDirection);
					if (baseCombatEntity.EqualNetID(target))
					{
						flag = true;
					}
				}
				if (!(entity != null) || entity.ShouldBlockProjectiles())
				{
					targetPos = hit.point;
					vector3 = (targetPos - vector2).normalized;
					break;
				}
			}
		}
		int num = 2;
		if (!flag)
		{
			this.numConsecutiveMisses++;
		}
		else
		{
			this.numConsecutiveMisses = 0;
		}
		if (target != null && this.targetVisible && this.numConsecutiveMisses > num)
		{
			this.ApplyDamage(target, target.transform.position - vector3 * 0.25f, vector3);
			this.numConsecutiveMisses = 0;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("CLIENT_FireGun"), global::StringPool.Get(muzzleToUse.gameObject.name), targetPos);
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
	}

	// Token: 0x06000F48 RID: 3912 RVA: 0x00051DF4 File Offset: 0x0004FFF4
	public void ApplyDamage(global::BaseCombatEntity entity, Vector3 point, Vector3 normal)
	{
		float num = 15f * UnityEngine.Random.Range(0.9f, 1.1f);
		if (entity is global::BasePlayer && entity != this.target)
		{
			num *= 0.5f;
		}
		if (this.PeacekeeperMode() && entity == this.target)
		{
			this.target.MarkHostileFor(300f);
		}
		global::HitInfo info = new global::HitInfo(this, entity, Rust.DamageType.Bullet, num, point);
		entity.OnAttacked(info);
		if (entity is global::BasePlayer || entity is global::BaseNpc)
		{
			global::Effect.server.ImpactEffect(new global::HitInfo
			{
				HitPositionWorld = point,
				HitNormalWorld = -normal,
				HitMaterial = global::StringPool.Get("Flesh")
			}, null);
		}
	}

	// Token: 0x06000F49 RID: 3913 RVA: 0x00051EAC File Offset: 0x000500AC
	public void IdleTick(float dt)
	{
		global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
		if (attachedWeapon)
		{
			global::ITurretNotify turretNotify = attachedWeapon as global::ITurretNotify;
			if (turretNotify != null)
			{
				turretNotify.WarmupTick(false);
			}
		}
		double realtimeSinceStartupAsDouble = UnityEngine.Time.realtimeSinceStartupAsDouble;
		if (realtimeSinceStartupAsDouble > this.nextIdleAimTime)
		{
			this.nextIdleAimTime = realtimeSinceStartupAsDouble + (double)UnityEngine.Random.Range(4f, 5f);
			Quaternion quaternion = Quaternion.LookRotation(base.transform.forward, Vector3.up);
			quaternion *= Quaternion.AngleAxis(UnityEngine.Random.Range(-45f, 45f), Vector3.up);
			this.targetAimDir = quaternion * Vector3.forward;
		}
		if (!this.HasTarget())
		{
			this.aimDir = Mathx.Lerp(this.aimDir, this.targetAimDir, 2f, dt);
		}
	}

	// Token: 0x06000F4A RID: 3914 RVA: 0x00051F6C File Offset: 0x0005016C
	public virtual bool HasClipAmmo()
	{
		global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
		return !(attachedWeapon == null) && attachedWeapon.primaryMagazine.contents > 0;
	}

	// Token: 0x06000F4B RID: 3915 RVA: 0x00051F9C File Offset: 0x0005019C
	public virtual bool HasReserveAmmo()
	{
		return this.totalAmmo > 0;
	}

	// Token: 0x06000F4C RID: 3916 RVA: 0x00051FA8 File Offset: 0x000501A8
	public int GetTotalAmmo()
	{
		int num = 0;
		global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
		if (attachedWeapon == null)
		{
			return num;
		}
		List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
		base.inventory.FindAmmo(list, attachedWeapon.primaryMagazine.definition.ammoTypes);
		if (!attachedWeapon.primaryMagazine.allowAmmoSwitching)
		{
			global::BaseProjectile.StripAmmoToType(ref list, attachedWeapon.primaryMagazine.ammoType);
		}
		for (int i = 0; i < list.Count; i++)
		{
			num += list[i].amount;
		}
		Facepunch.Pool.Free<global::Item>(ref list, false);
		return num;
	}

	// Token: 0x06000F4D RID: 3917 RVA: 0x00052034 File Offset: 0x00050234
	public AmmoTypes GetValidAmmoTypes()
	{
		global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
		if (attachedWeapon == null)
		{
			return AmmoTypes.RIFLE_556MM;
		}
		return attachedWeapon.primaryMagazine.definition.ammoTypes;
	}

	// Token: 0x06000F4E RID: 3918 RVA: 0x00052064 File Offset: 0x00050264
	public global::ItemDefinition GetDesiredAmmo()
	{
		global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
		if (attachedWeapon == null)
		{
			return null;
		}
		return attachedWeapon.primaryMagazine.ammoType;
	}

	// Token: 0x06000F4F RID: 3919 RVA: 0x00052090 File Offset: 0x00050290
	public void Reload()
	{
		global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
		if (attachedWeapon == null)
		{
			return;
		}
		global::ItemDefinition ammoType = attachedWeapon.primaryMagazine.ammoType;
		float turretReloadDuration = attachedWeapon.GetTurretReloadDuration();
		this.nextShotTime = math.max(this.nextShotTime, UnityEngine.Time.timeAsDouble + (double)Mathf.Min(turretReloadDuration, 2f));
		AmmoTypes ammoTypes = attachedWeapon.primaryMagazine.definition.ammoTypes;
		if (attachedWeapon.primaryMagazine.contents > 0)
		{
			bool flag;
			if (base.inventory.capacity > base.inventory.itemList.Count)
			{
				flag = true;
			}
			else
			{
				int num = 0;
				foreach (global::Item item in base.inventory.itemList)
				{
					if (item.info == attachedWeapon.primaryMagazine.ammoType)
					{
						num += item.MaxStackable() - item.amount;
					}
				}
				flag = (num >= attachedWeapon.primaryMagazine.contents);
			}
			if (!flag)
			{
				return;
			}
			base.inventory.AddItem(attachedWeapon.primaryMagazine.ammoType, attachedWeapon.primaryMagazine.contents, 0UL, global::ItemContainer.LimitStack.Existing);
			attachedWeapon.SetAmmoCount(0);
		}
		List<global::Item> list = Facepunch.Pool.Get<List<global::Item>>();
		base.inventory.FindAmmo(list, ammoTypes);
		if (!attachedWeapon.primaryMagazine.allowAmmoSwitching)
		{
			global::BaseProjectile.StripAmmoToType(ref list, attachedWeapon.primaryMagazine.ammoType);
		}
		if (list.Count > 0)
		{
			global::Effect.server.Run(this.reloadEffect.resourcePath, this, global::StringPool.Get("WeaponAttachmentPoint"), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
			this.totalAmmoDirty = true;
			attachedWeapon.primaryMagazine.ammoType = list[0].info;
			int num2 = 0;
			while (attachedWeapon.primaryMagazine.contents < attachedWeapon.primaryMagazine.capacity && num2 < list.Count)
			{
				if (list[num2].info == attachedWeapon.primaryMagazine.ammoType)
				{
					int num3 = attachedWeapon.primaryMagazine.capacity - attachedWeapon.primaryMagazine.contents;
					num3 = Mathf.Min(list[num2].amount, num3);
					list[num2].UseItem(num3);
					attachedWeapon.ModifyAmmoCount(num3);
				}
				num2++;
			}
		}
		global::ItemDefinition ammoType2 = attachedWeapon.primaryMagazine.ammoType;
		if (ammoType2)
		{
			global::ItemModProjectile component = ammoType2.GetComponent<global::ItemModProjectile>();
			GameObject gameObject = component.GetOverrideProjectile(attachedWeapon).Get();
			if (gameObject)
			{
				if (gameObject.GetComponent<global::Projectile>())
				{
					this.currentAmmoGravity = 0f;
					this.currentAmmoVelocity = component.GetMaxVelocity();
				}
				else
				{
					global::ServerProjectile component2 = gameObject.GetComponent<global::ServerProjectile>();
					if (component2)
					{
						this.currentAmmoGravity = component2.gravityModifier;
						this.currentAmmoVelocity = component2.speed;
					}
				}
			}
		}
		Facepunch.Pool.Free<global::Item>(ref list, false);
		attachedWeapon.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06000F50 RID: 3920 RVA: 0x0005239C File Offset: 0x0005059C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.totalAmmoDirty = true;
		this.Reload();
		this.PostServerLoad_Interference();
	}

	// Token: 0x06000F51 RID: 3921 RVA: 0x000523B8 File Offset: 0x000505B8
	public void UpdateTotalAmmo()
	{
		int num = this.totalAmmo;
		this.totalAmmo = this.GetTotalAmmo();
		if (num != this.totalAmmo && (this.outputs[1].connectedTo.Get(true) != null || this.outputs[2].connectedTo.Get(true) != null))
		{
			base.MarkDirtyForceUpdateOutputs();
		}
	}

	// Token: 0x06000F52 RID: 3922 RVA: 0x0005241C File Offset: 0x0005061C
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		if (item.info.GetComponent<global::ItemModEntity>())
		{
			if (base.IsInvoking(new Action(this.UpdateAttachedWeapon)))
			{
				this.UpdateAttachedWeapon();
			}
			base.Invoke(new Action(this.UpdateAttachedWeapon), 0.5f);
		}
	}

	// Token: 0x06000F53 RID: 3923 RVA: 0x00052474 File Offset: 0x00050674
	public bool EnsureReloaded(bool onlyReloadIfEmpty = true)
	{
		bool flag = this.HasReserveAmmo();
		if (onlyReloadIfEmpty)
		{
			if (flag && !this.HasClipAmmo())
			{
				this.Reload();
				return true;
			}
		}
		else if (flag)
		{
			this.Reload();
			return true;
		}
		return false;
	}

	// Token: 0x06000F54 RID: 3924 RVA: 0x000524AC File Offset: 0x000506AC
	public global::BaseProjectile GetAttachedWeapon()
	{
		return this.AttachedWeapon as global::BaseProjectile;
	}

	// Token: 0x06000F55 RID: 3925 RVA: 0x000524BC File Offset: 0x000506BC
	public virtual bool HasFallbackWeapon()
	{
		return false;
	}

	// Token: 0x06000F56 RID: 3926 RVA: 0x000524C0 File Offset: 0x000506C0
	public bool HasGenericFireable()
	{
		return this.AttachedWeapon != null && this.AttachedWeapon.IsInstrument();
	}

	// Token: 0x06000F57 RID: 3927 RVA: 0x000524E0 File Offset: 0x000506E0
	public void UpdateAttachedWeapon()
	{
		global::HeldEntity heldEntity = global::AutoTurret.TryAddWeaponToTurret(base.inventory.GetSlot(0), this.socketTransform, this, this.attachedWeaponZOffsetScale);
		bool flag = heldEntity != null;
		base.SetFlag(global::BaseEntity.Flags.Reserved3, flag, false, true);
		if (flag)
		{
			this.AttachedWeapon = heldEntity;
			this.totalAmmoDirty = true;
			this.Reload();
			this.UpdateTotalAmmo();
			if (this.IsOffline())
			{
				heldEntity.SetLightsOn(false);
			}
		}
		else
		{
			global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
			if (attachedWeapon != null)
			{
				attachedWeapon.SetGenericVisible(false);
				attachedWeapon.SetLightsOn(false);
				global::ITurretNotify turretNotify = attachedWeapon as global::ITurretNotify;
				if (turretNotify != null)
				{
					turretNotify.OnAddedRemovedToTurret(false);
				}
			}
			this.AttachedWeapon = null;
		}
		bool b = false;
		if (flag)
		{
			global::BaseProjectile component = heldEntity.GetComponent<global::BaseProjectile>();
			b = (component != null && component.largeTurretWeapon);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved5, b, false, true);
	}

	// Token: 0x06000F58 RID: 3928 RVA: 0x000525BC File Offset: 0x000507BC
	public static global::HeldEntity TryAddWeaponToTurret(global::Item weaponItem, Transform parent, global::BaseEntity entityParent, float zOffsetScale)
	{
		global::HeldEntity heldEntity = null;
		if (weaponItem != null && (weaponItem.info.category == global::ItemCategory.Weapon || weaponItem.info.category == global::ItemCategory.Fun))
		{
			global::BaseEntity heldEntity2 = weaponItem.GetHeldEntity();
			if (heldEntity2 != null)
			{
				global::HeldEntity component = heldEntity2.GetComponent<global::HeldEntity>();
				if (component != null && component.IsUsableByTurret)
				{
					heldEntity = component;
				}
			}
		}
		if (heldEntity == null)
		{
			return null;
		}
		Transform transform = heldEntity.transform;
		Transform muzzleTransform = heldEntity.MuzzleTransform;
		heldEntity.SetParent(null, false, false);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		Quaternion rhs = transform.rotation * Quaternion.Inverse(muzzleTransform.rotation);
		heldEntity.limitNetworking = false;
		heldEntity.SetFlag(global::BaseEntity.Flags.Disabled, false, false, true);
		heldEntity.SetParent(entityParent, global::StringPool.Get(parent.name), false, false);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.rotation *= rhs;
		Vector3 vector = parent.InverseTransformPoint(muzzleTransform.position);
		transform.localPosition = Vector3.left * vector.x;
		float d = Vector3.Distance(muzzleTransform.position, transform.position);
		transform.localPosition += Vector3.forward * d * zOffsetScale;
		heldEntity.SetGenericVisible(true);
		heldEntity.SetLightsOn(true);
		global::ITurretNotify turretNotify = heldEntity as global::ITurretNotify;
		if (turretNotify != null)
		{
			turretNotify.OnAddedRemovedToTurret(true);
		}
		return heldEntity;
	}

	// Token: 0x06000F59 RID: 3929 RVA: 0x00052738 File Offset: 0x00050938
	public override void OnDied(global::HitInfo info)
	{
		global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
		if (attachedWeapon != null)
		{
			attachedWeapon.SetGenericVisible(false);
			attachedWeapon.SetLightsOn(false);
			global::ITurretNotify turretNotify = attachedWeapon as global::ITurretNotify;
			if (turretNotify != null)
			{
				turretNotify.OnAddedRemovedToTurret(false);
			}
		}
		this.AttachedWeapon = null;
		base.OnDied(info);
	}

	// Token: 0x06000F5A RID: 3930 RVA: 0x00052784 File Offset: 0x00050984
	public override bool OnStartBeingLooted(global::BasePlayer baseEntity)
	{
		return this.IsAuthed(baseEntity) && base.OnStartBeingLooted(baseEntity);
	}

	// Token: 0x06000F5B RID: 3931 RVA: 0x00052798 File Offset: 0x00050998
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		base.PlayerStoppedLooting(player);
		this.UpdateTotalAmmo();
		this.EnsureReloaded(false);
		this.UpdateTotalAmmo();
		this.nextShotTime = UnityEngine.Time.timeAsDouble;
	}

	// Token: 0x06000F5C RID: 3932 RVA: 0x000527C0 File Offset: 0x000509C0
	public virtual float GetMaxAngleForEngagement()
	{
		return 1f;
	}

	// Token: 0x06000F5D RID: 3933 RVA: 0x000527C8 File Offset: 0x000509C8
	public void TargetTick()
	{
		using (TimeWarning.New("AutoTurret.ServerTick.TickCycle.TargetTick", 0))
		{
			double timeAsDouble = UnityEngine.Time.timeAsDouble;
			double realtimeSinceStartupAsDouble = UnityEngine.Time.realtimeSinceStartupAsDouble;
			if (realtimeSinceStartupAsDouble >= this.nextVisCheck)
			{
				this.nextVisCheck = realtimeSinceStartupAsDouble + (double)UnityEngine.Random.Range(0.2f, 0.3f);
				this.targetVisible = this.ObjectVisible(this.target);
				if (this.targetVisible)
				{
					this.lastTargetSeenTime = realtimeSinceStartupAsDouble;
				}
			}
			this.EnsureReloaded(true);
			global::BaseProjectile attachedWeapon = this.GetAttachedWeapon();
			if (timeAsDouble >= this.nextShotTime && this.targetVisible && Mathf.Abs(this.AngleToTarget(this.target, this.currentAmmoGravity != 0f)) < this.GetMaxAngleForEngagement())
			{
				if (attachedWeapon)
				{
					global::ITurretNotify turretNotify = attachedWeapon as global::ITurretNotify;
					if (turretNotify != null)
					{
						turretNotify.WarmupTick(true);
					}
					float damageModifier = 1f;
					float speedModifier = 1f;
					global::ItemDefinition ammoType = attachedWeapon.primaryMagazine.ammoType;
					if (ammoType)
					{
						global::ItemModProjectile component = ammoType.GetComponent<global::ItemModProjectile>();
						if (component && component.projectileVelocity < 100f)
						{
							speedModifier = 2f;
						}
					}
					if (attachedWeapon.primaryMagazine.contents > 0)
					{
						global::TrainCar trainCar = this.target.GetParentEntity() as global::TrainCar;
						if (trainCar != null)
						{
							float magnitude = trainCar.GetWorldVelocity().magnitude;
							float num = Mathf.Pow(1f - global::TrainCar.TrainTurretInaccuratePerVelocity, magnitude);
							if (UnityEngine.Random.Range(0f, 1f) > num)
							{
								damageModifier = 0f;
							}
						}
						this.FireAttachedGun(this.AimOffset(this.target), this.aimCone, this.PeacekeeperMode() ? this.target : null, damageModifier, speedModifier);
						float num2 = attachedWeapon.isSemiAuto ? (attachedWeapon.repeatDelay * 1.5f) : attachedWeapon.repeatDelay;
						num2 = attachedWeapon.ScaleRepeatDelay(num2);
						this.nextShotTime = timeAsDouble + (double)num2;
						this.shouldUpdateOnOutOfAmmo = true;
						this.lastShotTime = (double)UnityEngine.Time.time;
					}
					else
					{
						this.nextShotTime = timeAsDouble + 5.0;
						if (this.shouldUpdateOnOutOfAmmo)
						{
							this.shouldUpdateOnOutOfAmmo = false;
							attachedWeapon.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
						}
					}
				}
				else if (this.HasFallbackWeapon())
				{
					this.FireGun(this.AimOffset(this.target), this.aimCone, null, this.target);
					this.nextShotTime = timeAsDouble + 0.11500000208616257;
					this.lastShotTime = (double)UnityEngine.Time.time;
				}
				else if (this.HasGenericFireable())
				{
					this.AttachedWeapon.ServerUse(1f, 1f, null, true);
					this.lastShotTime = (double)UnityEngine.Time.time;
					this.nextShotTime = timeAsDouble + 0.11500000208616257;
				}
				else
				{
					this.nextShotTime = timeAsDouble + 1.0;
				}
			}
		}
	}

	// Token: 0x06000F5E RID: 3934 RVA: 0x00052AC0 File Offset: 0x00050CC0
	public bool HasTarget()
	{
		return this.target != null && this.target.IsAlive();
	}

	// Token: 0x06000F5F RID: 3935 RVA: 0x00052AE0 File Offset: 0x00050CE0
	public void OfflineTick()
	{
		this.aimDir = Vector3.up;
	}

	// Token: 0x06000F60 RID: 3936 RVA: 0x00052AF0 File Offset: 0x00050CF0
	public virtual bool IsEntityHostile(global::BaseCombatEntity ent)
	{
		if (ent is global::ScarecrowNPC)
		{
			return true;
		}
		global::BasePet basePet = ent as global::BasePet;
		if (basePet != null && basePet.Brain.OwningPlayer != null)
		{
			return basePet.Brain.OwningPlayer.IsHostile() || ent.IsHostile();
		}
		return ent.IsHostile();
	}

	// Token: 0x06000F61 RID: 3937 RVA: 0x00052B48 File Offset: 0x00050D48
	public bool ShouldTarget(global::BaseCombatEntity targ)
	{
		if (targ is global::AutoTurret)
		{
			return false;
		}
		if (targ is global::RidableHorse)
		{
			return false;
		}
		global::BasePet basePet = targ as global::BasePet;
		if (basePet != null && basePet.Brain.OwningPlayer != null && this.IsAuthed(basePet.Brain.OwningPlayer))
		{
			return false;
		}
		global::Drone drone = targ as global::Drone;
		if (drone != null)
		{
			if (!drone.IsBeingControlled)
			{
				return false;
			}
			if (this.IsAuthed(drone.OwnerID))
			{
				return false;
			}
			if (!drone.IsHostile())
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x00052BCC File Offset: 0x00050DCC
	public void ScheduleForTargetScan()
	{
		global::AutoTurret.updateAutoTurretScanQueue.Add(this);
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x06000F63 RID: 3939 RVA: 0x00052BDC File Offset: 0x00050DDC
	public override bool PreventDuplicatesInQueue
	{
		get
		{
			return ConVar.Sentry.debugPreventDuplicates;
		}
	}

	// Token: 0x06000F64 RID: 3940 RVA: 0x00052BE4 File Offset: 0x00050DE4
	public void TargetScan()
	{
		double realtimeSinceStartupAsDouble = UnityEngine.Time.realtimeSinceStartupAsDouble;
		if (!this.target.IsRealNull())
		{
			double num = realtimeSinceStartupAsDouble - this.lastTargetSeenTime;
			double num2 = realtimeSinceStartupAsDouble - this.lastDamageEventTime;
			if (this.target == null || this.target.IsDead() || (num > 3.0 && num2 > 3.0) || Vector3.Distance(base.transform.position, this.target.transform.position) > this.sightRange || (this.PeacekeeperMode() && !this.IsEntityHostile(this.target)))
			{
				this.SetTarget(null);
			}
		}
		if (this.HasInterference())
		{
			if (this.HasTarget())
			{
				this.SetTarget(null);
			}
			return;
		}
		if (this.HasTarget() || this.IsOffline())
		{
			return;
		}
		if (this.IsBeingControlled)
		{
			return;
		}
		if (this.aimDir == Vector3.up)
		{
			return;
		}
		bool flag = this.targetTrigger != null && this.targetTrigger.entityContents != null && !this.targetTrigger.entityContents.IsEmpty<global::BaseEntity>() && realtimeSinceStartupAsDouble - this.lastScanTime >= (double)ConVar.Sentry.scantimer;
		if (!this.authDirty && !flag)
		{
			return;
		}
		this.authDirty = false;
		this.lastScanTime = realtimeSinceStartupAsDouble;
		if (this.targetTrigger != null && this.targetTrigger.entityContents != null)
		{
			foreach (global::BaseEntity baseEntity in this.targetTrigger.entityContents)
			{
				global::BaseCombatEntity baseCombatEntity = baseEntity as global::BaseCombatEntity;
				if (!(baseCombatEntity == null))
				{
					if (!ConVar.Sentry.targetall)
					{
						global::BasePlayer basePlayer = baseCombatEntity as global::BasePlayer;
						if (basePlayer != null && (this.IsAuthed(basePlayer) || this.Ignore(basePlayer)))
						{
							continue;
						}
					}
					if ((!this.PeacekeeperMode() || this.IsEntityHostile(baseCombatEntity)) && baseCombatEntity.IsAlive() && this.ShouldTarget(baseCombatEntity) && this.InFiringArc(baseCombatEntity) && this.ObjectVisible(baseCombatEntity))
					{
						this.SetTarget(baseCombatEntity);
						if (this.target != null)
						{
							break;
						}
					}
				}
			}
		}
		if (this.PeacekeeperMode() && this.target == null)
		{
			this.nextShotTime = UnityEngine.Time.timeAsDouble + 1.0;
		}
	}

	// Token: 0x06000F65 RID: 3941 RVA: 0x00052E54 File Offset: 0x00051054
	public virtual bool Ignore(global::BasePlayer player)
	{
		return false;
	}

	// Token: 0x06000F66 RID: 3942 RVA: 0x00052E58 File Offset: 0x00051058
	public void ServerDo()
	{
		if (base.isClient)
		{
			return;
		}
		if (base.IsDestroyed)
		{
			return;
		}
		float dt = (float)this.timeSinceLastServerTick;
		this.timeSinceLastServerTick = 0.0;
		this.UpdateFacingToTarget(dt);
	}

	// Token: 0x06000F67 RID: 3943 RVA: 0x00052EA0 File Offset: 0x000510A0
	public void ServerThink()
	{
		if (base.isClient)
		{
			return;
		}
		if (base.IsDestroyed)
		{
			return;
		}
		global::AutoTurret.updateTurretTick.Add(this);
		if (this.totalAmmoDirty && UnityEngine.Time.timeAsDouble > this.nextAmmoCheckTime)
		{
			global::AutoTurret.updateAutoTurretAmmoQueue.Add(this);
			this.totalAmmoDirty = false;
			this.nextAmmoCheckTime = UnityEngine.Time.timeAsDouble + 0.5;
		}
	}

	// Token: 0x06000F68 RID: 3944 RVA: 0x00052F08 File Offset: 0x00051108
	public override void OnNetworkGroupEnter(Group group)
	{
		base.OnNetworkGroupEnter(group);
	}

	// Token: 0x06000F69 RID: 3945 RVA: 0x00052F14 File Offset: 0x00051114
	public void RunScheduledTick()
	{
		if (this.lastTickTime == 0f)
		{
			this.lastTickTime = UnityEngine.Time.time;
		}
		if (!this.IsOnline())
		{
			this.OfflineTick();
		}
		else if (!this.IsBeingControlled)
		{
			if (this.HasTarget())
			{
				this.TargetTick();
			}
			else
			{
				float dt = UnityEngine.Time.time - this.lastTickTime;
				this.IdleTick(dt);
			}
		}
		this.lastTickTime = UnityEngine.Time.time;
	}

	// Token: 0x06000F6A RID: 3946 RVA: 0x00052F80 File Offset: 0x00051180
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if ((this.IsOnline() && !this.HasTarget()) || !this.targetVisible)
		{
			if (info.Initiator as global::AutoTurret != null)
			{
				return;
			}
			if (info.Initiator as global::SamSite != null)
			{
				return;
			}
			if (info.Initiator as global::GunTrap != null)
			{
				return;
			}
			global::BasePlayer basePlayer = info.Initiator as global::BasePlayer;
			if (!basePlayer || !this.IsAuthed(basePlayer))
			{
				this.SetTarget(info.Initiator as global::BaseCombatEntity);
				this.lastDamageEventTime = UnityEngine.Time.realtimeSinceStartupAsDouble;
			}
		}
	}

	// Token: 0x06000F6B RID: 3947 RVA: 0x00053024 File Offset: 0x00051224
	public void UpdateFacingToTarget(float dt)
	{
		if (this.target != null && this.targetVisible && !this.IsBeingControlled)
		{
			using (TimeWarning.New("AutoTurret.ServerTick.UpdateFacing", 0))
			{
				Vector3 vector = this.AimOffset(this.target);
				Vector3 position = this.eyePos.position;
				if (this.peekIndex != 0)
				{
					Vector3 b = position;
					Vector3.Distance(vector, b);
					Vector3 a = Vector3.Cross((vector - b).normalized, Vector3.up);
					vector += a * global::AutoTurret.visibilityOffsets[this.peekIndex];
				}
				Vector3 vector2 = (vector - position).normalized;
				if (this.currentAmmoGravity != 0f)
				{
					float num = 0.2f;
					if (this.target is global::BasePlayer)
					{
						float num2 = Mathf.Clamp01(this.target.WaterFactor()) * 1.8f;
						if (num2 > num)
						{
							num = num2;
						}
					}
					vector = this.target.transform.position + Vector3.up * num;
					float angle = this.GetAngle(position, vector, this.currentAmmoVelocity, this.currentAmmoGravity);
					Vector3 normalized = (vector.XZ3D() - position.XZ3D()).normalized;
					vector2 = Quaternion.LookRotation(normalized) * Quaternion.Euler(angle, 0f, 0f) * Vector3.forward;
				}
				this.aimDir = vector2;
			}
		}
		this.UpdateAiming(dt);
	}

	// Token: 0x06000F6C RID: 3948 RVA: 0x000531D4 File Offset: 0x000513D4
	public float GetAngle(Vector3 launchPosition, Vector3 targetPosition, float launchVelocity, float gravityScale)
	{
		float num = UnityEngine.Physics.gravity.y * gravityScale;
		float num2 = Vector3.Distance(launchPosition.XZ3D(), targetPosition.XZ3D());
		float num3 = launchPosition.y - targetPosition.y;
		float num4 = Mathf.Pow(launchVelocity, 2f);
		float num5 = Mathf.Pow(launchVelocity, 4f);
		float num6 = Mathf.Atan((num4 + Mathf.Sqrt(num5 - num * (num * Mathf.Pow(num2, 2f) + 2f * num3 * num4))) / (num * num2)) * 57.29578f;
		float num7 = Mathf.Atan((num4 - Mathf.Sqrt(num5 - num * (num * Mathf.Pow(num2, 2f) + 2f * num3 * num4))) / (num * num2)) * 57.29578f;
		if (float.IsNaN(num6) && float.IsNaN(num7))
		{
			return -45f;
		}
		if (float.IsNaN(num6))
		{
			return num7;
		}
		if (num6 <= num7)
		{
			return num7;
		}
		return num6;
	}

	// Token: 0x06000F6D RID: 3949 RVA: 0x000532C0 File Offset: 0x000514C0
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.AddSelfAuthorize(deployedBy);
	}

	// Token: 0x06000F6E RID: 3950 RVA: 0x000532D4 File Offset: 0x000514D4
	public override ItemContainerId GetIdealContainer(global::BasePlayer player, global::Item item, ItemMoveModifier modifier)
	{
		return default(ItemContainerId);
	}

	// Token: 0x06000F6F RID: 3951 RVA: 0x000532EC File Offset: 0x000514EC
	public override int GetIdealSlot(global::BasePlayer player, global::ItemContainer container, global::Item item)
	{
		bool flag = item.info.category == global::ItemCategory.Weapon;
		bool flag2 = item.info.category == global::ItemCategory.Ammunition;
		if (flag)
		{
			return 0;
		}
		if (flag2)
		{
			for (int i = 1; i < base.inventory.capacity; i++)
			{
				if (!base.inventory.SlotTaken(item, i))
				{
					return i;
				}
			}
		}
		return -1;
	}

	// Token: 0x06000F70 RID: 3952 RVA: 0x00053348 File Offset: 0x00051548
	public AutoTurret()
	{
		this.consumptionAmount = 10;
		this.bulletSpeed = 200f;
		this.playAmbientSounds = true;
		this.sightRange = 30f;
		this.focusSoundFreqMin = 2.5f;
		this.focusSoundFreqMax = 7f;
		this.authorizedPlayers = new HashSet<ulong>();
		this.nearbyTurrets = new HashSet<global::AutoTurret>();
		this.interferringTurrets = new HashSet<global::AutoTurret>();
		this.rcTurnSensitivity = 4f;
		this.rcIdentifier = "";
		this.maxInterference = -1f;
		this.attachedWeaponZOffsetScale = -0.5f;
		this.targetVisible = true;
		this.targetAimDir = Vector3.forward;
		this.lastSentAimDir = Vector3.forward;
		this.totalAmmoDirty = true;
		base..ctor();
	}

	// Token: 0x04000313 RID: 787
	public global::GameObjectRef gun_fire_effect;

	// Token: 0x04000314 RID: 788
	public global::GameObjectRef bulletEffect;

	// Token: 0x04000315 RID: 789
	public float bulletSpeed;

	// Token: 0x04000316 RID: 790
	public global::AmbienceEmitter ambienceEmitter;

	// Token: 0x04000317 RID: 791
	public bool playAmbientSounds;

	// Token: 0x04000318 RID: 792
	public GameObject assignDialog;

	// Token: 0x04000319 RID: 793
	public global::LaserBeam laserBeam;

	// Token: 0x0400031A RID: 794
	public global::BaseCombatEntity target;

	// Token: 0x0400031B RID: 795
	public Transform eyePos;

	// Token: 0x0400031C RID: 796
	public Transform muzzlePos;

	// Token: 0x0400031D RID: 797
	public Vector3 aimDir;

	// Token: 0x0400031E RID: 798
	public Transform gun_yaw;

	// Token: 0x0400031F RID: 799
	public Transform gun_pitch;

	// Token: 0x04000320 RID: 800
	public float sightRange;

	// Token: 0x04000321 RID: 801
	public global::SoundDefinition turnLoopDef;

	// Token: 0x04000322 RID: 802
	public global::SoundDefinition movementChangeDef;

	// Token: 0x04000323 RID: 803
	public global::SoundDefinition ambientLoopDef;

	// Token: 0x04000324 RID: 804
	public global::SoundDefinition focusCameraDef;

	// Token: 0x04000325 RID: 805
	public float focusSoundFreqMin;

	// Token: 0x04000326 RID: 806
	public float focusSoundFreqMax;

	// Token: 0x04000327 RID: 807
	public global::GameObjectRef peacekeeperToggleSound;

	// Token: 0x04000328 RID: 808
	public global::GameObjectRef onlineSound;

	// Token: 0x04000329 RID: 809
	public global::GameObjectRef offlineSound;

	// Token: 0x0400032A RID: 810
	public global::GameObjectRef targetAcquiredEffect;

	// Token: 0x0400032B RID: 811
	public global::GameObjectRef targetLostEffect;

	// Token: 0x0400032C RID: 812
	public global::GameObjectRef reloadEffect;

	// Token: 0x0400032D RID: 813
	public float aimCone;

	// Token: 0x0400032E RID: 814
	public const global::BaseEntity.Flags Flag_Peacekeeper = global::BaseEntity.Flags.Reserved1;

	// Token: 0x0400032F RID: 815
	public const global::BaseEntity.Flags Flag_Equipped = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04000330 RID: 816
	public const global::BaseEntity.Flags Flag_MaxAuths = global::BaseEntity.Flags.Reserved4;

	// Token: 0x04000331 RID: 817
	public const global::BaseEntity.Flags Flag_ShowAlphaCover = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04000332 RID: 818
	[NonSerialized]
	public HashSet<ulong> authorizedPlayers;

	// Token: 0x04000333 RID: 819
	public static int GlobalPowerCounter = 1;

	// Token: 0x04000334 RID: 820
	[NonSerialized]
	public int PowerOrder;

	// Token: 0x04000335 RID: 821
	public HashSet<global::AutoTurret> nearbyTurrets;

	// Token: 0x04000336 RID: 822
	private HashSet<global::AutoTurret> interferringTurrets;

	// Token: 0x04000337 RID: 823
	[ServerVar(Help = "How many milliseconds to spend on target scanning per frame")]
	public static float scan_budget_ms = 0.5f;

	// Token: 0x04000338 RID: 824
	[ServerVar(Help = "How many milliseconds to spend on ammo updating per frame")]
	public static float ammo_update_ms = 0.1f;

	// Token: 0x04000339 RID: 825
	[ServerVar(Help = "How many milliseconds to spend on a tick per frame")]
	public static float tick_update_ms = 1f;

	// Token: 0x0400033A RID: 826
	public static global::AutoTurret.UpdateAutoTurretScanQueue updateAutoTurretScanQueue = new global::AutoTurret.UpdateAutoTurretScanQueue();

	// Token: 0x0400033B RID: 827
	public static global::AutoTurret.UpdateAutoTurretAmmoQueue updateAutoTurretAmmoQueue = new global::AutoTurret.UpdateAutoTurretAmmoQueue();

	// Token: 0x0400033C RID: 828
	public static global::AutoTurret.UpdateAutoTurretTick updateTurretTick = new global::AutoTurret.UpdateAutoTurretTick();

	// Token: 0x0400033D RID: 829
	[Header("RC")]
	public float rcTurnSensitivity;

	// Token: 0x0400033E RID: 830
	public Transform RCEyes;

	// Token: 0x0400033F RID: 831
	public global::GameObjectRef IDPanelPrefab;

	// Token: 0x04000340 RID: 832
	public global::RemoteControllableControls rcControls;

	// Token: 0x04000341 RID: 833
	public string rcIdentifier;

	// Token: 0x04000344 RID: 836
	public global::TargetTrigger targetTrigger;

	// Token: 0x04000345 RID: 837
	public global::TriggerBase interferenceTrigger;

	// Token: 0x04000346 RID: 838
	public float maxInterference;

	// Token: 0x04000347 RID: 839
	public float attachedWeaponZOffsetScale;

	// Token: 0x04000348 RID: 840
	public Transform socketTransform;

	// Token: 0x04000349 RID: 841
	public bool authDirty;

	// Token: 0x0400034C RID: 844
	public double nextVisCheck;

	// Token: 0x0400034D RID: 845
	public double lastTargetSeenTime;

	// Token: 0x0400034E RID: 846
	private double lastDamageEventTime;

	// Token: 0x0400034F RID: 847
	private double lastScanTime;

	// Token: 0x04000350 RID: 848
	public bool targetVisible;

	// Token: 0x04000351 RID: 849
	public bool booting;

	// Token: 0x04000352 RID: 850
	public Vector3 targetAimDir;

	// Token: 0x04000353 RID: 851
	public const float bulletDamage = 15f;

	// Token: 0x04000354 RID: 852
	public global::RealTimeSinceEx timeSinceLastServerTick;

	// Token: 0x04000355 RID: 853
	public static HashSet<global::AutoTurret> interferenceUpdateList = new HashSet<global::AutoTurret>();

	// Token: 0x04000356 RID: 854
	private const float SlowProjectileSpeedMultplier = 2f;

	// Token: 0x04000357 RID: 855
	private const float SlowProjectileSpeedThreshold = 100f;

	// Token: 0x04000358 RID: 856
	protected Transform cachedTransf;

	// Token: 0x04000359 RID: 857
	private global::AutoTurret.YawPitchMode rotateMode;

	// Token: 0x0400035A RID: 858
	private Matrix4x4 toYawFromRoot;

	// Token: 0x0400035B RID: 859
	private Matrix4x4 toPitchFromRootOrYaw;

	// Token: 0x0400035C RID: 860
	private Matrix4x4 toRCEyesFromPitch;

	// Token: 0x0400035D RID: 861
	private Quaternion gunAimInitialYawRot;

	// Token: 0x0400035E RID: 862
	private Quaternion gunAimInitialPitchOrTotalRot;

	// Token: 0x0400035F RID: 863
	private Quaternion gunAimYawRotLS;

	// Token: 0x04000360 RID: 864
	private Quaternion gunAimPitchOrTotalRotLS;

	// Token: 0x04000361 RID: 865
	private Quaternion gunAimTotalRotWS;

	// Token: 0x04000362 RID: 866
	public Vector3 lastSentAimDir;

	// Token: 0x04000363 RID: 867
	public static float[] visibilityOffsets = new float[]
	{
		0f,
		0.15f,
		-0.15f
	};

	// Token: 0x04000364 RID: 868
	public int peekIndex;

	// Token: 0x04000365 RID: 869
	[NonSerialized]
	public int numConsecutiveMisses;

	// Token: 0x04000366 RID: 870
	private double nextIdleAimTime;

	// Token: 0x04000367 RID: 871
	[NonSerialized]
	public int totalAmmo;

	// Token: 0x04000368 RID: 872
	public double nextAmmoCheckTime;

	// Token: 0x04000369 RID: 873
	public bool totalAmmoDirty;

	// Token: 0x0400036A RID: 874
	public float currentAmmoGravity;

	// Token: 0x0400036B RID: 875
	public float currentAmmoVelocity;

	// Token: 0x0400036C RID: 876
	public global::HeldEntity AttachedWeapon;

	// Token: 0x0400036D RID: 877
	private bool shouldUpdateOnOutOfAmmo;

	// Token: 0x0400036E RID: 878
	private float lastTickTime;

	// Token: 0x0400036F RID: 879
	[NonSerialized]
	public int consumptionAmount;

	// Token: 0x02000087 RID: 135
	public class UpdateAutoTurretScanQueue : PersistentObjectWorkQueue<global::AutoTurret>
	{
		// Token: 0x06000F72 RID: 3954 RVA: 0x0005347C File Offset: 0x0005167C
		protected override void RunJob(global::AutoTurret entity)
		{
			if (!this.ShouldAdd(entity))
			{
				return;
			}
			entity.TargetScan();
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x00053490 File Offset: 0x00051690
		protected override bool ShouldAdd(global::AutoTurret entity)
		{
			return base.ShouldAdd(entity) && entity.IsValid();
		}
	}

	// Token: 0x02000088 RID: 136
	public class UpdateAutoTurretAmmoQueue : ObjectWorkQueue<global::AutoTurret>
	{
		// Token: 0x06000F75 RID: 3957 RVA: 0x000534AC File Offset: 0x000516AC
		protected override void RunJob(global::AutoTurret entity)
		{
			if (!this.ShouldAdd(entity))
			{
				return;
			}
			entity.UpdateTotalAmmo();
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x000534C0 File Offset: 0x000516C0
		protected override bool ShouldAdd(global::AutoTurret entity)
		{
			return base.ShouldAdd(entity) && entity.IsValid();
		}
	}

	// Token: 0x02000089 RID: 137
	public class UpdateAutoTurretTick : ObjectWorkQueue<global::AutoTurret>
	{
		// Token: 0x06000F78 RID: 3960 RVA: 0x000534DC File Offset: 0x000516DC
		protected override void RunJob(global::AutoTurret entity)
		{
			if (!this.ShouldAdd(entity))
			{
				return;
			}
			entity.RunScheduledTick();
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x000534F0 File Offset: 0x000516F0
		protected override bool ShouldAdd(global::AutoTurret entity)
		{
			return base.ShouldAdd(entity) && entity.IsValid();
		}
	}

	// Token: 0x0200008A RID: 138
	private enum YawPitchMode
	{
		// Token: 0x04000371 RID: 881
		Separate,
		// Token: 0x04000372 RID: 882
		Merged
	}
}
