using System;
using ConVar;
using UnityEngine;

// Token: 0x02000B54 RID: 2900
public class JunkpileNPCSpawner : global::NPCSpawner
{
	// Token: 0x0600574C RID: 22348 RVA: 0x001EF17C File Offset: 0x001ED37C
	protected override void Spawn(int numToSpawn)
	{
		if (this.UseSpawnChance && UnityEngine.Random.value > ConVar.AI.npc_junkpilespawn_chance)
		{
			return;
		}
		base.Spawn(numToSpawn);
	}

	// Token: 0x04004555 RID: 17749
	[Header("Junkpile NPC Spawner")]
	public bool UseSpawnChance;
}
