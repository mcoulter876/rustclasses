using System;

// Token: 0x020003E6 RID: 998
public class JunkPileWaterSpawner : global::SpawnGroup
{
	// Token: 0x06003682 RID: 13954 RVA: 0x0015877C File Offset: 0x0015697C
	protected override void PostSpawnProcess(global::BaseEntity entity, global::BaseSpawnPoint spawnPoint)
	{
		base.PostSpawnProcess(entity, spawnPoint);
		if (this.attachToParent != null)
		{
			entity.SetParent(this.attachToParent, true, false);
		}
	}

	// Token: 0x0400220B RID: 8715
	public global::BaseEntity attachToParent;
}
