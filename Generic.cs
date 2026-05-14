using System;
using UnityEngine.SceneManagement;

namespace Rust
{
	// Token: 0x020017E6 RID: 6118
	public static class Generic
	{
		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06008E5D RID: 36445 RVA: 0x00329E0C File Offset: 0x0032800C
		public static Scene BatchingScene
		{
			get
			{
				if (!Generic._batchingScene.IsValid())
				{
					Generic._batchingScene = SceneManager.CreateScene("Batching");
				}
				return Generic._batchingScene;
			}
		}

		// Token: 0x0400882B RID: 34859
		private static Scene _batchingScene;
	}
}
