using System;

namespace Rust.Modular
{
	// Token: 0x02001817 RID: 6167
	public static class EngineItemTypeEx
	{
		// Token: 0x06008F08 RID: 36616 RVA: 0x0032CFD0 File Offset: 0x0032B1D0
		public static bool BoostsAcceleration(this EngineStorage.EngineItemTypes engineItemType)
		{
			return engineItemType == EngineStorage.EngineItemTypes.SparkPlug || engineItemType == EngineStorage.EngineItemTypes.Piston;
		}

		// Token: 0x06008F09 RID: 36617 RVA: 0x0032CFDC File Offset: 0x0032B1DC
		public static bool BoostsTopSpeed(this EngineStorage.EngineItemTypes engineItemType)
		{
			return engineItemType == EngineStorage.EngineItemTypes.Carburetor || engineItemType == EngineStorage.EngineItemTypes.Crankshaft || engineItemType == EngineStorage.EngineItemTypes.Piston;
		}

		// Token: 0x06008F0A RID: 36618 RVA: 0x0032CFEC File Offset: 0x0032B1EC
		public static bool BoostsFuelEconomy(this EngineStorage.EngineItemTypes engineItemType)
		{
			return engineItemType == EngineStorage.EngineItemTypes.Carburetor || engineItemType == EngineStorage.EngineItemTypes.Valve;
		}
	}
}
