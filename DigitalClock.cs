using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using TMPro;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001CC RID: 460
public class DigitalClock : global::IOEntity, global::INotifyLOD
{
	// Token: 0x06001FCF RID: 8143 RVA: 0x000C505C File Offset: 0x000C325C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DigitalClock.OnRpcMessage", 0))
		{
			if (rpc == 2287159130U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_SetAlarms ");
				}
				using (TimeWarning.New("RPC_SetAlarms", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2287159130U, "RPC_SetAlarms", this, player, 5UL))
						{
							return true;
						}
						long position = msg.read.Position;
						using (DigitalClockMessage digitalClockMessage = msg.read.Proto<DigitalClockMessage>(null))
						{
							using (List<DigitalClockAlarm>.Enumerator enumerator = digitalClockMessage.alarms.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									if (!global::BaseEntity.RPC_Server.InputValidation.Test(enumerator.Current.time))
									{
										return true;
									}
								}
							}
							msg.read.Position = position;
							if (!global::BaseEntity.RPC_Server.IsVisible.Test(2287159130U, "RPC_SetAlarms", this, player, 3f))
							{
								return true;
							}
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
							this.RPC_SetAlarms(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_SetAlarms", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001FD0 RID: 8144 RVA: 0x000C52D4 File Offset: 0x000C34D4
	private void OnMinute()
	{
		if (!base.IsOn())
		{
			return;
		}
		if (base.isServer)
		{
			this.CheckAlarms();
		}
	}

	// Token: 0x06001FD1 RID: 8145 RVA: 0x000C52F0 File Offset: 0x000C34F0
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
	}

	// Token: 0x06001FD2 RID: 8146 RVA: 0x000C52FC File Offset: 0x000C34FC
	public bool CanPlayerAdmin(global::BasePlayer player)
	{
		return player != null && player.CanBuild();
	}

	// Token: 0x06001FD3 RID: 8147 RVA: 0x000C5310 File Offset: 0x000C3510
	public override void ServerInit()
	{
		base.ServerInit();
		TOD_Sky.Instance.Components.Time.OnMinute += this.OnMinute;
	}

	// Token: 0x06001FD4 RID: 8148 RVA: 0x000C5338 File Offset: 0x000C3538
	private void CheckAlarms()
	{
		TimeSpan timeOfDay = TOD_Sky.Instance.Cycle.DateTime.TimeOfDay;
		foreach (global::DigitalClock.Alarm alarm in this.alarms)
		{
			if (alarm.active)
			{
				int hours = timeOfDay.Hours;
				TimeSpan time = alarm.time;
				if (hours == time.Hours)
				{
					int minutes = timeOfDay.Minutes;
					time = alarm.time;
					if (minutes == time.Minutes)
					{
						this.Ring();
					}
				}
			}
		}
	}

	// Token: 0x06001FD5 RID: 8149 RVA: 0x000C53DC File Offset: 0x000C35DC
	private void Ring()
	{
		if (Interface.CallHook("OnDigitalClockRing", this) != null)
		{
			return;
		}
		this.isRinging = true;
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPC_StartRinging"));
		base.Invoke(new Action(this.StopRinging), 5f);
		this.MarkDirty();
	}

	// Token: 0x06001FD6 RID: 8150 RVA: 0x000C542C File Offset: 0x000C362C
	private void StopRinging()
	{
		if (Interface.CallHook("OnDigitalClockRingStop", this) != null)
		{
			return;
		}
		this.isRinging = false;
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPC_StopRinging"));
		this.MarkDirty();
	}

	// Token: 0x06001FD7 RID: 8151 RVA: 0x000C545C File Offset: 0x000C365C
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(DigitalClockMessage)
	})]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_SetAlarms(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanPlayerAdmin(msg.player))
		{
			return;
		}
		DigitalClockMessage digitalClockMessage = msg.read.Proto<DigitalClockMessage>(null);
		if (Interface.CallHook("OnDigitalClockAlarmsSet", this, digitalClockMessage) != null)
		{
			return;
		}
		try
		{
			this.alarms.Clear();
			foreach (DigitalClockAlarm digitalClockAlarm in digitalClockMessage.alarms)
			{
				global::DigitalClock.Alarm item = new global::DigitalClock.Alarm(digitalClockAlarm.time.ToTimeSpan(), digitalClockAlarm.active);
				this.alarms.Add(item);
			}
			this.muted = digitalClockMessage.muted;
			this.MarkDirty();
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		finally
		{
			if (digitalClockMessage != null)
			{
				((IDisposable)digitalClockMessage).Dispose();
			}
		}
	}

	// Token: 0x06001FD8 RID: 8152 RVA: 0x000C5534 File Offset: 0x000C3734
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!this.isRinging)
		{
			return 0;
		}
		return base.GetPassthroughAmount(outputSlot);
	}

	// Token: 0x06001FD9 RID: 8153 RVA: 0x000C5548 File Offset: 0x000C3748
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.UpdateHasPower(inputAmount, inputSlot);
		if (inputAmount == 0)
		{
			this.ResetIOState();
		}
		base.SetFlag(global::BaseEntity.Flags.On, base.HasFlag(global::BaseEntity.Flags.Reserved8), false, true);
	}

	// Token: 0x06001FDA RID: 8154 RVA: 0x000C5570 File Offset: 0x000C3770
	public override void ResetIOState()
	{
		this.isRinging = false;
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06001FDB RID: 8155 RVA: 0x000C5584 File Offset: 0x000C3784
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.digitalClock = Facepunch.Pool.Get<ProtoBuf.DigitalClock>();
		List<DigitalClockAlarm> list = Facepunch.Pool.Get<List<DigitalClockAlarm>>();
		foreach (global::DigitalClock.Alarm alarm in this.alarms)
		{
			list.Add(new DigitalClockAlarm
			{
				active = alarm.active,
				time = alarm.time.ToFloat()
			});
		}
		info.msg.digitalClock.alarms = list;
		info.msg.digitalClock.muted = this.muted;
	}

	// Token: 0x06001FDC RID: 8156 RVA: 0x000C5640 File Offset: 0x000C3840
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.digitalClock != null)
		{
			this.alarms.Clear();
			foreach (DigitalClockAlarm alarm in info.msg.digitalClock.alarms)
			{
				this.alarms.Add(new global::DigitalClock.Alarm(alarm));
			}
			this.muted = info.msg.digitalClock.muted;
		}
	}

	// Token: 0x04000F84 RID: 3972
	[SerializeField]
	private TextMeshPro clockText;

	// Token: 0x04000F85 RID: 3973
	[SerializeField]
	private global::SoundDefinition ringingSoundDef;

	// Token: 0x04000F86 RID: 3974
	[SerializeField]
	private global::SoundDefinition ringingStartSoundDef;

	// Token: 0x04000F87 RID: 3975
	[SerializeField]
	private global::SoundDefinition ringingStopSoundDef;

	// Token: 0x04000F88 RID: 3976
	public global::GameObjectRef clockConfigPanel;

	// Token: 0x04000F89 RID: 3977
	public List<global::DigitalClock.Alarm> alarms = new List<global::DigitalClock.Alarm>();

	// Token: 0x04000F8A RID: 3978
	[HideInInspector]
	public bool muted;

	// Token: 0x04000F8B RID: 3979
	private bool isRinging;

	// Token: 0x04000F8C RID: 3980
	public const float ringDuration = 5f;

	// Token: 0x020001CD RID: 461
	public struct Alarm
	{
		// Token: 0x06001FDE RID: 8158 RVA: 0x000C56F0 File Offset: 0x000C38F0
		public Alarm(TimeSpan time, bool active)
		{
			this.time = time;
			this.active = active;
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x000C5700 File Offset: 0x000C3900
		public Alarm(DigitalClockAlarm alarm)
		{
			this.time = alarm.time.ToTimeSpan();
			this.active = alarm.active;
		}

		// Token: 0x04000F8D RID: 3981
		public TimeSpan time;

		// Token: 0x04000F8E RID: 3982
		public bool active;
	}
}
