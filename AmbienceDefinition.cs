using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200055B RID: 1371
[CreateAssetMenu(menuName = "Rust/Ambience Definition")]
public class AmbienceDefinition : ScriptableObject
{
	// Token: 0x040028F8 RID: 10488
	[Header("Sound")]
	public List<global::SoundDefinition> sounds;

	// Token: 0x040028F9 RID: 10489
	[Horizontal(2, -1)]
	public global::AmbienceDefinition.ValueRange stingFrequency = new global::AmbienceDefinition.ValueRange(15f, 30f);

	// Token: 0x040028FA RID: 10490
	[InspectorFlags]
	[Header("Environment")]
	public TerrainBiome.Enum biomes = (TerrainBiome.Enum)(-1);

	// Token: 0x040028FB RID: 10491
	[InspectorFlags]
	public TerrainTopology.Enum topologies = (TerrainTopology.Enum)(-1);

	// Token: 0x040028FC RID: 10492
	public global::EnvironmentType environmentType = global::EnvironmentType.Underground;

	// Token: 0x040028FD RID: 10493
	public bool useEnvironmentType;

	// Token: 0x040028FE RID: 10494
	public AnimationCurve time = AnimationCurve.Linear(0f, 0f, 24f, 0f);

	// Token: 0x040028FF RID: 10495
	[Horizontal(2, -1)]
	public global::AmbienceDefinition.ValueRange rain = new global::AmbienceDefinition.ValueRange(0f, 1f);

	// Token: 0x04002900 RID: 10496
	[Horizontal(2, -1)]
	public global::AmbienceDefinition.ValueRange wind = new global::AmbienceDefinition.ValueRange(0f, 1f);

	// Token: 0x04002901 RID: 10497
	[Horizontal(2, -1)]
	public global::AmbienceDefinition.ValueRange snow = new global::AmbienceDefinition.ValueRange(0f, 1f);

	// Token: 0x04002902 RID: 10498
	[Horizontal(2, -1)]
	public global::AmbienceDefinition.ValueRange waves = new global::AmbienceDefinition.ValueRange(0f, 10f);

	// Token: 0x0200055C RID: 1372
	[Serializable]
	public class ValueRange
	{
		// Token: 0x06003E30 RID: 15920 RVA: 0x0017A880 File Offset: 0x00178A80
		public ValueRange(float min, float max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x04002903 RID: 10499
		public float min;

		// Token: 0x04002904 RID: 10500
		public float max;
	}
}
