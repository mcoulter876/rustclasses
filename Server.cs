using System;
using UnityEngine.SceneManagement;

namespace Rust
{
	// Token: 0x020017E7 RID: 6119
	public static class Server
	{
		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06008E5E RID: 36446 RVA: 0x00329E30 File Offset: 0x00328030
		public static Scene EntityScene
		{
			get
			{
				if (!Server._entityScene.IsValid())
				{
					Server._entityScene = SceneManager.CreateScene("Server Entities");
				}
				return Server._entityScene;
			}
		}

		// Token: 0x0400882C RID: 34860
		public const float UseDistance = 3f;

		// Token: 0x0400882D RID: 34861
		private static Scene _entityScene;
	}
}
