using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

// Token: 0x02000277 RID: 631
public class PowerCounter : global::IOEntity
{
	// Token: 0x0600294D RID: 10573 RVA: 0x00105D44 File Offset: 0x00103F44
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PowerCounter.OnRpcMessage", 0))
		{
			if (rpc == 3554226761U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_SetTarget ");
				}
				using (TimeWarning.New("SERVER_SetTarget", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3554226761U, "SERVER_SetTarget", this, player, 3f))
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
							this.SERVER_SetTarget(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_SetTarget", true);
					}
				}
				return true;
			}
			if (rpc == 3222475159U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ToggleDisplayMode ");
				}
				using (TimeWarning.New("ToggleDisplayMode", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3222475159U, "ToggleDisplayMode", this, player, 3f))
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
							this.ToggleDisplayMode(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in ToggleDisplayMode", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600294E RID: 10574 RVA: 0x00106060 File Offset: 0x00104260
	public bool DisplayPassthrough()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved2);
	}

	// Token: 0x0600294F RID: 10575 RVA: 0x00106070 File Offset: 0x00104270
	public bool DisplayCounter()
	{
		return !this.DisplayPassthrough();
	}

	// Token: 0x06002950 RID: 10576 RVA: 0x0010607C File Offset: 0x0010427C
	public bool CanPlayerAdmin(global::BasePlayer player)
	{
		return player != null && player.CanBuild();
	}

	// Token: 0x06002951 RID: 10577 RVA: 0x00106090 File Offset: 0x00104290
	public int GetTarget()
	{
		return this.targetCounterNumber;
	}

	// Token: 0x06002952 RID: 10578 RVA: 0x00106098 File Offset: 0x00104298
	public override void ResetState()
	{
		base.ResetState();
	}

	// Token: 0x06002953 RID: 10579 RVA: 0x001060A0 File Offset: 0x001042A0
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x06002954 RID: 10580 RVA: 0x001060A4 File Offset: 0x001042A4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void SERVER_SetTarget(global::BaseEntity.RPCMessage msg)
	{
		int num = msg.read.Int32();
		if (Interface.CallHook("OnCounterTargetChange", this, msg.player, num) != null)
		{
			return;
		}
		if (!this.CanPlayerAdmin(msg.player))
		{
			return;
		}
		this.targetCounterNumber = num;
		this.MarkDirty();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002955 RID: 10581 RVA: 0x001060FC File Offset: 0x001042FC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void ToggleDisplayMode(global::BaseEntity.RPCMessage msg)
	{
		bool flag = msg.read.Bit();
		if (Interface.CallHook("OnCounterModeToggle", this, msg.player, flag) != null)
		{
			return;
		}
		if (!msg.player.CanBuild())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved2, flag, false, false);
		this.MarkDirty();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002956 RID: 10582 RVA: 0x00106158 File Offset: 0x00104358
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (this.DisplayPassthrough())
		{
			return this.GetCurrentEnergy();
		}
		if (this.counterNumber >= this.targetCounterNumber)
		{
			return base.GetPassthroughAmount(outputSlot);
		}
		return 0;
	}

	// Token: 0x06002957 RID: 10583 RVA: 0x00106180 File Offset: 0x00104380
	public override bool WantsPower(int inputIndex)
	{
		return inputIndex == 0 && (this.DisplayPassthrough() || this.counterNumber >= this.targetCounterNumber);
	}

	// Token: 0x06002958 RID: 10584 RVA: 0x001061A4 File Offset: 0x001043A4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.ioEntity == null)
		{
			info.msg.ioEntity = Facepunch.Pool.Get<ProtoBuf.IOEntity>();
		}
		info.msg.ioEntity.genericInt1 = this.counterNumber;
		info.msg.ioEntity.genericInt2 = this.GetPassthroughAmount(0);
		info.msg.ioEntity.genericInt3 = this.GetTarget();
	}

	// Token: 0x06002959 RID: 10585 RVA: 0x00106218 File Offset: 0x00104418
	public void SetCounterNumber(int newNumber)
	{
		this.counterNumber = newNumber;
	}

	// Token: 0x0600295A RID: 10586 RVA: 0x00106224 File Offset: 0x00104424
	public override void SendIONetworkUpdate()
	{
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600295B RID: 10587 RVA: 0x00106230 File Offset: 0x00104430
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		if (inputSlot == 0)
		{
			base.UpdateHasPower(inputAmount, inputSlot);
		}
	}

	// Token: 0x0600295C RID: 10588 RVA: 0x00106240 File Offset: 0x00104440
	public override void UpdateFromInput(int inputAmount, int inputSlot)
	{
		if (this.DisplayCounter() && inputAmount > 0 && inputSlot != 0)
		{
			int num = this.counterNumber;
			if (inputSlot == 1)
			{
				this.counterNumber++;
			}
			else if (inputSlot == 2)
			{
				this.counterNumber--;
				if (this.counterNumber < 0)
				{
					this.counterNumber = 0;
				}
			}
			else if (inputSlot == 3)
			{
				this.counterNumber = 0;
			}
			this.counterNumber = Mathf.Clamp(this.counterNumber, 0, 999);
			if (num != this.counterNumber)
			{
				this.MarkDirty();
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
		if (inputSlot == 0)
		{
			base.UpdateFromInput(inputAmount, inputSlot);
		}
	}

	// Token: 0x0600295D RID: 10589 RVA: 0x001062DC File Offset: 0x001044DC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			if (base.isServer)
			{
				this.counterNumber = info.msg.ioEntity.genericInt1;
			}
			this.targetCounterNumber = info.msg.ioEntity.genericInt3;
		}
	}

	// Token: 0x0400168B RID: 5771
	public int counterNumber;

	// Token: 0x0400168C RID: 5772
	public int targetCounterNumber = 10;

	// Token: 0x0400168D RID: 5773
	public Canvas canvas;

	// Token: 0x0400168E RID: 5774
	public CanvasGroup screenAlpha;

	// Token: 0x0400168F RID: 5775
	public Text screenText;

	// Token: 0x04001690 RID: 5776
	public const global::BaseEntity.Flags Flag_ShowPassthrough = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001691 RID: 5777
	public global::GameObjectRef counterConfigPanel;

	// Token: 0x04001692 RID: 5778
	public Color passthroughColor;

	// Token: 0x04001693 RID: 5779
	public Color counterColor;
}
