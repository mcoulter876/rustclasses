using System;

// Token: 0x02001245 RID: 4677
public class AmbientLightLOD : FacepunchBehaviour, global::ILOD, IClientComponent
{
	// Token: 0x06006E35 RID: 28213 RVA: 0x00273B9C File Offset: 0x00271D9C
	protected void OnValidate()
	{
		global::LightEx.CheckConflict(base.gameObject);
	}

	// Token: 0x0400679B RID: 26523
	public bool isDynamic;

	// Token: 0x0400679C RID: 26524
	public float enabledRadius = 20f;

	// Token: 0x0400679D RID: 26525
	public bool toggleFade;

	// Token: 0x0400679E RID: 26526
	public float toggleFadeDuration = 0.5f;
}
