using System;

// Token: 0x02000B4E RID: 2894
public class GameModeSpawnGroup : global::SpawnGroup
{
	// Token: 0x06005728 RID: 22312 RVA: 0x001EEC0C File Offset: 0x001ECE0C
	public void ResetSpawnGroup()
	{
		base.Clear();
		this.SpawnInitial();
	}

	// Token: 0x06005729 RID: 22313 RVA: 0x001EEC1C File Offset: 0x001ECE1C
	public bool ShouldSpawn()
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		return (activeGameMode == null && this.HasTag("vanilla")) || (!(activeGameMode == null) && (this.gameModeTags.Length == 0 || activeGameMode.HasAnyGameModeTag(this.gameModeTags)));
	}

	// Token: 0x0600572A RID: 22314 RVA: 0x001EEC70 File Offset: 0x001ECE70
	private bool HasTag(string tag)
	{
		string[] array = this.gameModeTags;
		for (int i = 0; i < array.Length; i++)
		{
			if (string.Equals(array[i], tag))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600572B RID: 22315 RVA: 0x001EECA0 File Offset: 0x001ECEA0
	protected override void Spawn(int numToSpawn)
	{
		if (this.ShouldSpawn())
		{
			base.Spawn(numToSpawn);
		}
	}

	// Token: 0x170006CE RID: 1742
	// (get) Token: 0x0600572C RID: 22316 RVA: 0x001EECB4 File Offset: 0x001ECEB4
	protected override bool AllowOverlappingSpawns
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170006CF RID: 1743
	// (get) Token: 0x0600572D RID: 22317 RVA: 0x001EECB8 File Offset: 0x001ECEB8
	protected override bool BlockSpawnedEntitySaving
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04004545 RID: 17733
	public string[] gameModeTags;
}
