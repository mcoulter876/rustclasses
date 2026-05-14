using System;

namespace UnityEngine.UI.Extensions
{
	// Token: 0x020014FD RID: 5373
	[AddComponentMenu("UI/Extensions/Primitives/Cut Corners")]
	public class UICornerCut : UIPrimitiveBase
	{
		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x060078C3 RID: 30915 RVA: 0x002A7710 File Offset: 0x002A5910
		// (set) Token: 0x060078C4 RID: 30916 RVA: 0x002A7718 File Offset: 0x002A5918
		public bool CutUL
		{
			get
			{
				return this.m_cutUL;
			}
			set
			{
				this.m_cutUL = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x060078C5 RID: 30917 RVA: 0x002A7728 File Offset: 0x002A5928
		// (set) Token: 0x060078C6 RID: 30918 RVA: 0x002A7730 File Offset: 0x002A5930
		public bool CutUR
		{
			get
			{
				return this.m_cutUR;
			}
			set
			{
				this.m_cutUR = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x060078C7 RID: 30919 RVA: 0x002A7740 File Offset: 0x002A5940
		// (set) Token: 0x060078C8 RID: 30920 RVA: 0x002A7748 File Offset: 0x002A5948
		public bool CutLL
		{
			get
			{
				return this.m_cutLL;
			}
			set
			{
				this.m_cutLL = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x060078C9 RID: 30921 RVA: 0x002A7758 File Offset: 0x002A5958
		// (set) Token: 0x060078CA RID: 30922 RVA: 0x002A7760 File Offset: 0x002A5960
		public bool CutLR
		{
			get
			{
				return this.m_cutLR;
			}
			set
			{
				this.m_cutLR = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x060078CB RID: 30923 RVA: 0x002A7770 File Offset: 0x002A5970
		// (set) Token: 0x060078CC RID: 30924 RVA: 0x002A7778 File Offset: 0x002A5978
		public bool MakeColumns
		{
			get
			{
				return this.m_makeColumns;
			}
			set
			{
				this.m_makeColumns = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x060078CD RID: 30925 RVA: 0x002A7788 File Offset: 0x002A5988
		// (set) Token: 0x060078CE RID: 30926 RVA: 0x002A7790 File Offset: 0x002A5990
		public bool UseColorUp
		{
			get
			{
				return this.m_useColorUp;
			}
			set
			{
				this.m_useColorUp = value;
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060078CF RID: 30927 RVA: 0x002A779C File Offset: 0x002A599C
		// (set) Token: 0x060078D0 RID: 30928 RVA: 0x002A77A4 File Offset: 0x002A59A4
		public Color32 ColorUp
		{
			get
			{
				return this.m_colorUp;
			}
			set
			{
				this.m_colorUp = value;
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x060078D1 RID: 30929 RVA: 0x002A77B0 File Offset: 0x002A59B0
		// (set) Token: 0x060078D2 RID: 30930 RVA: 0x002A77B8 File Offset: 0x002A59B8
		public bool UseColorDown
		{
			get
			{
				return this.m_useColorDown;
			}
			set
			{
				this.m_useColorDown = value;
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x060078D3 RID: 30931 RVA: 0x002A77C4 File Offset: 0x002A59C4
		// (set) Token: 0x060078D4 RID: 30932 RVA: 0x002A77CC File Offset: 0x002A59CC
		public Color32 ColorDown
		{
			get
			{
				return this.m_colorDown;
			}
			set
			{
				this.m_colorDown = value;
			}
		}

		// Token: 0x060078D5 RID: 30933 RVA: 0x002A77D8 File Offset: 0x002A59D8
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			Rect rect = base.rectTransform.rect;
			Rect rect2 = rect;
			Color32 color = this.color;
			bool flag = this.m_cutUL | this.m_cutUR;
			bool flag2 = this.m_cutLL | this.m_cutLR;
			bool flag3 = this.m_cutLL | this.m_cutUL;
			bool flag4 = this.m_cutLR | this.m_cutUR;
			if ((flag || flag2) && this.cornerSize.sqrMagnitude > 0f)
			{
				vh.Clear();
				if (flag3)
				{
					rect2.xMin += this.cornerSize.x;
				}
				if (flag2)
				{
					rect2.yMin += this.cornerSize.y;
				}
				if (flag)
				{
					rect2.yMax -= this.cornerSize.y;
				}
				if (flag4)
				{
					rect2.xMax -= this.cornerSize.x;
				}
				if (this.m_makeColumns)
				{
					Vector2 vector = new Vector2(rect.xMin, this.m_cutUL ? rect2.yMax : rect.yMax);
					Vector2 vector2 = new Vector2(rect.xMax, this.m_cutUR ? rect2.yMax : rect.yMax);
					Vector2 vector3 = new Vector2(rect.xMin, this.m_cutLL ? rect2.yMin : rect.yMin);
					Vector2 vector4 = new Vector2(rect.xMax, this.m_cutLR ? rect2.yMin : rect.yMin);
					if (flag3)
					{
						UICornerCut.AddSquare(vector3, vector, new Vector2(rect2.xMin, rect.yMax), new Vector2(rect2.xMin, rect.yMin), rect, this.m_useColorUp ? this.m_colorUp : color, vh);
					}
					if (flag4)
					{
						UICornerCut.AddSquare(vector2, vector4, new Vector2(rect2.xMax, rect.yMin), new Vector2(rect2.xMax, rect.yMax), rect, this.m_useColorDown ? this.m_colorDown : color, vh);
					}
				}
				else
				{
					Vector2 vector = new Vector2(this.m_cutUL ? rect2.xMin : rect.xMin, rect.yMax);
					Vector2 vector2 = new Vector2(this.m_cutUR ? rect2.xMax : rect.xMax, rect.yMax);
					Vector2 vector3 = new Vector2(this.m_cutLL ? rect2.xMin : rect.xMin, rect.yMin);
					Vector2 vector4 = new Vector2(this.m_cutLR ? rect2.xMax : rect.xMax, rect.yMin);
					if (flag2)
					{
						UICornerCut.AddSquare(vector4, vector3, new Vector2(rect.xMin, rect2.yMin), new Vector2(rect.xMax, rect2.yMin), rect, this.m_useColorDown ? this.m_colorDown : color, vh);
					}
					if (flag)
					{
						UICornerCut.AddSquare(vector, vector2, new Vector2(rect.xMax, rect2.yMax), new Vector2(rect.xMin, rect2.yMax), rect, this.m_useColorUp ? this.m_colorUp : color, vh);
					}
				}
				if (this.m_makeColumns)
				{
					UICornerCut.AddSquare(new Rect(rect2.xMin, rect.yMin, rect2.width, rect.height), rect, color, vh);
					return;
				}
				UICornerCut.AddSquare(new Rect(rect.xMin, rect2.yMin, rect.width, rect2.height), rect, color, vh);
			}
		}

		// Token: 0x060078D6 RID: 30934 RVA: 0x002A7B88 File Offset: 0x002A5D88
		private static void AddSquare(Rect rect, Rect rectUV, Color32 color32, VertexHelper vh)
		{
			int num = UICornerCut.AddVert(rect.xMin, rect.yMin, rectUV, color32, vh);
			int idx = UICornerCut.AddVert(rect.xMin, rect.yMax, rectUV, color32, vh);
			int num2 = UICornerCut.AddVert(rect.xMax, rect.yMax, rectUV, color32, vh);
			int idx2 = UICornerCut.AddVert(rect.xMax, rect.yMin, rectUV, color32, vh);
			vh.AddTriangle(num, idx, num2);
			vh.AddTriangle(num2, idx2, num);
		}

		// Token: 0x060078D7 RID: 30935 RVA: 0x002A7C04 File Offset: 0x002A5E04
		private static void AddSquare(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Rect rectUV, Color32 color32, VertexHelper vh)
		{
			int num = UICornerCut.AddVert(a.x, a.y, rectUV, color32, vh);
			int idx = UICornerCut.AddVert(b.x, b.y, rectUV, color32, vh);
			int num2 = UICornerCut.AddVert(c.x, c.y, rectUV, color32, vh);
			int idx2 = UICornerCut.AddVert(d.x, d.y, rectUV, color32, vh);
			vh.AddTriangle(num, idx, num2);
			vh.AddTriangle(num2, idx2, num);
		}

		// Token: 0x060078D8 RID: 30936 RVA: 0x002A7C88 File Offset: 0x002A5E88
		private static int AddVert(float x, float y, Rect area, Color32 color32, VertexHelper vh)
		{
			Vector2 uv = new Vector2(Mathf.InverseLerp(area.xMin, area.xMax, x), Mathf.InverseLerp(area.yMin, area.yMax, y));
			vh.AddVert(new Vector3(x, y), color32, uv);
			return vh.currentVertCount - 1;
		}

		// Token: 0x040072CD RID: 29389
		public Vector2 cornerSize = new Vector2(16f, 16f);

		// Token: 0x040072CE RID: 29390
		[SerializeField]
		[Header("Corners to cut")]
		private bool m_cutUL = true;

		// Token: 0x040072CF RID: 29391
		[SerializeField]
		private bool m_cutUR;

		// Token: 0x040072D0 RID: 29392
		[SerializeField]
		private bool m_cutLL;

		// Token: 0x040072D1 RID: 29393
		[SerializeField]
		private bool m_cutLR;

		// Token: 0x040072D2 RID: 29394
		[Tooltip("Up-Down colors become Left-Right colors")]
		[SerializeField]
		private bool m_makeColumns;

		// Token: 0x040072D3 RID: 29395
		[Header("Color the cut bars differently")]
		[SerializeField]
		private bool m_useColorUp;

		// Token: 0x040072D4 RID: 29396
		[SerializeField]
		private Color32 m_colorUp;

		// Token: 0x040072D5 RID: 29397
		[SerializeField]
		private bool m_useColorDown;

		// Token: 0x040072D6 RID: 29398
		[SerializeField]
		private Color32 m_colorDown;
	}
}
