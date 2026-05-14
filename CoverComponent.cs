using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001861 RID: 6241
	public class CoverComponent : MonoBehaviour, IServerComponent
	{
		// Token: 0x0600905B RID: 36955 RVA: 0x0033424C File Offset: 0x0033244C
		private void OnEnable()
		{
			if (this.coverGroup != null)
			{
				this.coverGroup.GenerateCovers(base.gameObject);
			}
			SingletonComponent<NpcCoverManager>.Instance.Add(this);
		}

		// Token: 0x0600905C RID: 36956 RVA: 0x00334274 File Offset: 0x00332474
		private void OnDisable()
		{
			if (SingletonComponent<NpcCoverManager>.Instance != null)
			{
				SingletonComponent<NpcCoverManager>.Instance.Remove(this);
			}
		}

		// Token: 0x0600905D RID: 36957 RVA: 0x00334290 File Offset: 0x00332490
		public bool GetCovers(List<Cover> covers, Vector3 from)
		{
			return this.coverGroup.GetCovers(base.transform, covers, from);
		}

		// Token: 0x0600905E RID: 36958 RVA: 0x003342A8 File Offset: 0x003324A8
		[Button("Bake")]
		public void Bake()
		{
			if (this.coverGroup == null)
			{
				return;
			}
			this.coverGroup.GenerateCovers(base.gameObject);
		}

		// Token: 0x04008A67 RID: 35431
		[SerializeReference]
		[global::Polymorphic]
		public CoverGroup coverGroup;
	}
}
