using System;

// Token: 0x02000B51 RID: 2897
public class IndividualSpawnerNexusOnly : global::IndividualSpawner
{
	// Token: 0x06005743 RID: 22339 RVA: 0x001EF160 File Offset: 0x001ED360
	protected override void TrySpawnEntity()
	{
		this.isSpawnerActive = global::NexusServer.Started;
		base.TrySpawnEntity();
	}
}
