using System;

// Token: 0x02000B57 RID: 2903
public class SingleSpawn : global::SpawnGroup
{
	// Token: 0x0600575A RID: 22362 RVA: 0x001EF6A0 File Offset: 0x001ED8A0
	public override bool WantsInitialSpawn()
	{
		return false;
	}

	// Token: 0x0600575B RID: 22363 RVA: 0x001EF6A4 File Offset: 0x001ED8A4
	public void FillDelay(float delay)
	{
		base.Invoke(new Action(this.Fill), delay);
	}
}
