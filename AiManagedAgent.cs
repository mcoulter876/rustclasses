using System;
using UnityEngine;

namespace Rust.Ai
{
	// Token: 0x0200183B RID: 6203
	[DefaultExecutionOrder(-102)]
	public class AiManagedAgent : FacepunchBehaviour, IServerComponent
	{
		// Token: 0x06008FBB RID: 36795 RVA: 0x0032F7D4 File Offset: 0x0032D9D4
		private void OnEnable()
		{
			this.isRegistered = false;
			if (SingletonComponent<AiManager>.Instance == null || !SingletonComponent<AiManager>.Instance.enabled || AiManager.nav_disable)
			{
				base.enabled = false;
				return;
			}
		}

		// Token: 0x06008FBC RID: 36796 RVA: 0x0032F808 File Offset: 0x0032DA08
		private void DelayedRegistration()
		{
			if (!this.isRegistered)
			{
				this.isRegistered = true;
			}
		}

		// Token: 0x06008FBD RID: 36797 RVA: 0x0032F81C File Offset: 0x0032DA1C
		private void OnDisable()
		{
			if (Application.isQuitting)
			{
				return;
			}
			if (!(SingletonComponent<AiManager>.Instance == null) && SingletonComponent<AiManager>.Instance.enabled)
			{
				bool flag = this.isRegistered;
			}
		}

		// Token: 0x04008989 RID: 35209
		[Tooltip("TODO: Replace with actual agent type id on the NavMeshAgent when we upgrade to 5.6.1 or above.")]
		public int AgentTypeIndex;

		// Token: 0x0400898A RID: 35210
		[ReadOnly]
		[NonSerialized]
		public Vector2i NavmeshGridCoord;

		// Token: 0x0400898B RID: 35211
		private bool isRegistered;
	}
}
