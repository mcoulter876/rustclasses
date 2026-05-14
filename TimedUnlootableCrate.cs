using System;

// Token: 0x020008A8 RID: 2216
public class TimedUnlootableCrate : global::LootContainer
{
	// Token: 0x06004B2A RID: 19242 RVA: 0x001B761C File Offset: 0x001B581C
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.unlootableOnSpawn)
		{
			this.SetUnlootableFor(this.unlootableDuration);
		}
	}

	// Token: 0x06004B2B RID: 19243 RVA: 0x001B7638 File Offset: 0x001B5838
	public void SetUnlootableFor(float duration)
	{
		base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Locked, true, false, true);
		this.unlootableDuration = duration;
		base.Invoke(new Action(this.MakeLootable), duration);
	}

	// Token: 0x06004B2C RID: 19244 RVA: 0x001B766C File Offset: 0x001B586C
	public void MakeLootable()
	{
		base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Locked, false, false, true);
	}

	// Token: 0x040037C6 RID: 14278
	public bool unlootableOnSpawn = true;

	// Token: 0x040037C7 RID: 14279
	public float unlootableDuration = 300f;
}
