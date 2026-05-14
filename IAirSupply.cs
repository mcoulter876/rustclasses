using System;

// Token: 0x02000C47 RID: 3143
public interface IAirSupply
{
	// Token: 0x17000727 RID: 1831
	// (get) Token: 0x06005BC6 RID: 23494
	global::ItemModGiveOxygen.AirSupplyType AirType { get; }

	// Token: 0x06005BC7 RID: 23495
	float GetAirTimeRemaining(global::Item forItem);
}
