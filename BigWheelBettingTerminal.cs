using System;
using Network;
using UnityEngine;

// Token: 0x0200015A RID: 346
public class BigWheelBettingTerminal : global::StorageContainer
{
	// Token: 0x06001A76 RID: 6774 RVA: 0x0009E8AC File Offset: 0x0009CAAC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BigWheelBettingTerminal.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001A77 RID: 6775 RVA: 0x0009E8EC File Offset: 0x0009CAEC
	public bool IsPlayerValid(global::BasePlayer player)
	{
		if (!player.isMounted || !(player.GetMounted() is global::BaseChair))
		{
			return false;
		}
		Vector3 b = base.transform.TransformPoint(this.seatedPlayerOffset);
		return Vector3Ex.Distance2D(player.transform.position, b) <= this.offsetCheckRadius;
	}

	// Token: 0x06001A78 RID: 6776 RVA: 0x0009E940 File Offset: 0x0009CB40
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		if (!this.IsPlayerValid(player))
		{
			return false;
		}
		bool flag = base.PlayerOpenLoot(player, panelToOpen, true);
		if (flag)
		{
			this.lastPlayer = player;
		}
		return flag;
	}

	// Token: 0x06001A79 RID: 6777 RVA: 0x0009E960 File Offset: 0x0009CB60
	public bool TrySetBigWheel(global::BigWheelGame newWheel)
	{
		if (base.isClient)
		{
			return false;
		}
		if (this.bigWheel != null && this.bigWheel != newWheel)
		{
			float num = Vector3.SqrMagnitude(this.bigWheel.transform.position - base.transform.position);
			if (Vector3.SqrMagnitude(newWheel.transform.position - base.transform.position) >= num)
			{
				return false;
			}
			this.bigWheel.RemoveTerminal(this);
		}
		this.bigWheel = newWheel;
		return true;
	}

	// Token: 0x04000B40 RID: 2880
	public global::BigWheelGame bigWheel;

	// Token: 0x04000B41 RID: 2881
	public Vector3 seatedPlayerOffset = Vector3.forward;

	// Token: 0x04000B42 RID: 2882
	public float offsetCheckRadius = 0.4f;

	// Token: 0x04000B43 RID: 2883
	public global::SoundDefinition winSound;

	// Token: 0x04000B44 RID: 2884
	public global::SoundDefinition loseSound;

	// Token: 0x04000B45 RID: 2885
	[NonSerialized]
	public global::BasePlayer lastPlayer;
}
