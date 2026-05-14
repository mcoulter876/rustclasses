using System;

// Token: 0x02001158 RID: 4440
public class VehicleModuleInformationPanel : global::ItemInformationPanel
{
	// Token: 0x04006330 RID: 25392
	public global::ItemStatValue socketsDisplay;

	// Token: 0x04006331 RID: 25393
	public global::ItemStatValue hpDisplay;

	// Token: 0x02001159 RID: 4441
	public interface IVehicleModuleInfo
	{
		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06006C3F RID: 27711
		int SocketsTaken { get; }
	}
}
