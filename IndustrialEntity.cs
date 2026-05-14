using System;

// Token: 0x02000A27 RID: 2599
public class IndustrialEntity : global::IOEntity
{
	// Token: 0x060052BD RID: 21181 RVA: 0x001DA0C4 File Offset: 0x001D82C4
	protected virtual void RunJob()
	{
	}

	// Token: 0x040040A9 RID: 16553
	public static global::IndustrialEntity.IndustrialProcessQueue Queue = new global::IndustrialEntity.IndustrialProcessQueue();

	// Token: 0x02000A28 RID: 2600
	public class IndustrialProcessQueue : ObjectWorkQueue<global::IndustrialEntity>
	{
		// Token: 0x060052C0 RID: 21184 RVA: 0x001DA0DC File Offset: 0x001D82DC
		protected override void RunJob(global::IndustrialEntity job)
		{
			if (job != null)
			{
				job.RunJob();
			}
		}
	}
}
