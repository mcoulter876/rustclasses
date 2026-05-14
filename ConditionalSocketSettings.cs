using System;

namespace Rust.Modular
{
	// Token: 0x02001814 RID: 6164
	[Serializable]
	public class ConditionalSocketSettings
	{
		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06008F03 RID: 36611 RVA: 0x0032CF7C File Offset: 0x0032B17C
		public bool HasSocketRestrictions
		{
			get
			{
				return this.restrictOnLocation || this.restrictOnWheel;
			}
		}

		// Token: 0x040088E4 RID: 35044
		public bool restrictOnLocation;

		// Token: 0x040088E5 RID: 35045
		public ConditionalSocketSettings.LocationCondition locationRestriction;

		// Token: 0x040088E6 RID: 35046
		public bool restrictOnWheel;

		// Token: 0x040088E7 RID: 35047
		public ModularVehicleSocket.SocketWheelType wheelRestriction;

		// Token: 0x02001815 RID: 6165
		public enum LocationCondition
		{
			// Token: 0x040088E9 RID: 35049
			Middle,
			// Token: 0x040088EA RID: 35050
			Front,
			// Token: 0x040088EB RID: 35051
			Back,
			// Token: 0x040088EC RID: 35052
			NotMiddle,
			// Token: 0x040088ED RID: 35053
			NotFront,
			// Token: 0x040088EE RID: 35054
			NotBack
		}
	}
}
