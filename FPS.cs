using System;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001777 RID: 6007
	[ConsoleSystem.Factory("fps")]
	public class FPS : ConsoleSystem
	{
		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06008AFE RID: 35582 RVA: 0x0031ABA0 File Offset: 0x00318DA0
		// (set) Token: 0x06008AFF RID: 35583 RVA: 0x0031ABBC File Offset: 0x00318DBC
		[ServerVar(Saved = true)]
		[ClientVar(Saved = true)]
		public static int limit
		{
			get
			{
				if (FPS._limit == -1)
				{
					FPS._limit = Application.targetFrameRate;
				}
				return FPS._limit;
			}
			set
			{
				FPS._limit = value;
				Application.targetFrameRate = FPS._limit;
			}
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06008B00 RID: 35584 RVA: 0x0031ABD0 File Offset: 0x00318DD0
		// (set) Token: 0x06008B01 RID: 35585 RVA: 0x0031ABD8 File Offset: 0x00318DD8
		[ClientVar]
		public static int graph
		{
			get
			{
				return FPS.m_graph;
			}
			set
			{
				FPS.m_graph = value;
				if (!global::MainCamera.mainCamera)
				{
					return;
				}
				global::FPSGraph component = global::MainCamera.mainCamera.GetComponent<global::FPSGraph>();
				if (!component)
				{
					return;
				}
				component.Refresh();
			}
		}

		// Token: 0x040085A9 RID: 34217
		private static int _limit = 240;

		// Token: 0x040085AA RID: 34218
		private static int m_graph;
	}
}
