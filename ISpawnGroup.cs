using System;

// Token: 0x02000B52 RID: 2898
public interface ISpawnGroup
{
	// Token: 0x06005745 RID: 22341
	void Clear();

	// Token: 0x06005746 RID: 22342
	void Fill();

	// Token: 0x06005747 RID: 22343
	void SpawnInitial();

	// Token: 0x06005748 RID: 22344
	void SpawnRepeating();

	// Token: 0x170006D2 RID: 1746
	// (get) Token: 0x06005749 RID: 22345
	int currentPopulation { get; }
}
