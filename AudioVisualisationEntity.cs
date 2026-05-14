using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000082 RID: 130
public class AudioVisualisationEntity : global::IOEntity
{
	// Token: 0x06000ED0 RID: 3792 RVA: 0x0004E77C File Offset: 0x0004C97C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("AudioVisualisationEntity.OnRpcMessage", 0))
		{
			if (rpc == 4002266471U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerUpdateSettings ");
				}
				using (TimeWarning.New("ServerUpdateSettings", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4002266471U, "ServerUpdateSettings", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4002266471U, "ServerUpdateSettings", this, player, 3f))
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
							this.ServerUpdateSettings(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ServerUpdateSettings", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x0004E94C File Offset: 0x0004CB4C
	// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x0004E954 File Offset: 0x0004CB54
	public global::AudioVisualisationEntity.LightColour currentColour { get; private set; }

	// Token: 0x1700006A RID: 106
	// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x0004E960 File Offset: 0x0004CB60
	// (set) Token: 0x06000ED4 RID: 3796 RVA: 0x0004E968 File Offset: 0x0004CB68
	public global::AudioVisualisationEntity.VolumeSensitivity currentVolumeSensitivity { get; private set; } = global::AudioVisualisationEntity.VolumeSensitivity.Medium;

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x0004E974 File Offset: 0x0004CB74
	// (set) Token: 0x06000ED6 RID: 3798 RVA: 0x0004E97C File Offset: 0x0004CB7C
	public global::AudioVisualisationEntity.Speed currentSpeed { get; private set; } = global::AudioVisualisationEntity.Speed.Medium;

	// Token: 0x1700006C RID: 108
	// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x0004E988 File Offset: 0x0004CB88
	// (set) Token: 0x06000ED8 RID: 3800 RVA: 0x0004E990 File Offset: 0x0004CB90
	public int currentGradient { get; private set; }

	// Token: 0x06000ED9 RID: 3801 RVA: 0x0004E99C File Offset: 0x0004CB9C
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer && old.HasFlag(global::BaseEntity.Flags.Reserved8) != next.HasFlag(global::BaseEntity.Flags.Reserved8) && next.HasFlag(global::BaseEntity.Flags.Reserved8))
		{
			int num = global::BoomBox.BacktrackLength * 4;
			global::IOEntity audioSource = this.GetAudioSource(this, ref num);
			if (audioSource != null)
			{
				base.ClientRPC(global::RpcTarget.NetworkGroup("Client_PlayAudioFrom"), audioSource.net.ID);
			}
			this.connectedTo.Set(audioSource);
		}
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x0004EA44 File Offset: 0x0004CC44
	private global::IOEntity GetAudioSource(global::IOEntity entity, ref int depth)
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
			global::IAudioConnectionSource audioConnectionSource;
			if (ioentity != null && ioentity.TryGetComponent<global::IAudioConnectionSource>(out audioConnectionSource))
			{
				return ioentity;
			}
			global::AudioVisualisationEntity audioVisualisationEntity;
			if (ioentity != null && ioentity.TryGetComponent<global::AudioVisualisationEntity>(out audioVisualisationEntity) && audioVisualisationEntity.connectedTo.IsSet)
			{
				return audioVisualisationEntity.connectedTo.Get(base.isServer) as global::IOEntity;
			}
			if (ioentity != null)
			{
				depth--;
				ioentity = this.GetAudioSource(ioentity, ref depth);
				global::IAudioConnectionSource audioConnectionSource2;
				if (ioentity != null && ioentity.TryGetComponent<global::IAudioConnectionSource>(out audioConnectionSource2))
				{
					return ioentity;
				}
			}
		}
		return null;
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x0004EB10 File Offset: 0x0004CD10
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.connectedSpeaker == null)
		{
			info.msg.connectedSpeaker = Facepunch.Pool.Get<ProtoBuf.ConnectedSpeaker>();
		}
		info.msg.connectedSpeaker.connectedTo = this.connectedTo.uid;
		if (info.msg.audioEntity == null)
		{
			info.msg.audioEntity = Facepunch.Pool.Get<AudioEntity>();
		}
		info.msg.audioEntity.colourMode = (int)this.currentColour;
		info.msg.audioEntity.volumeRange = (int)this.currentVolumeSensitivity;
		info.msg.audioEntity.speed = (int)this.currentSpeed;
		info.msg.audioEntity.gradient = this.currentGradient;
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x0004EBD4 File Offset: 0x0004CDD4
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void ServerUpdateSettings(global::BaseEntity.RPCMessage msg)
	{
		int num = msg.read.Int32();
		int num2 = msg.read.Int32();
		int num3 = msg.read.Int32();
		int num4 = msg.read.Int32();
		if (this.currentColour != (global::AudioVisualisationEntity.LightColour)num || this.currentVolumeSensitivity != (global::AudioVisualisationEntity.VolumeSensitivity)num2 || this.currentSpeed != (global::AudioVisualisationEntity.Speed)num3 || this.currentGradient != num4)
		{
			this.currentColour = (global::AudioVisualisationEntity.LightColour)num;
			this.currentVolumeSensitivity = (global::AudioVisualisationEntity.VolumeSensitivity)num2;
			this.currentSpeed = (global::AudioVisualisationEntity.Speed)num3;
			this.currentGradient = num4;
			this.MarkDirty();
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06000EDD RID: 3805 RVA: 0x0004EC60 File Offset: 0x0004CE60
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.audioEntity != null)
		{
			this.currentColour = (global::AudioVisualisationEntity.LightColour)info.msg.audioEntity.colourMode;
			this.currentVolumeSensitivity = (global::AudioVisualisationEntity.VolumeSensitivity)info.msg.audioEntity.volumeRange;
			this.currentSpeed = (global::AudioVisualisationEntity.Speed)info.msg.audioEntity.speed;
			this.currentGradient = info.msg.audioEntity.gradient;
		}
		if (info.msg.connectedSpeaker != null)
		{
			this.connectedTo.uid = info.msg.connectedSpeaker.connectedTo;
		}
	}

	// Token: 0x040002FF RID: 767
	private global::EntityRef<global::BaseEntity> connectedTo;

	// Token: 0x04000303 RID: 771
	public global::GameObjectRef SettingsDialog;

	// Token: 0x02000083 RID: 131
	public enum LightColour
	{
		// Token: 0x04000306 RID: 774
		Red,
		// Token: 0x04000307 RID: 775
		Green,
		// Token: 0x04000308 RID: 776
		Blue,
		// Token: 0x04000309 RID: 777
		Yellow,
		// Token: 0x0400030A RID: 778
		Pink
	}

	// Token: 0x02000084 RID: 132
	public enum VolumeSensitivity
	{
		// Token: 0x0400030C RID: 780
		Small,
		// Token: 0x0400030D RID: 781
		Medium,
		// Token: 0x0400030E RID: 782
		Large
	}

	// Token: 0x02000085 RID: 133
	public enum Speed
	{
		// Token: 0x04000310 RID: 784
		Low,
		// Token: 0x04000311 RID: 785
		Medium,
		// Token: 0x04000312 RID: 786
		High
	}
}
