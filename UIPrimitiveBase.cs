using System;
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
	// Token: 0x0200150D RID: 5389
	public class UIPrimitiveBase : MaskableGraphic, ILayoutElement, ICanvasRaycastFilter
	{
		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06007925 RID: 31013 RVA: 0x002AAA4C File Offset: 0x002A8C4C
		// (set) Token: 0x06007926 RID: 31014 RVA: 0x002AAA54 File Offset: 0x002A8C54
		public Sprite sprite
		{
			get
			{
				return this.m_Sprite;
			}
			set
			{
				if (SetPropertyUtility.SetClass<Sprite>(ref this.m_Sprite, value))
				{
					this.GeneratedUVs();
				}
				this.SetAllDirty();
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06007927 RID: 31015 RVA: 0x002AAA70 File Offset: 0x002A8C70
		// (set) Token: 0x06007928 RID: 31016 RVA: 0x002AAA78 File Offset: 0x002A8C78
		public Sprite overrideSprite
		{
			get
			{
				return this.activeSprite;
			}
			set
			{
				if (SetPropertyUtility.SetClass<Sprite>(ref this.m_OverrideSprite, value))
				{
					this.GeneratedUVs();
				}
				this.SetAllDirty();
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06007929 RID: 31017 RVA: 0x002AAA94 File Offset: 0x002A8C94
		protected Sprite activeSprite
		{
			get
			{
				if (!(this.m_OverrideSprite != null))
				{
					return this.sprite;
				}
				return this.m_OverrideSprite;
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x0600792A RID: 31018 RVA: 0x002AAAB4 File Offset: 0x002A8CB4
		// (set) Token: 0x0600792B RID: 31019 RVA: 0x002AAABC File Offset: 0x002A8CBC
		public float eventAlphaThreshold
		{
			get
			{
				return this.m_EventAlphaThreshold;
			}
			set
			{
				this.m_EventAlphaThreshold = value;
			}
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x0600792C RID: 31020 RVA: 0x002AAAC8 File Offset: 0x002A8CC8
		// (set) Token: 0x0600792D RID: 31021 RVA: 0x002AAAD0 File Offset: 0x002A8CD0
		public ResolutionMode ImproveResolution
		{
			get
			{
				return this.m_improveResolution;
			}
			set
			{
				this.m_improveResolution = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x0600792E RID: 31022 RVA: 0x002AAAE0 File Offset: 0x002A8CE0
		// (set) Token: 0x0600792F RID: 31023 RVA: 0x002AAAE8 File Offset: 0x002A8CE8
		public float Resoloution
		{
			get
			{
				return this.m_Resolution;
			}
			set
			{
				this.m_Resolution = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06007930 RID: 31024 RVA: 0x002AAAF8 File Offset: 0x002A8CF8
		// (set) Token: 0x06007931 RID: 31025 RVA: 0x002AAB00 File Offset: 0x002A8D00
		public bool UseNativeSize
		{
			get
			{
				return this.m_useNativeSize;
			}
			set
			{
				this.m_useNativeSize = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x06007932 RID: 31026 RVA: 0x002AAB10 File Offset: 0x002A8D10
		protected UIPrimitiveBase()
		{
			base.useLegacyMeshGeneration = false;
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06007933 RID: 31027 RVA: 0x002AAB38 File Offset: 0x002A8D38
		public static Material defaultETC1GraphicMaterial
		{
			get
			{
				if (UIPrimitiveBase.s_ETC1DefaultUI == null)
				{
					UIPrimitiveBase.s_ETC1DefaultUI = Canvas.GetETC1SupportedCanvasMaterial();
				}
				return UIPrimitiveBase.s_ETC1DefaultUI;
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06007934 RID: 31028 RVA: 0x002AAB58 File Offset: 0x002A8D58
		public override Texture mainTexture
		{
			get
			{
				if (!(this.activeSprite == null))
				{
					return this.activeSprite.texture;
				}
				if (this.material != null && this.material.mainTexture != null)
				{
					return this.material.mainTexture;
				}
				return Graphic.s_WhiteTexture;
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06007935 RID: 31029 RVA: 0x002AABB4 File Offset: 0x002A8DB4
		public bool hasBorder
		{
			get
			{
				return this.activeSprite != null && this.activeSprite.border.sqrMagnitude > 0f;
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06007936 RID: 31030 RVA: 0x002AABEC File Offset: 0x002A8DEC
		public float pixelsPerUnit
		{
			get
			{
				float num = 100f;
				if (this.activeSprite)
				{
					num = this.activeSprite.pixelsPerUnit;
				}
				float num2 = 100f;
				if (base.canvas)
				{
					num2 = base.canvas.referencePixelsPerUnit;
				}
				return num / num2;
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06007937 RID: 31031 RVA: 0x002AAC3C File Offset: 0x002A8E3C
		// (set) Token: 0x06007938 RID: 31032 RVA: 0x002AAC8C File Offset: 0x002A8E8C
		public override Material material
		{
			get
			{
				if (this.m_Material != null)
				{
					return this.m_Material;
				}
				if (this.activeSprite && this.activeSprite.associatedAlphaSplitTexture != null)
				{
					return UIPrimitiveBase.defaultETC1GraphicMaterial;
				}
				return this.defaultMaterial;
			}
			set
			{
				base.material = value;
			}
		}

		// Token: 0x06007939 RID: 31033 RVA: 0x002AAC98 File Offset: 0x002A8E98
		protected UIVertex[] SetVbo(Vector2[] vertices, Vector2[] uvs)
		{
			UIVertex[] array = new UIVertex[4];
			for (int i = 0; i < vertices.Length; i++)
			{
				UIVertex simpleVert = UIVertex.simpleVert;
				simpleVert.color = this.color;
				simpleVert.position = vertices[i];
				simpleVert.uv0 = uvs[i];
				array[i] = simpleVert;
			}
			return array;
		}

		// Token: 0x0600793A RID: 31034 RVA: 0x002AAD04 File Offset: 0x002A8F04
		protected Vector2[] IncreaseResolution(Vector2[] input)
		{
			return this.IncreaseResolution(new List<Vector2>(input)).ToArray();
		}

		// Token: 0x0600793B RID: 31035 RVA: 0x002AAD18 File Offset: 0x002A8F18
		protected List<Vector2> IncreaseResolution(List<Vector2> input)
		{
			this.outputList.Clear();
			ResolutionMode improveResolution = this.ImproveResolution;
			if (improveResolution != ResolutionMode.PerSegment)
			{
				if (improveResolution == ResolutionMode.PerLine)
				{
					float num = 0f;
					for (int i = 0; i < input.Count - 1; i++)
					{
						num += Vector2.Distance(input[i], input[i + 1]);
					}
					this.ResolutionToNativeSize(num);
					float num2 = num / this.m_Resolution;
					int num3 = 0;
					for (int j = 0; j < input.Count - 1; j++)
					{
						Vector2 vector = input[j];
						this.outputList.Add(vector);
						Vector2 vector2 = input[j + 1];
						float num4 = Vector2.Distance(vector, vector2) / num2;
						float num5 = 1f / num4;
						int num6 = 0;
						while ((float)num6 < num4)
						{
							this.outputList.Add(Vector2.Lerp(vector, vector2, (float)num6 * num5));
							num3++;
							num6++;
						}
						this.outputList.Add(vector2);
					}
				}
			}
			else
			{
				for (int k = 0; k < input.Count - 1; k++)
				{
					Vector2 vector3 = input[k];
					this.outputList.Add(vector3);
					Vector2 vector4 = input[k + 1];
					this.ResolutionToNativeSize(Vector2.Distance(vector3, vector4));
					float num2 = 1f / this.m_Resolution;
					for (float num7 = 1f; num7 < this.m_Resolution; num7 += 1f)
					{
						this.outputList.Add(Vector2.Lerp(vector3, vector4, num2 * num7));
					}
					this.outputList.Add(vector4);
				}
			}
			return this.outputList;
		}

		// Token: 0x0600793C RID: 31036 RVA: 0x002AAED0 File Offset: 0x002A90D0
		protected virtual void GeneratedUVs()
		{
		}

		// Token: 0x0600793D RID: 31037 RVA: 0x002AAED4 File Offset: 0x002A90D4
		protected virtual void ResolutionToNativeSize(float distance)
		{
		}

		// Token: 0x0600793E RID: 31038 RVA: 0x002AAED8 File Offset: 0x002A90D8
		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x0600793F RID: 31039 RVA: 0x002AAEDC File Offset: 0x002A90DC
		public virtual void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06007940 RID: 31040 RVA: 0x002AAEE0 File Offset: 0x002A90E0
		public virtual float minWidth
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06007941 RID: 31041 RVA: 0x002AAEE8 File Offset: 0x002A90E8
		public virtual float preferredWidth
		{
			get
			{
				if (this.overrideSprite == null)
				{
					return 0f;
				}
				return this.overrideSprite.rect.size.x / this.pixelsPerUnit;
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06007942 RID: 31042 RVA: 0x002AAF28 File Offset: 0x002A9128
		public virtual float flexibleWidth
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06007943 RID: 31043 RVA: 0x002AAF30 File Offset: 0x002A9130
		public virtual float minHeight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06007944 RID: 31044 RVA: 0x002AAF38 File Offset: 0x002A9138
		public virtual float preferredHeight
		{
			get
			{
				if (this.overrideSprite == null)
				{
					return 0f;
				}
				return this.overrideSprite.rect.size.y / this.pixelsPerUnit;
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06007945 RID: 31045 RVA: 0x002AAF78 File Offset: 0x002A9178
		public virtual float flexibleHeight
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06007946 RID: 31046 RVA: 0x002AAF80 File Offset: 0x002A9180
		public virtual int layoutPriority
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06007947 RID: 31047 RVA: 0x002AAF84 File Offset: 0x002A9184
		public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
		{
			if (this.m_EventAlphaThreshold >= 1f)
			{
				return true;
			}
			Sprite overrideSprite = this.overrideSprite;
			if (overrideSprite == null)
			{
				return true;
			}
			Vector2 vector;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(base.rectTransform, screenPoint, eventCamera, out vector);
			Rect pixelAdjustedRect = base.GetPixelAdjustedRect();
			vector.x += base.rectTransform.pivot.x * pixelAdjustedRect.width;
			vector.y += base.rectTransform.pivot.y * pixelAdjustedRect.height;
			vector = this.MapCoordinate(vector, pixelAdjustedRect);
			Rect textureRect = overrideSprite.textureRect;
			Vector2 vector2 = new Vector2(vector.x / textureRect.width, vector.y / textureRect.height);
			float u = Mathf.Lerp(textureRect.x, textureRect.xMax, vector2.x) / (float)overrideSprite.texture.width;
			float v = Mathf.Lerp(textureRect.y, textureRect.yMax, vector2.y) / (float)overrideSprite.texture.height;
			bool result;
			try
			{
				result = (overrideSprite.texture.GetPixelBilinear(u, v).a >= this.m_EventAlphaThreshold);
			}
			catch (UnityException ex)
			{
				Debug.LogError("Using clickAlphaThreshold lower than 1 on Image whose sprite texture cannot be read. " + ex.Message + " Also make sure to disable sprite packing for this sprite.", this);
				result = true;
			}
			return result;
		}

		// Token: 0x06007948 RID: 31048 RVA: 0x002AB0EC File Offset: 0x002A92EC
		private Vector2 MapCoordinate(Vector2 local, Rect rect)
		{
			Rect rect2 = this.sprite.rect;
			return new Vector2(local.x * rect.width, local.y * rect.height);
		}

		// Token: 0x06007949 RID: 31049 RVA: 0x002AB11C File Offset: 0x002A931C
		private Vector4 GetAdjustedBorders(Vector4 border, Rect rect)
		{
			for (int i = 0; i <= 1; i++)
			{
				float num = border[i] + border[i + 2];
				if (rect.size[i] < num && num != 0f)
				{
					float num2 = rect.size[i] / num;
					ref Vector4 ptr = ref border;
					int index = i;
					ptr[index] *= num2;
					ptr = ref border;
					index = i + 2;
					ptr[index] *= num2;
				}
			}
			return border;
		}

		// Token: 0x0600794A RID: 31050 RVA: 0x002AB1B4 File Offset: 0x002A93B4
		protected override void OnEnable()
		{
			base.OnEnable();
			this.SetAllDirty();
		}

		// Token: 0x0400733E RID: 29502
		protected static Material s_ETC1DefaultUI;

		// Token: 0x0400733F RID: 29503
		private List<Vector2> outputList = new List<Vector2>();

		// Token: 0x04007340 RID: 29504
		[SerializeField]
		private Sprite m_Sprite;

		// Token: 0x04007341 RID: 29505
		[NonSerialized]
		private Sprite m_OverrideSprite;

		// Token: 0x04007342 RID: 29506
		internal float m_EventAlphaThreshold = 1f;

		// Token: 0x04007343 RID: 29507
		[SerializeField]
		private ResolutionMode m_improveResolution;

		// Token: 0x04007344 RID: 29508
		[SerializeField]
		protected float m_Resolution;

		// Token: 0x04007345 RID: 29509
		[SerializeField]
		private bool m_useNativeSize;
	}
}
