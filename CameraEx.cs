using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020011D1 RID: 4561
[ExecuteInEditMode]
public class CameraEx : MonoBehaviour
{
	// Token: 0x040065E3 RID: 26083
	public bool overrideAmbientLight;

	// Token: 0x040065E4 RID: 26084
	public AmbientMode ambientMode;

	// Token: 0x040065E5 RID: 26085
	public Color ambientGroundColor;

	// Token: 0x040065E6 RID: 26086
	public Color ambientEquatorColor;

	// Token: 0x040065E7 RID: 26087
	public Color ambientLight;

	// Token: 0x040065E8 RID: 26088
	public float ambientIntensity;

	// Token: 0x040065E9 RID: 26089
	public ReflectionProbe reflectionProbe;

	// Token: 0x040065EA RID: 26090
	internal Color old_ambientLight;

	// Token: 0x040065EB RID: 26091
	internal Color old_ambientGroundColor;

	// Token: 0x040065EC RID: 26092
	internal Color old_ambientEquatorColor;

	// Token: 0x040065ED RID: 26093
	internal float old_ambientIntensity;

	// Token: 0x040065EE RID: 26094
	internal AmbientMode old_ambientMode;

	// Token: 0x040065EF RID: 26095
	public float aspect;

	// Token: 0x040065F0 RID: 26096
	private Camera camera;
}
