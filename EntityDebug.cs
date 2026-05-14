using System;
using System.Diagnostics;

// Token: 0x020007FA RID: 2042
public class EntityDebug : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x060047F8 RID: 18424 RVA: 0x001A890C File Offset: 0x001A6B0C
	private void Update()
	{
		if (!base.baseEntity.IsValid() || !base.baseEntity.IsDebugging())
		{
			base.enabled = false;
			return;
		}
		if (this.stopwatch.Elapsed.TotalSeconds < 0.5)
		{
			return;
		}
		bool isClient = base.baseEntity.isClient;
		if (base.baseEntity.isServer)
		{
			base.baseEntity.DebugServer(1, (float)this.stopwatch.Elapsed.TotalSeconds);
		}
		this.stopwatch.Reset();
		this.stopwatch.Start();
	}

	// Token: 0x04003462 RID: 13410
	internal Stopwatch stopwatch = Stopwatch.StartNew();
}
