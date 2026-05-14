using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001AB RID: 427
public class ComputerStation : global::BaseMountable
{
	// Token: 0x06001E0B RID: 7691 RVA: 0x000BAA70 File Offset: 0x000B8C70
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ComputerStation.OnRpcMessage", 0))
		{
			if (rpc == 481778085U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - AddBookmark ");
				}
				using (TimeWarning.New("AddBookmark", 0))
				{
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
							this.AddBookmark(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in AddBookmark", true);
					}
				}
				return true;
			}
			if (rpc == 3509814913U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - AdminForceAddBookmark ");
				}
				using (TimeWarning.New("AdminForceAddBookmark", 0))
				{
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
							this.AdminForceAddBookmark(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in AdminForceAddBookmark", true);
					}
				}
				return true;
			}
			if (rpc == 3237405565U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - AdminForceClearBookmarks ");
				}
				using (TimeWarning.New("AdminForceClearBookmarks", 0))
				{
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
							this.AdminForceClearBookmarks(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in AdminForceClearBookmarks", true);
					}
				}
				return true;
			}
			if (rpc == 4037724546U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - AdminForceDeleteBookmark ");
				}
				using (TimeWarning.New("AdminForceDeleteBookmark", 0))
				{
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
							this.AdminForceDeleteBookmark(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in AdminForceDeleteBookmark", true);
					}
				}
				return true;
			}
			if (rpc == 552248427U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - BeginControllingBookmark ");
				}
				using (TimeWarning.New("BeginControllingBookmark", 0))
				{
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
							this.BeginControllingBookmark(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in BeginControllingBookmark", true);
					}
				}
				return true;
			}
			if (rpc == 2498687923U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DeleteBookmark ");
				}
				using (TimeWarning.New("DeleteBookmark", 0))
				{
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
							this.DeleteBookmark(msg7);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in DeleteBookmark", true);
					}
				}
				return true;
			}
			if (rpc == 2139261430U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_DisconnectControl ");
				}
				using (TimeWarning.New("Server_DisconnectControl", 0))
				{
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
							this.Server_DisconnectControl(msg8);
						}
					}
					catch (Exception exception7)
					{
						Debug.LogException(exception7);
						player.Kick("RPC Error in Server_DisconnectControl", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001E0C RID: 7692 RVA: 0x000BB268 File Offset: 0x000B9468
	public bool AllowPings()
	{
		global::BaseEntity baseEntity = this.currentlyControllingEnt.Get(base.isServer);
		if (baseEntity != null)
		{
			global::IRemoteControllable remoteControllable = baseEntity as global::IRemoteControllable;
			if (remoteControllable != null && remoteControllable.CanPing)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001E0D RID: 7693 RVA: 0x000BB2A8 File Offset: 0x000B94A8
	public static bool IsValidIdentifier(string str)
	{
		return !string.IsNullOrEmpty(str) && str.Length <= 32 && str.IsAlphaNumeric();
	}

	// Token: 0x06001E0E RID: 7694 RVA: 0x000BB2C8 File Offset: 0x000B94C8
	public override void DestroyShared()
	{
		if (base.isServer && this.GetMounted())
		{
			this.StopControl(this.GetMounted());
		}
		base.DestroyShared();
	}

	// Token: 0x06001E0F RID: 7695 RVA: 0x000BB2F4 File Offset: 0x000B94F4
	public override void ServerInit()
	{
		base.ServerInit();
		base.Invoke(new Action(this.GatherStaticCameras), 5f);
	}

	// Token: 0x06001E10 RID: 7696 RVA: 0x000BB314 File Offset: 0x000B9514
	public void GatherStaticCameras()
	{
		if (Rust.Application.isLoadingSave)
		{
			base.Invoke(new Action(this.GatherStaticCameras), 1f);
			return;
		}
		if (this.isStatic && this.autoGatherRadius > 0f)
		{
			List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
			global::Vis.Entities<global::BaseEntity>(base.transform.position, this.autoGatherRadius, list, 256, QueryTriggerInteraction.Ignore);
			foreach (global::BaseEntity baseEntity in list)
			{
				global::IRemoteControllable component = baseEntity.GetComponent<global::IRemoteControllable>();
				if (component != null)
				{
					global::CCTV_RC component2 = baseEntity.GetComponent<global::CCTV_RC>();
					if (!(component2 == null) && component2.IsStatic() && !this.controlBookmarks.Contains(component.GetIdentifier()))
					{
						this.ForceAddBookmark(component.GetIdentifier());
					}
				}
			}
			Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		}
	}

	// Token: 0x06001E11 RID: 7697 RVA: 0x000BB404 File Offset: 0x000B9604
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.GatherStaticCameras();
	}

	// Token: 0x06001E12 RID: 7698 RVA: 0x000BB414 File Offset: 0x000B9614
	public void StopControl(global::BasePlayer ply)
	{
		global::BaseEntity baseEntity = this.currentlyControllingEnt.Get(true);
		if (baseEntity)
		{
			if (Interface.CallHook("OnBookmarkControlEnd", this, ply, baseEntity) != null)
			{
				return;
			}
			baseEntity.GetComponent<global::IRemoteControllable>().StopControl(new global::CameraViewerId(this.currentPlayerID, 0L));
		}
		if (ply)
		{
			ply.net.SwitchSecondaryGroup(null);
			ply.SetRcEntityPosition(null);
		}
		this.currentlyControllingEnt.uid = default(NetworkableId);
		this.currentPlayerID = 0UL;
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, false);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.SendControlBookmarks(ply);
		base.CancelInvoke(new Action(this.ControlCheck));
		Interface.CallHook("OnBookmarkControlEnded", this, ply, baseEntity);
		base.CancelInvoke(new Action(this.CheckCCTVAchievement));
	}

	// Token: 0x06001E13 RID: 7699 RVA: 0x000BB4F0 File Offset: 0x000B96F0
	public bool IsPlayerAtStation(global::BasePlayer player)
	{
		return player == this.GetMounted();
	}

	// Token: 0x06001E14 RID: 7700 RVA: 0x000BB500 File Offset: 0x000B9700
	[global::BaseEntity.RPC_Server]
	public void AdminForceDeleteBookmark(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.IsAdmin)
		{
			return;
		}
		string identifier = msg.read.String(256, false);
		this.RemoveBookmark(identifier, this.GetMounted());
	}

	// Token: 0x06001E15 RID: 7701 RVA: 0x000BB53C File Offset: 0x000B973C
	[global::BaseEntity.RPC_Server]
	public void AdminForceClearBookmarks(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.IsAdmin)
		{
			return;
		}
		this.controlBookmarks.Clear();
		global::BasePlayer mounted = this.GetMounted();
		if (mounted != null)
		{
			this.SendControlBookmarks(mounted);
			this.StopControl(mounted);
		}
	}

	// Token: 0x06001E16 RID: 7702 RVA: 0x000BB580 File Offset: 0x000B9780
	[global::BaseEntity.RPC_Server]
	public void DeleteBookmark(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.IsPlayerAtStation(player))
		{
			return;
		}
		if (this.isStatic)
		{
			return;
		}
		string identifier = msg.read.String(256, false);
		this.RemoveBookmark(identifier, player);
	}

	// Token: 0x06001E17 RID: 7703 RVA: 0x000BB5C4 File Offset: 0x000B97C4
	private void RemoveBookmark(string identifier, global::BasePlayer mountedPlayer = null)
	{
		if (!global::ComputerStation.IsValidIdentifier(identifier))
		{
			return;
		}
		if (this.controlBookmarks.Contains(identifier))
		{
			if (Interface.CallHook("OnBookmarkDelete", this, mountedPlayer, identifier) != null)
			{
				return;
			}
			this.controlBookmarks.Remove(identifier);
			if (mountedPlayer != null)
			{
				this.SendControlBookmarks(mountedPlayer);
				global::BaseEntity baseEntity = this.currentlyControllingEnt.Get(true);
				global::IRemoteControllable remoteControllable;
				if (baseEntity != null && baseEntity.TryGetComponent<global::IRemoteControllable>(out remoteControllable) && remoteControllable.GetIdentifier() == identifier)
				{
					this.StopControl(mountedPlayer);
				}
			}
		}
	}

	// Token: 0x06001E18 RID: 7704 RVA: 0x000BB64C File Offset: 0x000B984C
	[global::BaseEntity.RPC_Server]
	public void Server_DisconnectControl(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.IsPlayerAtStation(player))
		{
			return;
		}
		this.StopControl(player);
	}

	// Token: 0x06001E19 RID: 7705 RVA: 0x000BB674 File Offset: 0x000B9874
	[global::BaseEntity.RPC_Server]
	public void BeginControllingBookmark(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.IsPlayerAtStation(player))
		{
			return;
		}
		string text = msg.read.String(256, false);
		if (!global::ComputerStation.IsValidIdentifier(text))
		{
			return;
		}
		if (!this.controlBookmarks.Contains(text))
		{
			return;
		}
		global::IRemoteControllable remoteControllable = global::RemoteControlEntity.FindByID(text);
		if (remoteControllable == null)
		{
			return;
		}
		global::BaseEntity ent = remoteControllable.GetEnt();
		if (ent == null)
		{
			Debug.LogWarning("RC identifier " + text + " was found but has a null or destroyed entity, this should never happen");
			return;
		}
		if (!remoteControllable.CanControl(player.userID))
		{
			return;
		}
		if (Vector3.Distance(base.transform.position, ent.transform.position) >= remoteControllable.MaxRange)
		{
			return;
		}
		if (Interface.CallHook("OnBookmarkControl", this, player, text, remoteControllable) != null)
		{
			return;
		}
		global::BaseEntity baseEntity = this.currentlyControllingEnt.Get(true);
		if (baseEntity)
		{
			global::IRemoteControllable component = baseEntity.GetComponent<global::IRemoteControllable>();
			if (component != null)
			{
				component.StopControl(new global::CameraViewerId(this.currentPlayerID, 0L));
			}
			Interface.CallHook("OnBookmarkControlEnded", this, player, component);
		}
		player.net.SwitchSecondaryGroup(ent.net.group);
		player.SetRcEntityPosition(new Vector3?(ent.transform.position));
		this.currentlyControllingEnt.uid = ent.net.ID;
		this.currentPlayerID = player.userID;
		bool b = remoteControllable.InitializeControl(new global::CameraViewerId(this.currentPlayerID, 0L));
		base.SetFlag(global::BaseEntity.Flags.Reserved2, b, false, false);
		base.SendNetworkUpdateImmediate();
		this.SendControlBookmarks(player);
		if (GameInfo.HasAchievements && remoteControllable.GetEnt() is global::CCTV_RC)
		{
			base.InvokeRepeating(new Action(this.CheckCCTVAchievement), 1f, 3f);
		}
		Interface.CallHook("OnBookmarkControlStarted", this, player, text, remoteControllable);
		base.InvokeRepeating(new Action(this.ControlCheck), 0f, 0f);
	}

	// Token: 0x06001E1A RID: 7706 RVA: 0x000BB860 File Offset: 0x000B9A60
	public void CheckCCTVAchievement()
	{
		global::BasePlayer mounted = this.GetMounted();
		if (mounted != null)
		{
			global::BaseEntity baseEntity = this.currentlyControllingEnt.Get(true);
			if (baseEntity != null)
			{
				global::CCTV_RC cctv_RC = baseEntity as global::CCTV_RC;
				if (cctv_RC != null)
				{
					foreach (Connection connection in mounted.net.secondaryGroup.subscribers)
					{
						if (connection.active)
						{
							global::BasePlayer basePlayer = connection.player as global::BasePlayer;
							if (!(basePlayer == null))
							{
								Vector3 vector = basePlayer.CenterPoint();
								float num = Vector3.Dot((vector - cctv_RC.pitch.position).normalized, cctv_RC.pitch.forward);
								Vector3 vector2 = cctv_RC.pitch.InverseTransformPoint(vector);
								if (num > 0.6f && vector2.magnitude < 10f)
								{
									mounted.GiveAchievement("BIG_BROTHER", false);
									base.CancelInvoke(new Action(this.CheckCCTVAchievement));
									break;
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06001E1B RID: 7707 RVA: 0x000BB994 File Offset: 0x000B9B94
	public bool CanAddBookmark(global::BasePlayer player)
	{
		if (!this.IsPlayerAtStation(player))
		{
			return false;
		}
		if (this.isStatic)
		{
			return false;
		}
		if (UnityEngine.Time.realtimeSinceStartup < this.nextAddTime)
		{
			return false;
		}
		if (this.controlBookmarks.Count > 3)
		{
			player.ChatMessage("Too many bookmarks, delete some");
			return false;
		}
		return true;
	}

	// Token: 0x06001E1C RID: 7708 RVA: 0x000BB9E4 File Offset: 0x000B9BE4
	[global::BaseEntity.RPC_Server]
	public void AdminForceAddBookmark(global::BaseEntity.RPCMessage msg)
	{
		if (!msg.player.IsAdmin)
		{
			return;
		}
		string identifier = msg.read.String(256, false);
		this.ForceAddBookmark(identifier);
		global::BasePlayer mounted = this.GetMounted();
		if (mounted != null)
		{
			this.SendControlBookmarks(mounted);
		}
	}

	// Token: 0x06001E1D RID: 7709 RVA: 0x000BBA30 File Offset: 0x000B9C30
	public void ForceAddBookmark(string identifier)
	{
		if (this.controlBookmarks.Count >= 128)
		{
			return;
		}
		if (!global::ComputerStation.IsValidIdentifier(identifier))
		{
			return;
		}
		if (this.controlBookmarks.Contains(identifier))
		{
			return;
		}
		global::IRemoteControllable remoteControllable = global::RemoteControlEntity.FindByID(identifier);
		if (remoteControllable == null)
		{
			return;
		}
		if (remoteControllable.GetEnt() == null)
		{
			Debug.LogWarning("RC identifier " + identifier + " was found but has a null or destroyed entity, this should never happen");
			return;
		}
		this.controlBookmarks.Add(identifier);
	}

	// Token: 0x06001E1E RID: 7710 RVA: 0x000BBAA4 File Offset: 0x000B9CA4
	[global::BaseEntity.RPC_Server]
	public void AddBookmark(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.IsPlayerAtStation(player))
		{
			return;
		}
		if (this.isStatic)
		{
			return;
		}
		if (UnityEngine.Time.realtimeSinceStartup < this.nextAddTime)
		{
			player.ChatMessage("Slow down...");
			return;
		}
		if (this.controlBookmarks.Count >= 128)
		{
			player.ChatMessage("Too many bookmarks, delete some");
			return;
		}
		this.nextAddTime = UnityEngine.Time.realtimeSinceStartup + 1f;
		string text = msg.read.String(256, false);
		if (Interface.CallHook("OnBookmarkAdd", this, player, text) != null)
		{
			return;
		}
		this.ForceAddBookmark(text);
		this.SendControlBookmarks(player);
	}

	// Token: 0x06001E1F RID: 7711 RVA: 0x000BBB44 File Offset: 0x000B9D44
	public void ControlCheck()
	{
		bool flag = false;
		global::BaseEntity baseEntity = this.currentlyControllingEnt.Get(base.isServer);
		global::BasePlayer mounted = this.GetMounted();
		if (baseEntity && mounted)
		{
			global::IRemoteControllable component = baseEntity.GetComponent<global::IRemoteControllable>();
			if (component != null && component.CanControl(mounted.userID) && Vector3.Distance(base.transform.position, baseEntity.transform.position) < component.MaxRange)
			{
				flag = true;
				mounted.net.SwitchSecondaryGroup(baseEntity.net.group);
				mounted.SetRcEntityPosition(new Vector3?(baseEntity.transform.position));
			}
		}
		if (!flag)
		{
			this.StopControl(mounted);
		}
	}

	// Token: 0x06001E20 RID: 7712 RVA: 0x000BBBF8 File Offset: 0x000B9DF8
	public string GenerateControlBookmarkString()
	{
		return string.Join(";", this.controlBookmarks);
	}

	// Token: 0x06001E21 RID: 7713 RVA: 0x000BBC0C File Offset: 0x000B9E0C
	public void SendControlBookmarks(global::BasePlayer player)
	{
		if (player == null)
		{
			return;
		}
		string text = this.GenerateControlBookmarkString();
		if (Interface.CallHook("OnBookmarksSendControl", this, player, text) != null)
		{
			return;
		}
		base.ClientRPC(global::RpcTarget.Player("ReceiveBookmarks", player), text);
	}

	// Token: 0x06001E22 RID: 7714 RVA: 0x000BBC50 File Offset: 0x000B9E50
	public override void OnPlayerMounted()
	{
		base.OnPlayerMounted();
		global::BasePlayer mounted = this.GetMounted();
		if (mounted)
		{
			this.SendControlBookmarks(mounted);
		}
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
	}

	// Token: 0x06001E23 RID: 7715 RVA: 0x000BBC84 File Offset: 0x000B9E84
	public override void OnPlayerDismounted(global::BasePlayer player)
	{
		base.OnPlayerDismounted(player);
		this.StopControl(player);
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06001E24 RID: 7716 RVA: 0x000BBCA0 File Offset: 0x000B9EA0
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		if (base.HasFlag(global::BaseEntity.Flags.Reserved2) && this.currentlyControllingEnt.IsValid(true))
		{
			if (Interface.CallHook("OnBookmarkInput", this, player, inputState) != null)
			{
				return;
			}
			this.currentlyControllingEnt.Get(true).GetComponent<global::IRemoteControllable>().UserInput(inputState, new global::CameraViewerId(player.userID, 0L));
		}
	}

	// Token: 0x06001E25 RID: 7717 RVA: 0x000BBD0C File Offset: 0x000B9F0C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			info.msg.ioEntity = Facepunch.Pool.Get<ProtoBuf.IOEntity>();
			info.msg.ioEntity.genericEntRef1 = this.currentlyControllingEnt.uid;
			return;
		}
		info.msg.computerStation = Facepunch.Pool.Get<ProtoBuf.ComputerStation>();
		info.msg.computerStation.bookmarks = this.GenerateControlBookmarkString();
	}

	// Token: 0x06001E26 RID: 7718 RVA: 0x000BBD7C File Offset: 0x000B9F7C
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (!this.CanPlayerSeeMountAnchor(player))
		{
			return;
		}
		base.AttemptMount(player, doMountChecks);
	}

	// Token: 0x06001E27 RID: 7719 RVA: 0x000BBD90 File Offset: 0x000B9F90
	private bool CanPlayerSeeMountAnchor(global::BasePlayer player)
	{
		return !global::GamePhysics.CheckCapsule(player.eyes.position, this.mountAnchor.position + Vector3.up * 0.3f, 0.05f, 2097152, QueryTriggerInteraction.UseGlobal);
	}

	// Token: 0x06001E28 RID: 7720 RVA: 0x000BBDD0 File Offset: 0x000B9FD0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (!info.fromDisk)
		{
			if (info.msg.ioEntity != null)
			{
				this.currentlyControllingEnt.uid = info.msg.ioEntity.genericEntRef1;
				return;
			}
		}
		else if (info.msg.computerStation != null)
		{
			foreach (string text in info.msg.computerStation.bookmarks.Split(global::ComputerStation.BookmarkSplit, StringSplitOptions.RemoveEmptyEntries))
			{
				if (global::ComputerStation.IsValidIdentifier(text))
				{
					this.controlBookmarks.Add(text);
				}
			}
		}
	}

	// Token: 0x04000EA8 RID: 3752
	public const global::BaseEntity.Flags Flag_HasFullControl = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04000EA9 RID: 3753
	[Header("Computer")]
	public global::GameObjectRef menuPrefab;

	// Token: 0x04000EAA RID: 3754
	public global::ComputerMenu computerMenu;

	// Token: 0x04000EAB RID: 3755
	public global::EntityRef currentlyControllingEnt;

	// Token: 0x04000EAC RID: 3756
	public List<string> controlBookmarks = new List<string>();

	// Token: 0x04000EAD RID: 3757
	public Transform leftHandIKPosition;

	// Token: 0x04000EAE RID: 3758
	public Transform rightHandIKPosition;

	// Token: 0x04000EAF RID: 3759
	public global::SoundDefinition turnOnSoundDef;

	// Token: 0x04000EB0 RID: 3760
	public global::SoundDefinition turnOffSoundDef;

	// Token: 0x04000EB1 RID: 3761
	public global::SoundDefinition onLoopSoundDef;

	// Token: 0x04000EB2 RID: 3762
	public bool isStatic;

	// Token: 0x04000EB3 RID: 3763
	public float autoGatherRadius;

	// Token: 0x04000EB4 RID: 3764
	public ulong currentPlayerID;

	// Token: 0x04000EB5 RID: 3765
	public float nextAddTime;

	// Token: 0x04000EB6 RID: 3766
	public static readonly char[] BookmarkSplit = new char[]
	{
		';'
	};
}
