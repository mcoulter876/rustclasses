using System;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000279 RID: 633
public class PressButton : global::IOEntity
{
	// Token: 0x06002984 RID: 10628 RVA: 0x00106CAC File Offset: 0x00104EAC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("PressButton.OnRpcMessage", 0))
		{
			if (rpc == 4188121069U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Press ");
				}
				using (TimeWarning.New("RPC_Press", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4188121069U, "RPC_Press", this, player, 3f))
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
							this.RPC_Press(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Press", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002985 RID: 10629 RVA: 0x00106E60 File Offset: 0x00105060
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x06002986 RID: 10630 RVA: 0x00106E64 File Offset: 0x00105064
	public override void ResetIOState()
	{
		base.ResetIOState();
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		base.CancelInvoke(new Action(this.Unpress));
		base.CancelInvoke(new Action(this.UnpowerTime));
	}

	// Token: 0x06002987 RID: 10631 RVA: 0x00106EB4 File Offset: 0x001050B4
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!base.IsOn())
		{
			return 0;
		}
		if (!(this.sourceItem != null) && !this.smallBurst)
		{
			return base.GetPassthroughAmount(0);
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved3))
		{
			return Mathf.Max(this.pressPowerAmount, base.GetPassthroughAmount(0));
		}
		return 0;
	}

	// Token: 0x06002988 RID: 10632 RVA: 0x00106F0C File Offset: 0x0010510C
	public void UnpowerTime()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		this.MarkDirty();
	}

	// Token: 0x06002989 RID: 10633 RVA: 0x00106F24 File Offset: 0x00105124
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x0600298A RID: 10634 RVA: 0x00106F38 File Offset: 0x00105138
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_Press(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnButtonPress", this, msg.player) != null)
		{
			return;
		}
		this.Press();
	}

	// Token: 0x0600298B RID: 10635 RVA: 0x00106F58 File Offset: 0x00105158
	public void Press()
	{
		if (base.IsOn())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.Invoke(new Action(this.UnpowerTime), this.pressPowerTime);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
		base.SendNetworkUpdateImmediate();
		this.MarkDirty();
		base.Invoke(new Action(this.Unpress), this.pressDuration);
	}

	// Token: 0x0600298C RID: 10636 RVA: 0x00106FC4 File Offset: 0x001051C4
	public void Unpress()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		this.MarkDirty();
	}

	// Token: 0x0600298D RID: 10637 RVA: 0x00106FD8 File Offset: 0x001051D8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity.genericFloat1 = this.pressDuration;
	}

	// Token: 0x0600298E RID: 10638 RVA: 0x00106FF8 File Offset: 0x001051F8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.pressDuration = info.msg.ioEntity.genericFloat1;
		}
	}

	// Token: 0x0400169C RID: 5788
	public float pressDuration = 5f;

	// Token: 0x0400169D RID: 5789
	public float pressPowerTime = 0.5f;

	// Token: 0x0400169E RID: 5790
	public int pressPowerAmount = 2;

	// Token: 0x0400169F RID: 5791
	public const global::BaseEntity.Flags Flag_EmittingPower = global::BaseEntity.Flags.Reserved3;

	// Token: 0x040016A0 RID: 5792
	public bool smallBurst;
}
