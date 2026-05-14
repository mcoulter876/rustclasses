using System;
using UnityEngine;

namespace Smaa
{
	// Token: 0x020013AB RID: 5035
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	[AddComponentMenu("Image Effects/Subpixel Morphological Antialiasing")]
	public class SMAA : MonoBehaviour
	{
		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x060073AA RID: 29610 RVA: 0x0028D3A4 File Offset: 0x0028B5A4
		public Material Material
		{
			get
			{
				if (this.m_Material == null)
				{
					this.m_Material = new Material(this.Shader);
					this.m_Material.hideFlags = HideFlags.HideAndDontSave;
				}
				return this.m_Material;
			}
		}

		// Token: 0x04006D82 RID: 28034
		public DebugPass DebugPass;

		// Token: 0x04006D83 RID: 28035
		public QualityPreset Quality = QualityPreset.High;

		// Token: 0x04006D84 RID: 28036
		public EdgeDetectionMethod DetectionMethod = EdgeDetectionMethod.Luma;

		// Token: 0x04006D85 RID: 28037
		public bool UsePredication;

		// Token: 0x04006D86 RID: 28038
		public Preset CustomPreset;

		// Token: 0x04006D87 RID: 28039
		public PredicationPreset CustomPredicationPreset;

		// Token: 0x04006D88 RID: 28040
		public Shader Shader;

		// Token: 0x04006D89 RID: 28041
		public Texture2D AreaTex;

		// Token: 0x04006D8A RID: 28042
		public Texture2D SearchTex;

		// Token: 0x04006D8B RID: 28043
		protected Camera m_Camera;

		// Token: 0x04006D8C RID: 28044
		protected Preset m_LowPreset;

		// Token: 0x04006D8D RID: 28045
		protected Preset m_MediumPreset;

		// Token: 0x04006D8E RID: 28046
		protected Preset m_HighPreset;

		// Token: 0x04006D8F RID: 28047
		protected Preset m_UltraPreset;

		// Token: 0x04006D90 RID: 28048
		protected Material m_Material;
	}
}
