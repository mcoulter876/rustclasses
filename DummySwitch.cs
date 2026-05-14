using System;

// Token: 0x02000A14 RID: 2580
public class DummySwitch : global::IOEntity
{
	// Token: 0x06005247 RID: 21063 RVA: 0x001D8778 File Offset: 0x001D6978
	public override bool WantsPower(int inputIndex)
	{
		return base.IsOn();
	}

	// Token: 0x06005248 RID: 21064 RVA: 0x001D8780 File Offset: 0x001D6980
	public override void ResetIOState()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06005249 RID: 21065 RVA: 0x001D878C File Offset: 0x001D698C
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!base.IsOn())
		{
			return 0;
		}
		return this.GetCurrentEnergy();
	}

	// Token: 0x0600524A RID: 21066 RVA: 0x001D87A0 File Offset: 0x001D69A0
	public void SetOn(bool wantsOn)
	{
		base.SetFlag(global::BaseEntity.Flags.On, wantsOn, false, true);
		this.MarkDirty();
		if (base.IsOn() && this.duration != -1f)
		{
			base.Invoke(new Action(this.SetOff), this.duration);
		}
	}

	// Token: 0x0600524B RID: 21067 RVA: 0x001D87E0 File Offset: 0x001D69E0
	public void SetOff()
	{
		this.SetOn(false);
	}

	// Token: 0x0600524C RID: 21068 RVA: 0x001D87EC File Offset: 0x001D69EC
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		if (msg == this.listenString)
		{
			if (base.IsOn())
			{
				this.SetOn(false);
			}
			this.SetOn(true);
			return;
		}
		if (msg == this.listenStringOff && this.listenStringOff != "" && base.IsOn())
		{
			this.SetOn(false);
		}
	}

	// Token: 0x0400406D RID: 16493
	public string listenString = "";

	// Token: 0x0400406E RID: 16494
	public string listenStringOff = "";

	// Token: 0x0400406F RID: 16495
	public float duration = -1f;
}
