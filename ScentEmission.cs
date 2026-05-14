using System;
using UnityEngine;

// Token: 0x02000795 RID: 1941
public class ScentEmission : global::EntityComponent<global::BaseCombatEntity>, IClientComponent
{
	// Token: 0x04003262 RID: 12898
	[SerializeField]
	private bool startSampling = true;

	// Token: 0x04003263 RID: 12899
	[SerializeField]
	private bool generateFakeTrail = true;

	// Token: 0x04003264 RID: 12900
	[SerializeField]
	private float sampleIntervalSeconds = 1f;

	// Token: 0x04003265 RID: 12901
	[Space]
	[SerializeField]
	private int minInitialPoints = 5;

	// Token: 0x04003266 RID: 12902
	[SerializeField]
	private Vector2 initialDistanceRange = new Vector2(50f, 100f);

	// Token: 0x04003267 RID: 12903
	[SerializeField]
	private float startAngleDeviation = 45f;

	// Token: 0x04003268 RID: 12904
	[SerializeField]
	private float wiggleIntensity = 1f;

	// Token: 0x04003269 RID: 12905
	[SerializeField]
	[Space]
	private LineRenderer[] lineRenderers;

	// Token: 0x0400326A RID: 12906
	[SerializeField]
	private float heightOffset = 0.5f;

	// Token: 0x0400326B RID: 12907
	[SerializeField]
	private bool snapToTerrain = true;
}
