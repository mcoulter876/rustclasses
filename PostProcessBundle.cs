using System;
using UnityEngine.Assertions;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001575 RID: 5493
	public sealed class PostProcessBundle
	{
		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06007ABF RID: 31423 RVA: 0x002B5C34 File Offset: 0x002B3E34
		// (set) Token: 0x06007AC0 RID: 31424 RVA: 0x002B5C3C File Offset: 0x002B3E3C
		public PostProcessAttribute attribute { get; private set; }

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06007AC1 RID: 31425 RVA: 0x002B5C48 File Offset: 0x002B3E48
		// (set) Token: 0x06007AC2 RID: 31426 RVA: 0x002B5C50 File Offset: 0x002B3E50
		public PostProcessEffectSettings settings { get; private set; }

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06007AC3 RID: 31427 RVA: 0x002B5C5C File Offset: 0x002B3E5C
		internal PostProcessEffectRenderer renderer
		{
			get
			{
				if (this.m_Renderer == null)
				{
					Assert.IsNotNull<Type>(this.attribute.renderer);
					Type renderer = this.attribute.renderer;
					this.m_Renderer = (PostProcessEffectRenderer)Activator.CreateInstance(renderer);
					this.m_Renderer.SetSettings(this.settings);
					this.m_Renderer.Init();
				}
				return this.m_Renderer;
			}
		}

		// Token: 0x06007AC4 RID: 31428 RVA: 0x002B5CC0 File Offset: 0x002B3EC0
		internal PostProcessBundle(PostProcessEffectSettings settings)
		{
			Assert.IsNotNull<PostProcessEffectSettings>(settings);
			this.settings = settings;
			this.attribute = settings.GetType().GetAttribute<PostProcessAttribute>();
		}

		// Token: 0x06007AC5 RID: 31429 RVA: 0x002B5CE8 File Offset: 0x002B3EE8
		internal void Release()
		{
			if (this.m_Renderer != null)
			{
				this.m_Renderer.Release();
			}
			RuntimeUtilities.Destroy(this.settings);
		}

		// Token: 0x06007AC6 RID: 31430 RVA: 0x002B5D08 File Offset: 0x002B3F08
		internal void ResetHistory()
		{
			if (this.m_Renderer != null)
			{
				this.m_Renderer.ResetHistory();
			}
		}

		// Token: 0x06007AC7 RID: 31431 RVA: 0x002B5D20 File Offset: 0x002B3F20
		internal T CastSettings<T>() where T : PostProcessEffectSettings
		{
			return (T)((object)this.settings);
		}

		// Token: 0x06007AC8 RID: 31432 RVA: 0x002B5D30 File Offset: 0x002B3F30
		internal T CastRenderer<T>() where T : PostProcessEffectRenderer
		{
			return (T)((object)this.renderer);
		}

		// Token: 0x0400750F RID: 29967
		private PostProcessEffectRenderer m_Renderer;
	}
}
