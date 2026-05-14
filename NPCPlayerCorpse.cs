using System;

// Token: 0x0200045D RID: 1117
public class NPCPlayerCorpse : global::PlayerCorpse
{
	// Token: 0x060038B0 RID: 14512 RVA: 0x00162798 File Offset: 0x00160998
	public override float GetRemovalTime()
	{
		return 600f;
	}

	// Token: 0x060038B1 RID: 14513 RVA: 0x001627A0 File Offset: 0x001609A0
	public override bool CanLoot()
	{
		return this.lootEnabled;
	}

	// Token: 0x060038B2 RID: 14514 RVA: 0x001627A8 File Offset: 0x001609A8
	public void SetLootableIn(float when)
	{
		base.Invoke(new Action(this.EnableLooting), when);
	}

	// Token: 0x060038B3 RID: 14515 RVA: 0x001627C0 File Offset: 0x001609C0
	public void EnableLooting()
	{
		this.lootEnabled = true;
	}

	// Token: 0x060038B4 RID: 14516 RVA: 0x001627CC File Offset: 0x001609CC
	protected override bool CanLootContainer(global::ItemContainer c, int index)
	{
		return index != 1 && index != 2 && base.CanLootContainer(c, index);
	}

	// Token: 0x060038B5 RID: 14517 RVA: 0x001627E0 File Offset: 0x001609E0
	protected override void PreDropItems()
	{
		base.PreDropItems();
		if (this.containers != null && this.containers.Length >= 2)
		{
			this.containers[1].Clear();
			global::ItemManager.DoRemoves(false);
		}
	}

	// Token: 0x0400247E RID: 9342
	private bool lootEnabled;
}
