using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001870 RID: 6256
	public class NpcPositionHint : MonoBehaviour, IServerComponent
	{
		// Token: 0x0600909B RID: 37019 RVA: 0x00335D54 File Offset: 0x00333F54
		private void OnDrawGizmosSelected()
		{
			if (base.transform.parent == null)
			{
				return;
			}
			NpcLevelScript npcLevelScript;
			if (!base.transform.parent.TryGetComponent<NpcLevelScript>(out npcLevelScript))
			{
				return;
			}
			npcLevelScript.OnDrawGizmosSelected();
		}

		// Token: 0x0600909C RID: 37020 RVA: 0x00335D90 File Offset: 0x00333F90
		private void OnValidate()
		{
			if (base.transform.parent == null)
			{
				return;
			}
			NpcLevelScript npcLevelScript;
			if (!base.transform.parent.TryGetComponent<NpcLevelScript>(out npcLevelScript))
			{
				return;
			}
			if (!npcLevelScript.positionHints.Contains(this))
			{
				npcLevelScript.positionHints.Add(this);
			}
		}
	}
}
