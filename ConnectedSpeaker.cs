using System;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;

// Token: 0x020001AD RID: 429
public class ConnectedSpeaker : global::IOEntity
{
	// Token: 0x06001E34 RID: 7732 RVA: 0x000BC1EC File Offset: 0x000BA3EC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ConnectedSpeaker.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001E35 RID: 7733 RVA: 0x000BC22C File Offset: 0x000BA42C
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer && old.HasFlag(global::BaseEntity.Flags.Reserved8) != next.HasFlag(global::BaseEntity.Flags.Reserved8))
		{
			if (next.HasFlag(global::BaseEntity.Flags.Reserved8))
			{
				global::IAudioConnectionSource connectionSource = this.GetConnectionSource(this, global::BoomBox.BacktrackLength);
				if (connectionSource != null)
				{
					base.ClientRPC(global::RpcTarget.NetworkGroup("Client_PlayAudioFrom"), connectionSource.ToEntity().net.ID);
					this.connectedTo.Set(connectionSource.ToEntity());
					return;
				}
			}
			else if (this.connectedTo.IsSet)
			{
				base.ClientRPC(global::RpcTarget.NetworkGroup("Client_StopPlayingAudio"), this.connectedTo.uid);
				this.connectedTo.Set(null);
			}
		}
	}

	// Token: 0x06001E36 RID: 7734 RVA: 0x000BC308 File Offset: 0x000BA508
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.connectedSpeaker != null)
		{
			this.connectedTo.uid = info.msg.connectedSpeaker.connectedTo;
		}
	}

	// Token: 0x06001E37 RID: 7735 RVA: 0x000BC33C File Offset: 0x000BA53C
	private global::IAudioConnectionSource GetConnectionSource(global::IOEntity entity, int depth)
	{
		if (depth <= 0)
		{
			return null;
		}
		global::IOEntity.IOSlot[] inputs = entity.inputs;
		for (int i = 0; i < inputs.Length; i++)
		{
			global::IOEntity ioentity = inputs[i].connectedTo.Get(base.isServer);
			if (ioentity == this)
			{
				return null;
			}
			if (ioentity != null)
			{
				global::IAudioConnectionSource audioConnectionSource = ioentity as global::IAudioConnectionSource;
				if (audioConnectionSource != null)
				{
					return audioConnectionSource;
				}
			}
			if (ioentity != null)
			{
				global::IAudioConnectionSource connectionSource = this.GetConnectionSource(ioentity, depth - 1);
				if (connectionSource != null)
				{
					return connectionSource;
				}
			}
		}
		return null;
	}

	// Token: 0x06001E38 RID: 7736 RVA: 0x000BC3B8 File Offset: 0x000BA5B8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.connectedSpeaker == null)
		{
			info.msg.connectedSpeaker = Pool.Get<ProtoBuf.ConnectedSpeaker>();
		}
		info.msg.connectedSpeaker.connectedTo = this.connectedTo.uid;
	}

	// Token: 0x04000EBF RID: 3775
	public AudioSource SoundSource;

	// Token: 0x04000EC0 RID: 3776
	private global::EntityRef<global::IOEntity> connectedTo;

	// Token: 0x04000EC1 RID: 3777
	public global::VoiceProcessor VoiceProcessor;
}
