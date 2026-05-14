using System;
using UnityEngine;

// Token: 0x02000F0E RID: 3854
public class ReflectionPlane : global::DecayEntity
{
	// Token: 0x04005571 RID: 21873
	private static readonly int _ColorTexID = Shader.PropertyToID("_ColorTex");

	// Token: 0x04005572 RID: 21874
	private static readonly int _DepthTexID = Shader.PropertyToID("_DepthTex");

	// Token: 0x04005573 RID: 21875
	private static readonly int _ReflectionLerpID = Shader.PropertyToID("_ReflectionLerp");

	// Token: 0x04005574 RID: 21876
	[Header("Reflection Plane")]
	public LayerMask layerMask = -1;

	// Token: 0x04005575 RID: 21877
	public float nearClip;

	// Token: 0x04005576 RID: 21878
	public float farClip;

	// Token: 0x04005577 RID: 21879
	public Material reflectionMaterial;

	// Token: 0x04005578 RID: 21880
	public Renderer reflectionRenderer;

	// Token: 0x04005579 RID: 21881
	public float maxDistance;

	// Token: 0x0400557A RID: 21882
	public float fadeTime = 0.25f;
}
