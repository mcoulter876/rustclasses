using System;

// Token: 0x02000930 RID: 2352
public class SiegeTowerDoor : global::Door
{
	// Token: 0x06004DA3 RID: 19875 RVA: 0x001C2700 File Offset: 0x001C0900
	protected override bool OnlyCheckForVehicles()
	{
		return false;
	}

	// Token: 0x06004DA4 RID: 19876 RVA: 0x001C2704 File Offset: 0x001C0904
	protected override bool InverseDotCheck()
	{
		return true;
	}

	// Token: 0x06004DA5 RID: 19877 RVA: 0x001C2708 File Offset: 0x001C0908
	protected override bool CheckOnClose()
	{
		return false;
	}

	// Token: 0x06004DA6 RID: 19878 RVA: 0x001C270C File Offset: 0x001C090C
	public void SetupDoor(global::SiegeTower tower)
	{
		this.tower = tower;
	}

	// Token: 0x06004DA7 RID: 19879 RVA: 0x001C2718 File Offset: 0x001C0918
	private void UpdateTowerHP()
	{
		if (base.HasParent() && this.tower != null)
		{
			this.tower.ProtectedSetHealth(base.health);
		}
	}

	// Token: 0x06004DA8 RID: 19880 RVA: 0x001C2744 File Offset: 0x001C0944
	public override void OnRepair()
	{
		base.OnRepair();
		this.UpdateTowerHP();
	}

	// Token: 0x06004DA9 RID: 19881 RVA: 0x001C2754 File Offset: 0x001C0954
	public override void OnRepairFinished(global::BasePlayer player)
	{
		base.OnRepairFinished(player);
		this.UpdateTowerHP();
	}

	// Token: 0x06004DAA RID: 19882 RVA: 0x001C2764 File Offset: 0x001C0964
	public override void Hurt(global::HitInfo info)
	{
		if (base.HasParent() && this.tower != null)
		{
			this.tower.ProtectedHurt(info);
		}
	}

	// Token: 0x06004DAB RID: 19883 RVA: 0x001C2788 File Offset: 0x001C0988
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		if (this.tower != null && !this.tower.IsDead())
		{
			this.tower.Die(null);
		}
	}

	// Token: 0x06004DAC RID: 19884 RVA: 0x001C27B8 File Offset: 0x001C09B8
	public void ProtectedHurt(global::HitInfo info)
	{
		info.HitEntity = this;
		base.Hurt(info);
	}

	// Token: 0x06004DAD RID: 19885 RVA: 0x001C27C8 File Offset: 0x001C09C8
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (this.tower != null && old != next)
		{
			this.tower.RefreshLastUseTime();
		}
	}

	// Token: 0x04003AEA RID: 15082
	private global::SiegeTower tower;
}
