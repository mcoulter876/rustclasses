using System;
using UnityEngine;

// Token: 0x02000AC2 RID: 2754
public class HideUntilMobile : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x04004353 RID: 17235
	public GameObject[] visuals;

	// Token: 0x04004354 RID: 17236
	[Tooltip("If turned on, the script will use the convar \"server.projectile.camera.clipdistance\" to determine the distance at which the object will be visible. If turned off, it will use the value in \"overrideDistance\".")]
	public bool useConvarDistance = true;

	// Token: 0x04004355 RID: 17237
	public float overrideDistance = 0.3f;

	// Token: 0x04004356 RID: 17238
	private Vector3 startPos;
}
