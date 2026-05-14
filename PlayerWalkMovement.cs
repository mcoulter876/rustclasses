using System;
using UnityEngine;

// Token: 0x020008F9 RID: 2297
public class PlayerWalkMovement : global::BaseMovement
{
	// Token: 0x04003A01 RID: 14849
	public const float WaterLevelHead = 0.75f;

	// Token: 0x04003A02 RID: 14850
	public const float WaterLevelNeck = 0.65f;

	// Token: 0x04003A03 RID: 14851
	public const float DefaultWalkSpeed = 2.8f;

	// Token: 0x04003A04 RID: 14852
	public PhysicMaterial zeroFrictionMaterial;

	// Token: 0x04003A05 RID: 14853
	public PhysicMaterial highFrictionMaterial;
}
