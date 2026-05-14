using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000567 RID: 1383
public class RainSurfaceAmbience : SingletonComponent<global::RainSurfaceAmbience>, IClientComponent
{
	// Token: 0x04002938 RID: 10552
	public List<global::RainSurfaceAmbience.SurfaceSound> surfaces = new List<global::RainSurfaceAmbience.SurfaceSound>();

	// Token: 0x04002939 RID: 10553
	public global::GameObjectRef emitterPrefab;

	// Token: 0x0400293A RID: 10554
	public Dictionary<global::ParticlePatch, global::AmbienceEmitter> spawnedEmitters = new Dictionary<global::ParticlePatch, global::AmbienceEmitter>();

	// Token: 0x02000568 RID: 1384
	[Serializable]
	public class SurfaceSound
	{
		// Token: 0x0400293B RID: 10555
		public global::AmbienceDefinitionList baseAmbience;

		// Token: 0x0400293C RID: 10556
		public List<PhysicMaterial> materials = new List<PhysicMaterial>();
	}
}
