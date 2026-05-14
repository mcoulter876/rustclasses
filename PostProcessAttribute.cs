using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001520 RID: 5408
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class PostProcessAttribute : Attribute
	{
		// Token: 0x060079DC RID: 31196 RVA: 0x002AE2A8 File Offset: 0x002AC4A8
		public PostProcessAttribute(Type renderer, PostProcessEvent eventType, string menuItem, bool allowInSceneView = true)
		{
			this.renderer = renderer;
			this.eventType = eventType;
			this.menuItem = menuItem;
			this.allowInSceneView = allowInSceneView;
			this.builtinEffect = false;
		}

		// Token: 0x060079DD RID: 31197 RVA: 0x002AE2D4 File Offset: 0x002AC4D4
		internal PostProcessAttribute(Type renderer, string menuItem, bool allowInSceneView = true)
		{
			this.renderer = renderer;
			this.menuItem = menuItem;
			this.allowInSceneView = allowInSceneView;
			this.builtinEffect = true;
		}

		// Token: 0x040073B7 RID: 29623
		public readonly Type renderer;

		// Token: 0x040073B8 RID: 29624
		public readonly PostProcessEvent eventType;

		// Token: 0x040073B9 RID: 29625
		public readonly string menuItem;

		// Token: 0x040073BA RID: 29626
		public readonly bool allowInSceneView;

		// Token: 0x040073BB RID: 29627
		internal readonly bool builtinEffect;
	}
}
