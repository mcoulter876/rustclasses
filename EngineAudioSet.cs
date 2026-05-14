using System;
using UnityEngine;

// Token: 0x020009AE RID: 2478
[CreateAssetMenu(fileName = "Engine Audio Preset", menuName = "Scriptable Object/Vehicles/Engine Audio Preset")]
public class EngineAudioSet : ScriptableObject
{
	// Token: 0x06005068 RID: 20584 RVA: 0x001D0260 File Offset: 0x001CE460
	public global::BlendedEngineLoopDefinition GetEngineLoopDef(int numEngines)
	{
		int num = (numEngines - 1) % this.engineAudioLoops.Length;
		return this.engineAudioLoops[num];
	}

	// Token: 0x04003E4F RID: 15951
	public global::BlendedEngineLoopDefinition[] engineAudioLoops;

	// Token: 0x04003E50 RID: 15952
	public int priority;

	// Token: 0x04003E51 RID: 15953
	public float idleRpm = 600f;

	// Token: 0x04003E52 RID: 15954
	public float gearUpRpm = 5000f;

	// Token: 0x04003E53 RID: 15955
	public float gearDownRpm = 2500f;

	// Token: 0x04003E54 RID: 15956
	public int numGears = 5;

	// Token: 0x04003E55 RID: 15957
	public float minRpm = 10f;

	// Token: 0x04003E56 RID: 15958
	public float maxRpm = 6000f;

	// Token: 0x04003E57 RID: 15959
	public float gearUpRpmRate = 5f;

	// Token: 0x04003E58 RID: 15960
	public float gearDownRpmRate = 6f;

	// Token: 0x04003E59 RID: 15961
	public global::SoundDefinition badPerformanceLoop;
}
