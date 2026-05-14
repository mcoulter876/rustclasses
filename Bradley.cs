using System;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001735 RID: 5941
	[ConsoleSystem.Factory("bradley")]
	public class Bradley : ConsoleSystem
	{
		// Token: 0x06008975 RID: 35189 RVA: 0x00311594 File Offset: 0x0030F794
		[ServerVar]
		public static void quickrespawn(ConsoleSystem.Arg arg)
		{
			if (!arg.Player())
			{
				return;
			}
			global::BradleySpawner singleton = global::BradleySpawner.singleton;
			if (singleton == null)
			{
				Debug.LogWarning("No Spawner");
				return;
			}
			if (singleton.spawned)
			{
				singleton.spawned.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			singleton.spawned = null;
			singleton.DoRespawn();
		}

		// Token: 0x04008489 RID: 33929
		[ServerVar]
		public static float respawnDelayMinutes = 60f;

		// Token: 0x0400848A RID: 33930
		[ServerVar]
		public static float respawnDelayVariance = 1f;

		// Token: 0x0400848B RID: 33931
		[ServerVar]
		public static bool enabled = true;
	}
}
