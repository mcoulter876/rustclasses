using System;
using UnityEngine;

// Token: 0x020009C3 RID: 2499
public class VehicleLight : MonoBehaviour, IClientComponent
{
	// Token: 0x04003EAE RID: 16046
	public bool IsBrake;

	// Token: 0x04003EAF RID: 16047
	public GameObject toggleObject;

	// Token: 0x04003EB0 RID: 16048
	public global::VehicleLight.LightRenderer[] renderers;

	// Token: 0x04003EB1 RID: 16049
	[ColorUsage(true, true)]
	public Color lightOnColour;

	// Token: 0x04003EB2 RID: 16050
	[ColorUsage(true, true)]
	public Color brakesOnColour;

	// Token: 0x04003EB3 RID: 16051
	public bool applyToTransmittance;

	// Token: 0x04003EB4 RID: 16052
	public bool useLightOnColourForBrake;

	// Token: 0x020009C4 RID: 2500
	[Serializable]
	public class LightRenderer
	{
		// Token: 0x04003EB5 RID: 16053
		public Renderer renderer;

		// Token: 0x04003EB6 RID: 16054
		public int matIndex;
	}
}
