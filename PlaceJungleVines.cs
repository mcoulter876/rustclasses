using System;
using ConVar;
using UnityEngine;

// Token: 0x02000E73 RID: 3699
public class PlaceJungleVines : global::PlaceDecorUniform
{
	// Token: 0x06006456 RID: 25686 RVA: 0x002403AC File Offset: 0x0023E5AC
	public override void Process(uint seed)
	{
		if (!ConVar.Server.spawnVineTrees)
		{
			Debug.LogWarning("server.spawnVineTrees is disabled, skipping vine spawn...");
			return;
		}
		base.Process(seed);
	}
}
