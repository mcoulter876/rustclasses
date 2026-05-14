using System;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017D7 RID: 6103
	[ConsoleSystem.Factory("xmas")]
	public class XMas : ConsoleSystem
	{
		// Token: 0x06008E32 RID: 36402 RVA: 0x0032990C File Offset: 0x00327B0C
		[ServerVar]
		public static void refill(ConsoleSystem.Arg arg)
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/prefabs/misc/xmas/xmasrefill.prefab", default(Vector3), default(Quaternion), true);
			if (baseEntity)
			{
				baseEntity.Spawn();
			}
		}

		// Token: 0x040087F4 RID: 34804
		private const string path = "assets/prefabs/misc/xmas/xmasrefill.prefab";

		// Token: 0x040087F5 RID: 34805
		[ServerVar]
		public static bool enabled = false;

		// Token: 0x040087F6 RID: 34806
		[ServerVar]
		public static float spawnRange = 40f;

		// Token: 0x040087F7 RID: 34807
		[ServerVar]
		public static int spawnAttempts = 5;

		// Token: 0x040087F8 RID: 34808
		[ServerVar]
		public static int giftsPerPlayer = 2;
	}
}
