using System;

namespace UnityEngine.UI.Extensions
{
	// Token: 0x020014FA RID: 5370
	[AddComponentMenu("UI/Extensions/Primitives/Diamond Graph")]
	public class DiamondGraph : UIPrimitiveBase
	{
		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x060078A5 RID: 30885 RVA: 0x002A6A84 File Offset: 0x002A4C84
		// (set) Token: 0x060078A6 RID: 30886 RVA: 0x002A6A8C File Offset: 0x002A4C8C
		public float A
		{
			get
			{
				return this.m_a;
			}
			set
			{
				this.m_a = value;
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x060078A7 RID: 30887 RVA: 0x002A6A98 File Offset: 0x002A4C98
		// (set) Token: 0x060078A8 RID: 30888 RVA: 0x002A6AA0 File Offset: 0x002A4CA0
		public float B
		{
			get
			{
				return this.m_b;
			}
			set
			{
				this.m_b = value;
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x060078A9 RID: 30889 RVA: 0x002A6AAC File Offset: 0x002A4CAC
		// (set) Token: 0x060078AA RID: 30890 RVA: 0x002A6AB4 File Offset: 0x002A4CB4
		public float C
		{
			get
			{
				return this.m_c;
			}
			set
			{
				this.m_c = value;
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x060078AB RID: 30891 RVA: 0x002A6AC0 File Offset: 0x002A4CC0
		// (set) Token: 0x060078AC RID: 30892 RVA: 0x002A6AC8 File Offset: 0x002A4CC8
		public float D
		{
			get
			{
				return this.m_d;
			}
			set
			{
				this.m_d = value;
			}
		}

		// Token: 0x060078AD RID: 30893 RVA: 0x002A6AD4 File Offset: 0x002A4CD4
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
			float num = base.rectTransform.rect.width / 2f;
			this.m_a = Math.Min(1f, Math.Max(0f, this.m_a));
			this.m_b = Math.Min(1f, Math.Max(0f, this.m_b));
			this.m_c = Math.Min(1f, Math.Max(0f, this.m_c));
			this.m_d = Math.Min(1f, Math.Max(0f, this.m_d));
			Color32 color = this.color;
			vh.AddVert(new Vector3(-num * this.m_a, 0f), color, new Vector2(0f, 0f));
			vh.AddVert(new Vector3(0f, num * this.m_b), color, new Vector2(0f, 1f));
			vh.AddVert(new Vector3(num * this.m_c, 0f), color, new Vector2(1f, 1f));
			vh.AddVert(new Vector3(0f, -num * this.m_d), color, new Vector2(1f, 0f));
			vh.AddTriangle(0, 1, 2);
			vh.AddTriangle(2, 3, 0);
		}

		// Token: 0x040072B5 RID: 29365
		[SerializeField]
		private float m_a = 1f;

		// Token: 0x040072B6 RID: 29366
		[SerializeField]
		private float m_b = 1f;

		// Token: 0x040072B7 RID: 29367
		[SerializeField]
		private float m_c = 1f;

		// Token: 0x040072B8 RID: 29368
		[SerializeField]
		private float m_d = 1f;
	}
}
