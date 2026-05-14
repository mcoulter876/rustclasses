using System;

// Token: 0x020007FD RID: 2045
public class EntityFlag_TOD : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x060047FB RID: 18427 RVA: 0x001A89D4 File Offset: 0x001A6BD4
	public void Start()
	{
		base.Invoke(new Action(this.Initialize), 1f);
	}

	// Token: 0x060047FC RID: 18428 RVA: 0x001A89F0 File Offset: 0x001A6BF0
	public void Initialize()
	{
		if (base.baseEntity == null || base.baseEntity.isClient)
		{
			return;
		}
		base.InvokeRandomized(new Action(this.DoTimeCheck), 0f, 5f, 1f);
	}

	// Token: 0x060047FD RID: 18429 RVA: 0x001A8A30 File Offset: 0x001A6C30
	public bool WantsOn()
	{
		if (TOD_Sky.Instance == null)
		{
			return false;
		}
		bool isNight = TOD_Sky.Instance.IsNight;
		return this.onAtNight == isNight;
	}

	// Token: 0x060047FE RID: 18430 RVA: 0x001A8A64 File Offset: 0x001A6C64
	private void DoTimeCheck()
	{
		bool flag = base.baseEntity.HasFlag(this.desiredFlag);
		bool flag2 = this.WantsOn();
		if (flag != flag2)
		{
			base.baseEntity.SetFlag(this.desiredFlag, flag2, false, true);
		}
	}

	// Token: 0x0400346F RID: 13423
	public global::BaseEntity.Flags desiredFlag;

	// Token: 0x04003470 RID: 13424
	public bool onAtNight = true;
}
