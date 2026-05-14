using System;
using System.Collections.Generic;

namespace Instancing
{
	// Token: 0x02001440 RID: 5184
	[Serializable]
	public class InstancedPrefabConfig
	{
		// Token: 0x06007603 RID: 30211 RVA: 0x002993C4 File Offset: 0x002975C4
		public InstancedPrefabConfig(uint prefabId)
		{
			this.PrefabId = prefabId;
		}

		// Token: 0x04006F82 RID: 28546
		public uint PrefabId;

		// Token: 0x04006F83 RID: 28547
		public List<InstancedMeshConfig> Meshes = new List<InstancedMeshConfig>();
	}
}
