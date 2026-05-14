using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.Audio;

// Token: 0x0200023C RID: 572
public class MicrophoneStand : global::BaseMountable
{
	// Token: 0x06002596 RID: 9622 RVA: 0x000EAB7C File Offset: 0x000E8D7C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("MicrophoneStand.OnRpcMessage", 0))
		{
			if (rpc == 1420522459U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetMode ");
				}
				using (TimeWarning.New("SetMode", 0))
				{
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage mode = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetMode(mode);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SetMode", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002597 RID: 9623 RVA: 0x000EACB0 File Offset: 0x000E8EB0
	[global::BaseEntity.RPC_Server]
	public void SetMode(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != this.GetMounted())
		{
			return;
		}
		global::MicrophoneStand.SpeechMode speechMode = (global::MicrophoneStand.SpeechMode)msg.read.Int32();
		if (speechMode != this.currentSpeechMode)
		{
			this.currentSpeechMode = speechMode;
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06002598 RID: 9624 RVA: 0x000EACF4 File Offset: 0x000E8EF4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.microphoneStand == null)
		{
			info.msg.microphoneStand = Facepunch.Pool.Get<ProtoBuf.MicrophoneStand>();
		}
		info.msg.microphoneStand.microphoneMode = (int)this.currentSpeechMode;
		info.msg.microphoneStand.IORef = this.ioEntity.uid;
	}

	// Token: 0x06002599 RID: 9625 RVA: 0x000EAD58 File Offset: 0x000E8F58
	public void SpawnChildEntity()
	{
		global::MicrophoneStandIOEntity microphoneStandIOEntity = global::GameManager.server.CreateEntity(this.IOSubEntity.resourcePath, this.IOSubEntitySpawnPos.localPosition, this.IOSubEntitySpawnPos.localRotation, true) as global::MicrophoneStandIOEntity;
		microphoneStandIOEntity.enableSaving = this.enableSaving;
		microphoneStandIOEntity.SetParent(this, false, false);
		microphoneStandIOEntity.Spawn();
		this.ioEntity.Set(microphoneStandIOEntity);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600259A RID: 9626 RVA: 0x000EADC8 File Offset: 0x000E8FC8
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.SpawnChildEntity();
	}

	// Token: 0x0600259B RID: 9627 RVA: 0x000EADDC File Offset: 0x000E8FDC
	public override void PostMapEntitySpawn()
	{
		base.PostMapEntitySpawn();
		if (this.IsStatic)
		{
			this.SpawnChildEntity();
			int num = 128;
			List<global::ConnectedSpeaker> list = Facepunch.Pool.Get<List<global::ConnectedSpeaker>>();
			global::GamePhysics.OverlapSphere<global::ConnectedSpeaker>(base.transform.position, (float)num, list, 256, QueryTriggerInteraction.Ignore);
			global::IOEntity ioentity = this.ioEntity.Get(true);
			List<global::MicrophoneStand> list2 = Facepunch.Pool.Get<List<global::MicrophoneStand>>();
			int num2 = 0;
			foreach (global::ConnectedSpeaker connectedSpeaker in list)
			{
				bool flag = true;
				list2.Clear();
				global::GamePhysics.OverlapSphere<global::MicrophoneStand>(connectedSpeaker.transform.position, (float)num, list2, 256, QueryTriggerInteraction.Ignore);
				if (list2.Count > 1)
				{
					float num3 = base.Distance(connectedSpeaker);
					foreach (global::MicrophoneStand microphoneStand in list2)
					{
						if (!microphoneStand.isClient && microphoneStand.Distance(connectedSpeaker) < num3)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					ioentity.outputs[0].connectedTo.Set(connectedSpeaker);
					connectedSpeaker.inputs[0].connectedTo.Set(ioentity);
					ioentity = connectedSpeaker;
					num2++;
				}
			}
			Facepunch.Pool.FreeUnmanaged<global::ConnectedSpeaker>(ref list);
			Facepunch.Pool.FreeUnmanaged<global::MicrophoneStand>(ref list2);
		}
	}

	// Token: 0x0600259C RID: 9628 RVA: 0x000EAF4C File Offset: 0x000E914C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.microphoneStand != null)
		{
			this.currentSpeechMode = (global::MicrophoneStand.SpeechMode)info.msg.microphoneStand.microphoneMode;
			this.ioEntity.uid = info.msg.microphoneStand.IORef;
		}
	}

	// Token: 0x040013E2 RID: 5090
	public global::VoiceProcessor VoiceProcessor;

	// Token: 0x040013E3 RID: 5091
	public AudioSource VoiceSource;

	// Token: 0x040013E4 RID: 5092
	private global::MicrophoneStand.SpeechMode currentSpeechMode;

	// Token: 0x040013E5 RID: 5093
	public AudioMixerGroup NormalMix;

	// Token: 0x040013E6 RID: 5094
	public AudioMixerGroup HighPitchMix;

	// Token: 0x040013E7 RID: 5095
	public AudioMixerGroup LowPitchMix;

	// Token: 0x040013E8 RID: 5096
	public Translate.Phrase NormalPhrase = new Translate.Phrase("microphone_normal", "Normal");

	// Token: 0x040013E9 RID: 5097
	public Translate.Phrase NormalDescPhrase = new Translate.Phrase("microphone_normal_desc", "No voice effect");

	// Token: 0x040013EA RID: 5098
	public Translate.Phrase HighPitchPhrase = new Translate.Phrase("microphone_high", "High Pitch");

	// Token: 0x040013EB RID: 5099
	public Translate.Phrase HighPitchDescPhrase = new Translate.Phrase("microphone_high_desc", "High pitch voice");

	// Token: 0x040013EC RID: 5100
	public Translate.Phrase LowPitchPhrase = new Translate.Phrase("microphone_low", "Low");

	// Token: 0x040013ED RID: 5101
	public Translate.Phrase LowPitchDescPhrase = new Translate.Phrase("microphone_low_desc", "Low pitch voice");

	// Token: 0x040013EE RID: 5102
	public global::GameObjectRef IOSubEntity;

	// Token: 0x040013EF RID: 5103
	public Transform IOSubEntitySpawnPos;

	// Token: 0x040013F0 RID: 5104
	public bool IsStatic;

	// Token: 0x040013F1 RID: 5105
	public global::EntityRef<global::IOEntity> ioEntity;

	// Token: 0x0200023D RID: 573
	public enum SpeechMode
	{
		// Token: 0x040013F3 RID: 5107
		Normal,
		// Token: 0x040013F4 RID: 5108
		HighPitch,
		// Token: 0x040013F5 RID: 5109
		LowPitch
	}
}
