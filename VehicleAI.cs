using System;
using UnityEngine;

// Token: 0x02000551 RID: 1361
public static class VehicleAI
{
	// Token: 0x06003E20 RID: 15904 RVA: 0x0017A220 File Offset: 0x00178420
	public static void AttachBoatAI(global::BaseBoat boat)
	{
		if (global::PrefabAttribute.server.Find<global::AIDriverData>(boat.prefabID) == null)
		{
			Debug.LogError(string.Format("No AIDriverData found for {0} with prefabID {1}. Can't attach AI.", boat.name, boat.prefabID));
		}
		global::GameManager.server.CreatePrefab("assets/prefabs/npc/travelling vendor/travellingvendor.prefab", boat.transform, true, true);
	}

	// Token: 0x040028E0 RID: 10464
	public const string BOAT_AI_PATH = "assets/prefabs/npc/travelling vendor/travellingvendor.prefab";
}
