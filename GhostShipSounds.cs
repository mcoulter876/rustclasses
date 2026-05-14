using System;
using System.Collections.Generic;
using Prefabs.Misc;
using UnityEngine;

// Token: 0x02000A06 RID: 2566
public class GhostShipSounds : MonoBehaviour
{
	// Token: 0x0400402F RID: 16431
	[SerializeField]
	private Prefabs.Misc.GhostShip ghostShip;

	// Token: 0x04004030 RID: 16432
	private float soundCullDistanceSq;

	// Token: 0x04004031 RID: 16433
	[Header("Ambient")]
	[SerializeField]
	private global::SoundDefinition hullGroanDef;

	// Token: 0x04004032 RID: 16434
	[SerializeField]
	private float hullGroanCooldown = 1f;

	// Token: 0x04004033 RID: 16435
	[SerializeField]
	private List<global::AmbienceDefinitionList> AmbienceStormHullStings;

	// Token: 0x04004034 RID: 16436
	[SerializeField]
	private float stormHullStingsCooldown = 2f;

	// Token: 0x04004035 RID: 16437
	private float lastHullGroan;

	// Token: 0x04004036 RID: 16438
	private float lastStormHullStingGroan;
}
