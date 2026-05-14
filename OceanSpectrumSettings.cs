using System;
using UnityEngine;

namespace Rust.Water5
{
	// Token: 0x02001810 RID: 6160
	[CreateAssetMenu(fileName = "New Spectrum Settings", menuName = "Water5/Spectrum Settings")]
	public class OceanSpectrumSettings : ScriptableObject
	{
		// Token: 0x06008EFB RID: 36603 RVA: 0x0032CE94 File Offset: 0x0032B094
		[Button("Update Spectrum")]
		public void UpdateSpectrum()
		{
			global::WaterSystem instance = global::WaterSystem.Instance;
			if (instance == null)
			{
				return;
			}
			instance.Refresh();
		}

		// Token: 0x06008EFC RID: 36604 RVA: 0x0032CEA8 File Offset: 0x0032B0A8
		public MaterialSettings GetMaterial(bool inDeepSea)
		{
			if (!inDeepSea)
			{
				return this.mainlandMaterial;
			}
			return this.deepSeaMaterial;
		}

		// Token: 0x040088C5 RID: 35013
		public global::OceanSettings oceanSettings;

		// Token: 0x040088C6 RID: 35014
		[Header("Deep Wave Settings")]
		public float g;

		// Token: 0x040088C7 RID: 35015
		public float beaufort;

		// Token: 0x040088C8 RID: 35016
		public float depth;

		// Token: 0x040088C9 RID: 35017
		public SpectrumSettings local;

		// Token: 0x040088CA RID: 35018
		public SpectrumSettings swell;

		// Token: 0x040088CB RID: 35019
		[Header("Material Settings")]
		public MaterialSettings mainlandMaterial;

		// Token: 0x040088CC RID: 35020
		public MaterialSettings deepSeaMaterial;
	}
}
