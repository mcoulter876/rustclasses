using System;

// Token: 0x02000BD1 RID: 3025
public abstract class WeatherEffectSting : global::BaseMonoBehaviour, IClientComponent
{
	// Token: 0x0400476A RID: 18282
	public float frequency = 600f;

	// Token: 0x0400476B RID: 18283
	public float variance = 300f;

	// Token: 0x0400476C RID: 18284
	public global::GameObjectRef[] effects;
}
