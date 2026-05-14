using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000177 RID: 375
public class Cassette : global::BaseEntity, global::IUGCBrowserEntity, global::IServerFileReceiver
{
	// Token: 0x06001C8E RID: 7310 RVA: 0x000AD19C File Offset: 0x000AB39C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Cassette.OnRpcMessage", 0))
		{
			if (rpc == 4031457637U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_MakeNewFile ");
				}
				using (TimeWarning.New("Server_MakeNewFile", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4031457637U, "Server_MakeNewFile", this, player, 1UL))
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
							this.Server_MakeNewFile(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_MakeNewFile", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001C8F RID: 7311 RVA: 0x000AD34C File Offset: 0x000AB54C
	[ServerVar]
	public static void ClearCassettes(ConsoleSystem.Arg arg)
	{
		int num = 0;
		foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
		{
			global::Cassette cassette = baseNetworkable as global::Cassette;
			if (cassette != null && cassette.ClearSavedAudio())
			{
				num++;
			}
		}
		arg.ReplyWith(string.Format("Deleted the contents of {0} cassettes", num));
	}

	// Token: 0x06001C90 RID: 7312 RVA: 0x000AD3C4 File Offset: 0x000AB5C4
	[ServerVar]
	public static void ClearCassettesByUser(ConsoleSystem.Arg arg)
	{
		ulong @uint = arg.GetUInt64(0, 0UL);
		int num = 0;
		foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
		{
			global::Cassette cassette = baseNetworkable as global::Cassette;
			if (cassette != null && cassette.CreatorSteamId == @uint)
			{
				cassette.ClearSavedAudio();
				num++;
			}
		}
		arg.ReplyWith(string.Format("Deleted {0} cassettes recorded by {1}", num, @uint));
	}

	// Token: 0x170001AF RID: 431
	// (get) Token: 0x06001C91 RID: 7313 RVA: 0x000AD454 File Offset: 0x000AB654
	// (set) Token: 0x06001C92 RID: 7314 RVA: 0x000AD45C File Offset: 0x000AB65C
	public uint AudioId { get; private set; }

	// Token: 0x170001B0 RID: 432
	// (get) Token: 0x06001C93 RID: 7315 RVA: 0x000AD468 File Offset: 0x000AB668
	public global::SoundDefinition PreloadedAudio
	{
		get
		{
			return this.PreloadContent.GetSoundContent(this.preloadedAudioId, this.PreloadType);
		}
	}

	// Token: 0x06001C94 RID: 7316 RVA: 0x000AD484 File Offset: 0x000AB684
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.cassette != null)
		{
			uint audioId = this.AudioId;
			this.AudioId = info.msg.cassette.audioId;
			this.CreatorSteamId = info.msg.cassette.creatorSteamId;
			this.preloadedAudioId = info.msg.cassette.preloadAudioId;
			if (base.isServer && info.msg.cassette.holder.IsValid)
			{
				global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(info.msg.cassette.holder);
				if (baseNetworkable != null)
				{
					global::ICassettePlayer cassettePlayer = baseNetworkable as global::ICassettePlayer;
					if (cassettePlayer != null)
					{
						this.currentCassettePlayer = cassettePlayer;
					}
				}
			}
		}
	}

	// Token: 0x06001C95 RID: 7317 RVA: 0x000AD548 File Offset: 0x000AB748
	public void AssignPreloadContent()
	{
		switch (this.PreloadType)
		{
		case global::PreloadedCassetteContent.PreloadType.Short:
			this.preloadedAudioId = UnityEngine.Random.Range(0, this.PreloadContent.ShortTapeContent.Length);
			return;
		case global::PreloadedCassetteContent.PreloadType.Medium:
			this.preloadedAudioId = UnityEngine.Random.Range(0, this.PreloadContent.MediumTapeContent.Length);
			return;
		case global::PreloadedCassetteContent.PreloadType.Long:
			this.preloadedAudioId = UnityEngine.Random.Range(0, this.PreloadContent.LongTapeContent.Length);
			return;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x170001B1 RID: 433
	// (get) Token: 0x06001C96 RID: 7318 RVA: 0x000AD5C4 File Offset: 0x000AB7C4
	public override bool ShouldTransferAssociatedFiles
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001C97 RID: 7319 RVA: 0x000AD5C8 File Offset: 0x000AB7C8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.cassette = Facepunch.Pool.Get<ProtoBuf.Cassette>();
		info.msg.cassette.audioId = this.AudioId;
		info.msg.cassette.creatorSteamId = this.CreatorSteamId;
		info.msg.cassette.preloadAudioId = this.preloadedAudioId;
		if (!this.currentCassettePlayer.IsUnityNull<global::ICassettePlayer>() && this.currentCassettePlayer.ToBaseEntity.IsValid())
		{
			info.msg.cassette.holder = this.currentCassettePlayer.ToBaseEntity.net.ID;
		}
	}

	// Token: 0x06001C98 RID: 7320 RVA: 0x000AD674 File Offset: 0x000AB874
	public override void OnParentChanging(global::BaseEntity oldParent, global::BaseEntity newParent)
	{
		base.OnParentChanging(oldParent, newParent);
		global::ICassettePlayer cassettePlayer = this.currentCassettePlayer;
		if (cassettePlayer != null)
		{
			cassettePlayer.OnCassetteRemoved(this);
		}
		this.currentCassettePlayer = null;
		if (newParent != null)
		{
			global::ICassettePlayer cassettePlayer2 = newParent as global::ICassettePlayer;
			if (cassettePlayer2 != null)
			{
				base.Invoke(new Action(this.DelayedCassetteInserted), 0.1f);
				this.currentCassettePlayer = cassettePlayer2;
			}
		}
	}

	// Token: 0x06001C99 RID: 7321 RVA: 0x000AD6D4 File Offset: 0x000AB8D4
	public void DelayedCassetteInserted()
	{
		if (this.currentCassettePlayer != null)
		{
			this.currentCassettePlayer.OnCassetteInserted(this);
		}
	}

	// Token: 0x06001C9A RID: 7322 RVA: 0x000AD6EC File Offset: 0x000AB8EC
	public void SetAudioId(uint id, ulong userId)
	{
		this.AudioId = id;
		this.CreatorSteamId = userId;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001C9B RID: 7323 RVA: 0x000AD704 File Offset: 0x000AB904
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	public void Server_MakeNewFile(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		if (base.GetParentEntity() != null)
		{
			global::HeldEntity heldEntity = base.GetParentEntity() as global::HeldEntity;
			if (heldEntity != null && heldEntity.GetOwnerPlayer() != msg.player)
			{
				Debug.Log("Player mismatch!");
				return;
			}
		}
		byte[] data = msg.read.BytesWithSize(10485760U, false);
		ulong userId = msg.read.UInt64();
		if (!global::Cassette.IsOggValid(data, this))
		{
			return;
		}
		global::FileStorage.server.RemoveAllByEntity(this.net.ID);
		uint id = global::FileStorage.server.Store(data, global::FileStorage.Type.ogg, this.net.ID, 0U);
		this.SetAudioId(id, userId);
	}

	// Token: 0x06001C9C RID: 7324 RVA: 0x000AD7BC File Offset: 0x000AB9BC
	public bool ClearSavedAudio()
	{
		if (this.AudioId == 0U)
		{
			return false;
		}
		global::FileStorage.server.RemoveAllByEntity(this.net.ID);
		this.AudioId = 0U;
		this.CreatorSteamId = 0UL;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return true;
	}

	// Token: 0x06001C9D RID: 7325 RVA: 0x000AD7F4 File Offset: 0x000AB9F4
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		this.ClearSavedAudio();
	}

	// Token: 0x170001B2 RID: 434
	// (get) Token: 0x06001C9E RID: 7326 RVA: 0x000AD804 File Offset: 0x000ABA04
	public uint[] GetContentCRCs
	{
		get
		{
			if (this.AudioId <= 0U)
			{
				return Array.Empty<uint>();
			}
			return new uint[]
			{
				this.AudioId
			};
		}
	}

	// Token: 0x06001C9F RID: 7327 RVA: 0x000AD824 File Offset: 0x000ABA24
	public void ClearContent()
	{
		this.AudioId = 0U;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x170001B3 RID: 435
	// (get) Token: 0x06001CA0 RID: 7328 RVA: 0x000AD834 File Offset: 0x000ABA34
	public global::UGCType ContentType
	{
		get
		{
			return global::UGCType.AudioOgg;
		}
	}

	// Token: 0x170001B4 RID: 436
	// (get) Token: 0x06001CA1 RID: 7329 RVA: 0x000AD838 File Offset: 0x000ABA38
	public List<ulong> EditingHistory
	{
		get
		{
			return new List<ulong>
			{
				this.CreatorSteamId
			};
		}
	}

	// Token: 0x170001B5 RID: 437
	// (get) Token: 0x06001CA2 RID: 7330 RVA: 0x000AD84C File Offset: 0x000ABA4C
	public global::BaseNetworkable UgcEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x170001B6 RID: 438
	// (get) Token: 0x06001CA3 RID: 7331 RVA: 0x000AD850 File Offset: 0x000ABA50
	public string ContentString
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x06001CA4 RID: 7332 RVA: 0x000AD858 File Offset: 0x000ABA58
	public static bool IsOggValid(byte[] data, global::Cassette c)
	{
		return global::Cassette.IsOggValid(data, c.MaxCassetteLength);
	}

	// Token: 0x06001CA5 RID: 7333 RVA: 0x000AD868 File Offset: 0x000ABA68
	public static bool IsOggValid(byte[] data, float maxLength)
	{
		if (data == null)
		{
			return false;
		}
		if (global::Cassette.ByteToMegabyte(data.Length) >= global::Cassette.MaxCassetteFileSizeMB)
		{
			Debug.Log("Audio file is too large! Aborting");
			return false;
		}
		double oggLength = global::Cassette.GetOggLength(data);
		if (oggLength > (double)(maxLength * 1.2f))
		{
			Debug.Log(string.Format("Audio duration is longer than cassette limit! {0} > {1}", oggLength, maxLength * 1.2f));
			return false;
		}
		return true;
	}

	// Token: 0x06001CA6 RID: 7334 RVA: 0x000AD8CC File Offset: 0x000ABACC
	public static float ByteToMegabyte(int byteSize)
	{
		return (float)byteSize / 1024f / 1024f;
	}

	// Token: 0x06001CA7 RID: 7335 RVA: 0x000AD8DC File Offset: 0x000ABADC
	public static double GetOggLength(byte[] t)
	{
		int num = t.Length;
		long num2 = -1L;
		int num3 = -1;
		for (int i = num - 1 - 8 - 2 - 4; i >= 0; i--)
		{
			if (t[i] == 79 && t[i + 1] == 103 && t[i + 2] == 103 && t[i + 3] == 83)
			{
				num2 = BitConverter.ToInt64(new byte[]
				{
					t[i + 6],
					t[i + 7],
					t[i + 8],
					t[i + 9],
					t[i + 10],
					t[i + 11],
					t[i + 12],
					t[i + 13]
				}, 0);
				break;
			}
		}
		for (int j = 0; j < num - 8 - 2 - 4; j++)
		{
			if (t[j] == 118 && t[j + 1] == 111 && t[j + 2] == 114 && t[j + 3] == 98 && t[j + 4] == 105 && t[j + 5] == 115)
			{
				num3 = BitConverter.ToInt32(new byte[]
				{
					t[j + 11],
					t[j + 12],
					t[j + 13],
					t[j + 14]
				}, 0);
				break;
			}
		}
		if (global::RecorderTool.debugRecording)
		{
			Debug.Log(string.Format("{0} / {1}", num2, num3));
		}
		return (double)num2 / (double)num3;
	}

	// Token: 0x04000CEE RID: 3310
	public float MaxCassetteLength = 15f;

	// Token: 0x04000CEF RID: 3311
	[ReplicatedVar]
	public static float MaxCassetteFileSizeMB = 5f;

	// Token: 0x04000CF1 RID: 3313
	public ulong CreatorSteamId;

	// Token: 0x04000CF2 RID: 3314
	public global::PreloadedCassetteContent.PreloadType PreloadType;

	// Token: 0x04000CF3 RID: 3315
	public global::PreloadedCassetteContent PreloadContent;

	// Token: 0x04000CF4 RID: 3316
	public global::SoundDefinition InsertCassetteSfx;

	// Token: 0x04000CF5 RID: 3317
	public int ViewmodelIndex;

	// Token: 0x04000CF6 RID: 3318
	public Sprite HudSprite;

	// Token: 0x04000CF7 RID: 3319
	public int MaximumVoicemailSlots = 1;

	// Token: 0x04000CF8 RID: 3320
	public int preloadedAudioId;

	// Token: 0x04000CF9 RID: 3321
	public global::ICassettePlayer currentCassettePlayer;
}
