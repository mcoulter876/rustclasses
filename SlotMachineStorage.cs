using System;
using Network;

// Token: 0x020002B8 RID: 696
public class SlotMachineStorage : global::StorageContainer
{
	// Token: 0x06002D76 RID: 11638 RVA: 0x00120FF0 File Offset: 0x0011F1F0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SlotMachineStorage.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002D77 RID: 11639 RVA: 0x00121030 File Offset: 0x0011F230
	public bool IsPlayerValid(global::BasePlayer player)
	{
		return player.isMounted && !(player.GetMounted() != base.GetParentEntity());
	}

	// Token: 0x06002D78 RID: 11640 RVA: 0x00121050 File Offset: 0x0011F250
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		return this.IsPlayerValid(player) && base.PlayerOpenLoot(player, panelToOpen, true);
	}

	// Token: 0x06002D79 RID: 11641 RVA: 0x00121068 File Offset: 0x0011F268
	protected override void OnInventoryDirty()
	{
		base.OnInventoryDirty();
		global::Item slot = base.inventory.GetSlot(0);
		this.UpdateAmount((slot != null) ? slot.amount : 0);
	}

	// Token: 0x06002D7A RID: 11642 RVA: 0x0012109C File Offset: 0x0011F29C
	public void UpdateAmount(int amount)
	{
		if (this.Amount == amount)
		{
			return;
		}
		this.Amount = amount;
		(base.GetParentEntity() as global::SlotMachine).OnBettingScrapUpdated(amount);
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPC_UpdateAmount"), this.Amount);
	}

	// Token: 0x06002D7B RID: 11643 RVA: 0x001210D8 File Offset: 0x0011F2D8
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return this.IsPlayerValid(player) && base.CanBeLooted(player);
	}

	// Token: 0x04001979 RID: 6521
	public int Amount;
}
