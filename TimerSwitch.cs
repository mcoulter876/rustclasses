using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002DD RID: 733
public class TimerSwitch : global::IOEntity
{
	// Token: 0x06002F4E RID: 12110 RVA: 0x0012E9D4 File Offset: 0x0012CBD4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TimerSwitch.OnRpcMessage", 0))
		{
			if (rpc == 4167839872U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SVSwitch ");
				}
				using (TimeWarning.New("SVSwitch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4167839872U, "SVSwitch", this, player, 3f))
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
							this.SVSwitch(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SVSwitch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002F4F RID: 12111 RVA: 0x0012EB88 File Offset: 0x0012CD88
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x06002F50 RID: 12112 RVA: 0x0012EB8C File Offset: 0x0012CD8C
	public float GetPassedTime()
	{
		return this.timePassed;
	}

	// Token: 0x06002F51 RID: 12113 RVA: 0x0012EB94 File Offset: 0x0012CD94
	public override void ResetIOState()
	{
		base.ResetIOState();
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		if (base.IsInvoking(new Action(this.AdvanceTime)))
		{
			this.EndTimer();
		}
	}

	// Token: 0x06002F52 RID: 12114 RVA: 0x0012EBC0 File Offset: 0x0012CDC0
	public override bool WantsPassthroughPower()
	{
		return this.IsPowered() && base.IsOn();
	}

	// Token: 0x06002F53 RID: 12115 RVA: 0x0012EBD4 File Offset: 0x0012CDD4
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!this.IsPowered() || !base.IsOn())
		{
			return 0;
		}
		return base.GetPassthroughAmount(outputSlot);
	}

	// Token: 0x06002F54 RID: 12116 RVA: 0x0012EBF4 File Offset: 0x0012CDF4
	public override bool WantsPower(int inputIndex)
	{
		return inputIndex == 0;
	}

	// Token: 0x06002F55 RID: 12117 RVA: 0x0012EBFC File Offset: 0x0012CDFC
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0)
		{
			base.UpdateHasPower(inputAmount, inputSlot);
		}
	}

	// Token: 0x06002F56 RID: 12118 RVA: 0x0012EC0C File Offset: 0x0012CE0C
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0)
		{
			base.UpdateFromInput(inputAmount, inputSlot);
			if (this.IsPowered())
			{
				if (this.timePassed != 0f && !base.IsInvoking(new Action(this.AdvanceTime)))
				{
					base.SetFlag(global::BaseEntity.Flags.On, false, false, false);
					this.SwitchPressed();
					return;
				}
			}
			else if (base.IsInvoking(new Action(this.AdvanceTime)))
			{
				this.EndTimer();
				base.SetFlag(global::BaseEntity.Flags.On, false, false, false);
				base.SendNetworkUpdate_Flags();
				return;
			}
		}
		else if (inputSlot == 1 && this.input1Amount != (float)inputAmount)
		{
			if (inputAmount > 0)
			{
				this.SwitchPressed();
			}
			this.input1Amount = (float)inputAmount;
		}
	}

	// Token: 0x06002F57 RID: 12119 RVA: 0x0012ECAC File Offset: 0x0012CEAC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void SVSwitch(global::BaseEntity.RPCMessage msg)
	{
		this.SwitchPressed();
	}

	// Token: 0x06002F58 RID: 12120 RVA: 0x0012ECB4 File Offset: 0x0012CEB4
	public void SwitchPressed()
	{
		if (base.IsOn())
		{
			return;
		}
		if (!this.IsPowered())
		{
			return;
		}
		this.StartTimer();
		base.SetFlag(global::BaseEntity.Flags.On, true, false, false);
		this.MarkDirty();
	}

	// Token: 0x06002F59 RID: 12121 RVA: 0x0012ECE0 File Offset: 0x0012CEE0
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (this.timePassed == 0f)
		{
			if (base.IsOn())
			{
				base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
				return;
			}
		}
		else
		{
			this.SwitchPressed();
		}
	}

	// Token: 0x06002F5A RID: 12122 RVA: 0x0012ED10 File Offset: 0x0012CF10
	public void AdvanceTime()
	{
		if (this.timePassed < 0f)
		{
			this.timePassed = 0f;
		}
		this.timePassed = UnityEngine.Time.realtimeSinceStartup - this.serverStartTime;
		if (this.timePassed >= this.timerLength)
		{
			this.EndTimer();
		}
	}

	// Token: 0x06002F5B RID: 12123 RVA: 0x0012ED50 File Offset: 0x0012CF50
	public void StartTimer()
	{
		this.serverStartTime = UnityEngine.Time.realtimeSinceStartup;
		this.timePassed = 0f;
		base.InvokeRepeating(new Action(this.AdvanceTime), 0f, 0.1f);
	}

	// Token: 0x06002F5C RID: 12124 RVA: 0x0012ED84 File Offset: 0x0012CF84
	public void EndTimer()
	{
		this.serverStartTime = 0f;
		this.timePassed = 0f;
		base.CancelInvoke(new Action(this.AdvanceTime));
		base.SetFlag(global::BaseEntity.Flags.On, false, false, false);
		this.MarkDirty();
	}

	// Token: 0x06002F5D RID: 12125 RVA: 0x0012EDC0 File Offset: 0x0012CFC0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity.genericFloat1 = this.GetPassedTime();
		info.msg.ioEntity.genericFloat2 = this.timerLength;
	}

	// Token: 0x06002F5E RID: 12126 RVA: 0x0012EDF8 File Offset: 0x0012CFF8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.timePassed = info.msg.ioEntity.genericFloat1;
			this.timerLength = info.msg.ioEntity.genericFloat2;
		}
	}

	// Token: 0x04001ADA RID: 6874
	public float timerLength = 10f;

	// Token: 0x04001ADB RID: 6875
	public Transform timerDrum;

	// Token: 0x04001ADC RID: 6876
	private float timePassed;

	// Token: 0x04001ADD RID: 6877
	private float input1Amount;

	// Token: 0x04001ADE RID: 6878
	private float serverStartTime = -1f;
}
