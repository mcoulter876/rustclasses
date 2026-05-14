using System;

// Token: 0x020009E2 RID: 2530
public interface ITrainCollidable
{
	// Token: 0x0600515B RID: 20827
	bool CustomCollision(global::TrainCar train, global::TriggerTrainCollisions trainTrigger);

	// Token: 0x0600515C RID: 20828
	bool EqualNetID(global::BaseNetworkable other);
}
