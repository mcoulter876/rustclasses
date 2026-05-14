using System;

// Token: 0x02000550 RID: 1360
public interface IAiInputProvider
{
	// Token: 0x06003E1C RID: 15900
	void OnAdd(global::BaseVehicle vehicle);

	// Token: 0x06003E1D RID: 15901
	void OnTick(global::BaseVehicle vehicle, float delta);

	// Token: 0x06003E1E RID: 15902
	void OnTick(global::BaseVehicle vehicle, float delta, ref float steering, ref float gasPedal);

	// Token: 0x06003E1F RID: 15903
	void OnRemove(global::BaseVehicle vehicle);
}
