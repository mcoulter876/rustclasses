using System;
using UnityEngine;

// Token: 0x0200065B RID: 1627
public class LightGroupAtTime : FacepunchBehaviour
{
	// Token: 0x04002DA5 RID: 11685
	public float IntensityOverride = 1f;

	// Token: 0x04002DA6 RID: 11686
	public AnimationCurve IntensityScaleOverTime = new AnimationCurve
	{
		keys = new Keyframe[]
		{
			new Keyframe(0f, 1f),
			new Keyframe(8f, 0f),
			new Keyframe(12f, 0f),
			new Keyframe(19f, 1f),
			new Keyframe(24f, 1f)
		}
	};

	// Token: 0x04002DA7 RID: 11687
	public Transform SearchRoot;

	// Token: 0x04002DA8 RID: 11688
	[Header("Power Settings")]
	public bool requiresPower;

	// Token: 0x04002DA9 RID: 11689
	[Tooltip("Can NOT be entity, use new blank gameobject!")]
	public Transform powerOverrideTransform;

	// Token: 0x04002DAA RID: 11690
	public LayerMask checkLayers = 1235288065;

	// Token: 0x04002DAB RID: 11691
	public GameObject enableWhenLightsOn;

	// Token: 0x04002DAC RID: 11692
	public float timeBetweenPowerLookup = 10f;
}
