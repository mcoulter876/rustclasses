using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000284 RID: 644
public class RecorderTool : global::ThrownWeapon, global::ICassettePlayer
{
	// Token: 0x060029F6 RID: 10742 RVA: 0x00109230 File Offset: 0x00107430
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("RecorderTool.OnRpcMessage", 0))
		{
			if (rpc == 4278517885U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - OnCassetteRecordingEnded ");
				}
				using (TimeWarning.New("OnCassetteRecordingEnded", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4278517885U, "OnCassetteRecordingEnded", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(4278517885U, "OnCassetteRecordingEnded", this, player, false))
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
							this.OnCassetteRecordingEnded(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in OnCassetteRecordingEnded", true);
					}
				}
				return true;
			}
			if (rpc == 3075830603U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_TogglePlaying ");
				}
				using (TimeWarning.New("Server_TogglePlaying", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3075830603U, "Server_TogglePlaying", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3075830603U, "Server_TogglePlaying", this, player, false))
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
							this.Server_TogglePlaying(msg2);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Server_TogglePlaying", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170002DE RID: 734
	// (get) Token: 0x060029F7 RID: 10743 RVA: 0x0010957C File Offset: 0x0010777C
	// (set) Token: 0x060029F8 RID: 10744 RVA: 0x00109584 File Offset: 0x00107784
	public global::Cassette cachedCassette { get; set; }

	// Token: 0x170002DF RID: 735
	// (get) Token: 0x060029F9 RID: 10745 RVA: 0x00109590 File Offset: 0x00107790
	public Sprite LoadedCassetteIcon
	{
		get
		{
			if (!(this.cachedCassette != null))
			{
				return null;
			}
			return this.cachedCassette.HudSprite;
		}
	}

	// Token: 0x060029FA RID: 10746 RVA: 0x001095B0 File Offset: 0x001077B0
	private bool HasCassette()
	{
		return this.cachedCassette != null;
	}

	// Token: 0x170002E0 RID: 736
	// (get) Token: 0x060029FB RID: 10747 RVA: 0x001095C0 File Offset: 0x001077C0
	public global::BaseEntity ToBaseEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x060029FC RID: 10748 RVA: 0x001095C4 File Offset: 0x001077C4
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	public void Server_TogglePlaying(global::BaseEntity.RPCMessage msg)
	{
		bool b = msg.read.ReadByte() == 1;
		base.SetFlag(global::BaseEntity.Flags.On, b, false, true);
	}

	// Token: 0x060029FD RID: 10749 RVA: 0x001095EC File Offset: 0x001077EC
	public void OnCassetteInserted(global::Cassette c)
	{
		this.cachedCassette = c;
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_OnCassetteInserted"), c.net.ID);
	}

	// Token: 0x060029FE RID: 10750 RVA: 0x00109610 File Offset: 0x00107810
	public void OnCassetteRemoved(global::Cassette c)
	{
		this.cachedCassette = null;
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_OnCassetteRemoved"));
	}

	// Token: 0x060029FF RID: 10751 RVA: 0x0010962C File Offset: 0x0010782C
	protected override void SetUpThrownWeapon(global::BaseEntity ent, global::Item ownerItem)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer != null)
		{
			ent.OwnerID = ownerPlayer.userID;
		}
		global::DeployedRecorder deployedRecorder = ent as global::DeployedRecorder;
		if (deployedRecorder != null)
		{
			if (this.cachedCassette != null)
			{
				ownerItem.contents.itemList[0].SetParent(deployedRecorder.inventory);
			}
			deployedRecorder.ItemOwnership = ownerItem.TakeOwnershipShare();
		}
	}

	// Token: 0x06002A00 RID: 10752 RVA: 0x0010969C File Offset: 0x0010789C
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void OnCassetteRecordingEnded(global::BaseEntity.RPCMessage rpc)
	{
		if (this.GetItem() == null)
		{
			return;
		}
		this.GetItem().contents.itemList[0].SetItemOwnership(rpc.player, global::ItemOwnershipPhrases.Recorded);
	}

	// Token: 0x06002A01 RID: 10753 RVA: 0x001096D0 File Offset: 0x001078D0
	public override void OnHeldChanged()
	{
		base.OnHeldChanged();
		if (base.IsDisabled())
		{
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		}
	}

	// Token: 0x040016FD RID: 5885
	[ClientVar(Saved = true)]
	public static bool debugRecording;

	// Token: 0x040016FE RID: 5886
	public AudioSource RecorderAudioSource;

	// Token: 0x040016FF RID: 5887
	public global::SoundDefinition RecordStartSfx;

	// Token: 0x04001700 RID: 5888
	public global::SoundDefinition RewindSfx;

	// Token: 0x04001701 RID: 5889
	public global::SoundDefinition RecordFinishedSfx;

	// Token: 0x04001702 RID: 5890
	public global::SoundDefinition PlayTapeSfx;

	// Token: 0x04001703 RID: 5891
	public global::SoundDefinition StopTapeSfx;

	// Token: 0x04001704 RID: 5892
	public float ThrowScale = 3f;
}
