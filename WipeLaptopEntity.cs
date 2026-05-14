using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

// Token: 0x02000317 RID: 791
public class WipeLaptopEntity : global::BaseEntity
{
	// Token: 0x060032C4 RID: 12996 RVA: 0x00146154 File Offset: 0x00144354
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("WipeLaptopEntity.OnRpcMessage", 0))
		{
			if (rpc == 2017018603U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ArmLaptop ");
				}
				using (TimeWarning.New("ArmLaptop", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2017018603U, "ArmLaptop", this, player, 5f))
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
							this.ArmLaptop(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ArmLaptop", true);
					}
				}
				return true;
			}
			if (rpc == 2423597272U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DefuseLaptop ");
				}
				using (TimeWarning.New("DefuseLaptop", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2423597272U, "DefuseLaptop", this, player, 5f))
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
							this.DefuseLaptop(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in DefuseLaptop", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060032C5 RID: 12997 RVA: 0x00146470 File Offset: 0x00144670
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		info.msg.wipeLaptop = Facepunch.Pool.Get<WipeLaptop>();
		info.msg.wipeLaptop.timeLeft = (int)this.TimeLeft;
		info.msg.wipeLaptop.armTime = this.ArmTime;
		info.msg.wipeLaptop.disarmTime = this.DisarmTime;
		base.Save(info);
	}

	// Token: 0x060032C6 RID: 12998 RVA: 0x001464E0 File Offset: 0x001446E0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		if (info.msg.wipeLaptop != null)
		{
			this.TimeLeft = (float)info.msg.wipeLaptop.timeLeft;
			this.ArmTime = info.msg.wipeLaptop.armTime;
			this.DisarmTime = info.msg.wipeLaptop.disarmTime;
		}
		base.Load(info);
	}

	// Token: 0x060032C7 RID: 12999 RVA: 0x0014654C File Offset: 0x0014474C
	[global::BaseEntity.RPC_Server.IsVisible(5f)]
	[global::BaseEntity.RPC_Server]
	public void ArmLaptop(global::BaseEntity.RPCMessage msg)
	{
		if (msg.read.Int32() == 3 && !this.IsArmed())
		{
			this.SetArmed(true);
		}
	}

	// Token: 0x060032C8 RID: 13000 RVA: 0x0014656C File Offset: 0x0014476C
	private void OnArmLaptopStart()
	{
	}

	// Token: 0x060032C9 RID: 13001 RVA: 0x00146570 File Offset: 0x00144770
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(5f)]
	public void DefuseLaptop(global::BaseEntity.RPCMessage msg)
	{
		if (msg.read.Int32() == 3 && this.IsArmed())
		{
			this.SetArmed(false);
		}
	}

	// Token: 0x060032CA RID: 13002 RVA: 0x00146590 File Offset: 0x00144790
	private bool IsArmed()
	{
		return base.HasFlag(global::WipeLaptopEntity.ArmedFlag);
	}

	// Token: 0x060032CB RID: 13003 RVA: 0x001465A0 File Offset: 0x001447A0
	private void SetArmed(bool state)
	{
		base.SetFlag(global::WipeLaptopEntity.ArmedFlag, state, false, true);
	}

	// Token: 0x060032CC RID: 13004 RVA: 0x001465B0 File Offset: 0x001447B0
	public void SetTimeLeft(int seconds)
	{
		this.TimeLeft = (float)seconds;
		if (base.isServer)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x04001DD5 RID: 7637
	public static Translate.Phrase Phrase_Armed = new Translate.Phrase("laptop_armed", "Warhead Status: Armed");

	// Token: 0x04001DD6 RID: 7638
	public static Translate.Phrase Phrase_Disarmed = new Translate.Phrase("laptop_disarmed", "Warhead Status: Disarmed");

	// Token: 0x04001DD7 RID: 7639
	public static global::BaseEntity.Flags ArmedFlag = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001DD8 RID: 7640
	public float ArmTime = 5f;

	// Token: 0x04001DD9 RID: 7641
	public float DisarmTime = 5f;

	// Token: 0x04001DDA RID: 7642
	public TimeUntil TimeLeft;

	// Token: 0x04001DDB RID: 7643
	public Text MiddleText;

	// Token: 0x04001DDC RID: 7644
	private Translate.Phrase currentMiddlePhrase;
}
