using System;
using UnityEngine;

namespace ConVar
{
	// Token: 0x020017C6 RID: 6086
	[ConsoleSystem.Factory("supply")]
	public class Supply : ConsoleSystem
	{
		// Token: 0x06008D6D RID: 36205 RVA: 0x00327248 File Offset: 0x00325448
		[ServerVar]
		public static void drop(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (!basePlayer)
			{
				return;
			}
			Debug.Log("Supply Drop Inbound");
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/prefabs/npc/cargo plane/cargo_plane.prefab", default(Vector3), default(Quaternion), true);
			if (baseEntity)
			{
				baseEntity.GetComponent<global::CargoPlane>().InitDropPosition(basePlayer.transform.position + new Vector3(0f, 10f, 0f));
				baseEntity.Spawn();
			}
		}

		// Token: 0x06008D6E RID: 36206 RVA: 0x003272D0 File Offset: 0x003254D0
		[ServerVar]
		public static void call(ConsoleSystem.Arg arg)
		{
			if (!arg.Player())
			{
				return;
			}
			Debug.Log("Supply Drop Inbound");
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/prefabs/npc/cargo plane/cargo_plane.prefab", default(Vector3), default(Quaternion), true);
			if (baseEntity)
			{
				baseEntity.Spawn();
			}
		}

		// Token: 0x040087C1 RID: 34753
		private const string path = "assets/prefabs/npc/cargo plane/cargo_plane.prefab";
	}
}
