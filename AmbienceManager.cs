using System;
using System.Collections.Generic;

// Token: 0x02000560 RID: 1376
public class AmbienceManager : SingletonComponent<global::AmbienceManager>, IClientComponent
{
	// Token: 0x1700047C RID: 1148
	// (get) Token: 0x06003E39 RID: 15929 RVA: 0x0017A964 File Offset: 0x00178B64
	// (set) Token: 0x06003E3A RID: 15930 RVA: 0x0017A96C File Offset: 0x00178B6C
	public float ambienceZoneGain { get; private set; } = 1f;

	// Token: 0x0400291A RID: 10522
	public List<global::AmbienceManager.EmitterTypeLimit> localEmitterLimits = new List<global::AmbienceManager.EmitterTypeLimit>();

	// Token: 0x0400291B RID: 10523
	public global::AmbienceManager.EmitterTypeLimit catchallEmitterLimit = new global::AmbienceManager.EmitterTypeLimit();

	// Token: 0x0400291C RID: 10524
	public int maxActiveLocalEmitters = 5;

	// Token: 0x0400291D RID: 10525
	public int activeLocalEmitters;

	// Token: 0x0400291E RID: 10526
	public List<global::AmbienceEmitter> cameraEmitters = new List<global::AmbienceEmitter>();

	// Token: 0x0400291F RID: 10527
	public List<global::AmbienceEmitter> emittersInRange = new List<global::AmbienceEmitter>();

	// Token: 0x04002920 RID: 10528
	public List<global::AmbienceEmitter> activeEmitters = new List<global::AmbienceEmitter>();

	// Token: 0x04002921 RID: 10529
	public float localEmitterRange = 30f;

	// Token: 0x04002922 RID: 10530
	public List<global::AmbienceZone> currentAmbienceZones = new List<global::AmbienceZone>();

	// Token: 0x04002923 RID: 10531
	public bool isUnderwater;

	// Token: 0x02000561 RID: 1377
	[Serializable]
	public class EmitterTypeLimit
	{
		// Token: 0x04002925 RID: 10533
		public List<global::AmbienceDefinitionList> ambience;

		// Token: 0x04002926 RID: 10534
		public int limit = 1;

		// Token: 0x04002927 RID: 10535
		public int active;
	}
}
