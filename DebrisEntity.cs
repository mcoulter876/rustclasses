using System;
using ConVar;

// Token: 0x02000825 RID: 2085
public class DebrisEntity : global::BaseCombatEntity
{
	// Token: 0x060048AA RID: 18602 RVA: 0x001AB6AC File Offset: 0x001A98AC
	public override void ServerInit()
	{
		this.ResetRemovalTime();
		base.ServerInit();
	}

	// Token: 0x060048AB RID: 18603 RVA: 0x001AB6BC File Offset: 0x001A98BC
	public void RemoveCorpse()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060048AC RID: 18604 RVA: 0x001AB6C8 File Offset: 0x001A98C8
	public void ResetRemovalTime(float dur)
	{
		using (TimeWarning.New("ResetRemovalTime", 0))
		{
			if (base.IsInvoking(new Action(this.RemoveCorpse)))
			{
				base.CancelInvoke(new Action(this.RemoveCorpse));
			}
			base.Invoke(new Action(this.RemoveCorpse), dur);
		}
	}

	// Token: 0x060048AD RID: 18605 RVA: 0x001AB738 File Offset: 0x001A9938
	public float GetRemovalTime()
	{
		if (this.DebrisDespawnOverride <= 0f)
		{
			return ConVar.Server.debrisdespawn;
		}
		return this.DebrisDespawnOverride;
	}

	// Token: 0x060048AE RID: 18606 RVA: 0x001AB754 File Offset: 0x001A9954
	public void ResetRemovalTime()
	{
		this.ResetRemovalTime(this.GetRemovalTime());
	}

	// Token: 0x060048AF RID: 18607 RVA: 0x001AB764 File Offset: 0x001A9964
	public override string Categorize()
	{
		return "debris";
	}

	// Token: 0x04003500 RID: 13568
	public float DebrisDespawnOverride;
}
