using System;
using UnityEngine;

// Token: 0x02000EED RID: 3821
[CreateAssetMenu(menuName = "Rust/Deploy Guide Material")]
public class DeployGuideMaterial : ScriptableObject
{
	// Token: 0x040054F0 RID: 21744
	public Color Albedo = Color.white;

	// Token: 0x040054F1 RID: 21745
	public Color Emission = Color.white;

	// Token: 0x040054F2 RID: 21746
	public float EmissionStrength = 1f;

	// Token: 0x040054F3 RID: 21747
	public float FresnelPower = 1f;

	// Token: 0x040054F4 RID: 21748
	public float FresnelStrength = 1f;

	// Token: 0x040054F5 RID: 21749
	public float RimPower = 1f;

	// Token: 0x040054F6 RID: 21750
	public float RimStrength = 1f;

	// Token: 0x040054F7 RID: 21751
	public float Alpha = 0.5f;

	// Token: 0x040054F8 RID: 21752
	public float AlphaFresnelPower = 1f;

	// Token: 0x040054F9 RID: 21753
	public float BackfaceBrightness = 1f;

	// Token: 0x040054FA RID: 21754
	public float BackfaceAmount = 0.1f;
}
