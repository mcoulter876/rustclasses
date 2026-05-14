using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001874 RID: 6260
	public class RustNavmeshModifierVolume : MonoBehaviour, IServerComponent
	{
		// Token: 0x060090C9 RID: 37065 RVA: 0x00336950 File Offset: 0x00334B50
		private void Awake()
		{
			RustNavmeshModifierVolume.AllModifierVolumes.Add(base.transform.position, this);
		}

		// Token: 0x060090CA RID: 37066 RVA: 0x00336968 File Offset: 0x00334B68
		private void OnDestroy()
		{
			RustNavmeshModifierVolume.AllModifierVolumes.Remove(base.transform.position, this);
		}

		// Token: 0x04008AAE RID: 35502
		public static global::SparseGrid<RustNavmeshModifierVolume> AllModifierVolumes = new global::SparseGrid<RustNavmeshModifierVolume>(32);
	}
}
