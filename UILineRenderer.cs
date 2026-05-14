using System;
using System.Collections.Generic;
using UnityEngine.Sprites;

namespace UnityEngine.UI.Extensions
{
	// Token: 0x02001501 RID: 5377
	[AddComponentMenu("UI/Extensions/Primitives/UILineRenderer")]
	[RequireComponent(typeof(RectTransform))]
	public class UILineRenderer : UIPrimitiveBase
	{
		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x060078E5 RID: 30949 RVA: 0x002A85CC File Offset: 0x002A67CC
		// (set) Token: 0x060078E6 RID: 30950 RVA: 0x002A85D4 File Offset: 0x002A67D4
		public float LineThickness
		{
			get
			{
				return this.lineThickness;
			}
			set
			{
				this.lineThickness = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x060078E7 RID: 30951 RVA: 0x002A85E4 File Offset: 0x002A67E4
		// (set) Token: 0x060078E8 RID: 30952 RVA: 0x002A85EC File Offset: 0x002A67EC
		public bool RelativeSize
		{
			get
			{
				return this.relativeSize;
			}
			set
			{
				this.relativeSize = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x060078E9 RID: 30953 RVA: 0x002A85FC File Offset: 0x002A67FC
		// (set) Token: 0x060078EA RID: 30954 RVA: 0x002A8604 File Offset: 0x002A6804
		public bool LineList
		{
			get
			{
				return this.lineList;
			}
			set
			{
				this.lineList = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x060078EB RID: 30955 RVA: 0x002A8614 File Offset: 0x002A6814
		// (set) Token: 0x060078EC RID: 30956 RVA: 0x002A861C File Offset: 0x002A681C
		public bool LineCaps
		{
			get
			{
				return this.lineCaps;
			}
			set
			{
				this.lineCaps = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x060078ED RID: 30957 RVA: 0x002A862C File Offset: 0x002A682C
		// (set) Token: 0x060078EE RID: 30958 RVA: 0x002A8634 File Offset: 0x002A6834
		public int BezierSegmentsPerCurve
		{
			get
			{
				return this.bezierSegmentsPerCurve;
			}
			set
			{
				this.bezierSegmentsPerCurve = value;
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x060078EF RID: 30959 RVA: 0x002A8640 File Offset: 0x002A6840
		// (set) Token: 0x060078F0 RID: 30960 RVA: 0x002A8648 File Offset: 0x002A6848
		public Vector2[] Points
		{
			get
			{
				return this.m_points;
			}
			set
			{
				if (this.m_points == value)
				{
					return;
				}
				this.m_points = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x060078F1 RID: 30961 RVA: 0x002A8664 File Offset: 0x002A6864
		// (set) Token: 0x060078F2 RID: 30962 RVA: 0x002A866C File Offset: 0x002A686C
		public List<Vector2[]> Segments
		{
			get
			{
				return this.m_segments;
			}
			set
			{
				this.m_segments = value;
				this.SetAllDirty();
			}
		}

		// Token: 0x060078F3 RID: 30963 RVA: 0x002A867C File Offset: 0x002A687C
		private void PopulateMesh(VertexHelper vh, Vector2[] pointsToDraw)
		{
			if (this.BezierMode != UILineRenderer.BezierType.None && this.BezierMode != UILineRenderer.BezierType.Catenary && pointsToDraw.Length > 3)
			{
				BezierPath bezierPath = new BezierPath();
				bezierPath.SetControlPoints(pointsToDraw);
				bezierPath.SegmentsPerCurve = this.bezierSegmentsPerCurve;
				UILineRenderer.BezierType bezierMode = this.BezierMode;
				List<Vector2> list;
				if (bezierMode != UILineRenderer.BezierType.Basic)
				{
					if (bezierMode != UILineRenderer.BezierType.Improved)
					{
						list = bezierPath.GetDrawingPoints2();
					}
					else
					{
						list = bezierPath.GetDrawingPoints1();
					}
				}
				else
				{
					list = bezierPath.GetDrawingPoints0();
				}
				pointsToDraw = list.ToArray();
			}
			if (this.BezierMode == UILineRenderer.BezierType.Catenary && pointsToDraw.Length == 2)
			{
				pointsToDraw = new CableCurve(pointsToDraw)
				{
					slack = base.Resoloution,
					steps = this.BezierSegmentsPerCurve
				}.Points();
			}
			if (base.ImproveResolution != ResolutionMode.None)
			{
				pointsToDraw = base.IncreaseResolution(pointsToDraw);
			}
			float num = (!this.relativeSize) ? 1f : base.rectTransform.rect.width;
			float num2 = (!this.relativeSize) ? 1f : base.rectTransform.rect.height;
			float num3 = -base.rectTransform.pivot.x * num;
			float num4 = -base.rectTransform.pivot.y * num2;
			List<UIVertex[]> list2 = new List<UIVertex[]>();
			if (this.lineList)
			{
				for (int i = 1; i < pointsToDraw.Length; i += 2)
				{
					Vector2 vector = pointsToDraw[i - 1];
					Vector2 vector2 = pointsToDraw[i];
					vector = new Vector2(vector.x * num + num3, vector.y * num2 + num4);
					vector2 = new Vector2(vector2.x * num + num3, vector2.y * num2 + num4);
					if (this.lineCaps)
					{
						list2.Add(this.CreateLineCap(vector, vector2, UILineRenderer.SegmentType.Start));
					}
					list2.Add(this.CreateLineSegment(vector, vector2, UILineRenderer.SegmentType.Middle, (list2.Count > 1) ? list2[list2.Count - 2] : null));
					if (this.lineCaps)
					{
						list2.Add(this.CreateLineCap(vector, vector2, UILineRenderer.SegmentType.End));
					}
				}
			}
			else
			{
				for (int j = 1; j < pointsToDraw.Length; j++)
				{
					Vector2 vector3 = pointsToDraw[j - 1];
					Vector2 vector4 = pointsToDraw[j];
					vector3 = new Vector2(vector3.x * num + num3, vector3.y * num2 + num4);
					vector4 = new Vector2(vector4.x * num + num3, vector4.y * num2 + num4);
					if (this.lineCaps && j == 1)
					{
						list2.Add(this.CreateLineCap(vector3, vector4, UILineRenderer.SegmentType.Start));
					}
					list2.Add(this.CreateLineSegment(vector3, vector4, UILineRenderer.SegmentType.Middle, null));
					if (this.lineCaps && j == pointsToDraw.Length - 1)
					{
						list2.Add(this.CreateLineCap(vector3, vector4, UILineRenderer.SegmentType.End));
					}
				}
			}
			for (int k = 0; k < list2.Count; k++)
			{
				if (!this.lineList && k < list2.Count - 1)
				{
					Vector3 v = list2[k][1].position - list2[k][2].position;
					Vector3 v2 = list2[k + 1][2].position - list2[k + 1][1].position;
					float num5 = Vector2.Angle(v, v2) * 0.017453292f;
					float num6 = Mathf.Sign(Vector3.Cross(v.normalized, v2.normalized).z);
					float num7 = this.lineThickness / (2f * Mathf.Tan(num5 / 2f));
					Vector3 position = list2[k][2].position - v.normalized * num7 * num6;
					Vector3 position2 = list2[k][3].position + v.normalized * num7 * num6;
					UILineRenderer.JoinType joinType = this.LineJoins;
					if (joinType == UILineRenderer.JoinType.Miter)
					{
						if (num7 < v.magnitude / 2f && num7 < v2.magnitude / 2f && num5 > 0.2617994f)
						{
							list2[k][2].position = position;
							list2[k][3].position = position2;
							list2[k + 1][0].position = position2;
							list2[k + 1][1].position = position;
						}
						else
						{
							joinType = UILineRenderer.JoinType.Bevel;
						}
					}
					if (joinType == UILineRenderer.JoinType.Bevel)
					{
						if (num7 < v.magnitude / 2f && num7 < v2.magnitude / 2f && num5 > 0.5235988f)
						{
							if (num6 < 0f)
							{
								list2[k][2].position = position;
								list2[k + 1][1].position = position;
							}
							else
							{
								list2[k][3].position = position2;
								list2[k + 1][0].position = position2;
							}
						}
						UIVertex[] verts = new UIVertex[]
						{
							list2[k][2],
							list2[k][3],
							list2[k + 1][0],
							list2[k + 1][1]
						};
						vh.AddUIVertexQuad(verts);
					}
				}
				vh.AddUIVertexQuad(list2[k]);
			}
			if (vh.currentVertCount > 64000)
			{
				Debug.LogError("Max Verticies size is 64000, current mesh vertcies count is [" + vh.currentVertCount.ToString() + "] - Cannot Draw");
				vh.Clear();
				return;
			}
		}

		// Token: 0x060078F4 RID: 30964 RVA: 0x002A8C88 File Offset: 0x002A6E88
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			if (this.m_points != null && this.m_points.Length != 0)
			{
				this.GeneratedUVs();
				vh.Clear();
				this.PopulateMesh(vh, this.m_points);
				return;
			}
			if (this.m_segments != null && this.m_segments.Count > 0)
			{
				this.GeneratedUVs();
				vh.Clear();
				for (int i = 0; i < this.m_segments.Count; i++)
				{
					Vector2[] pointsToDraw = this.m_segments[i];
					this.PopulateMesh(vh, pointsToDraw);
				}
			}
		}

		// Token: 0x060078F5 RID: 30965 RVA: 0x002A8D10 File Offset: 0x002A6F10
		private UIVertex[] CreateLineCap(Vector2 start, Vector2 end, UILineRenderer.SegmentType type)
		{
			if (type == UILineRenderer.SegmentType.Start)
			{
				Vector2 start2 = start - (end - start).normalized * this.lineThickness / 2f;
				return this.CreateLineSegment(start2, start, UILineRenderer.SegmentType.Start, null);
			}
			if (type == UILineRenderer.SegmentType.End)
			{
				Vector2 end2 = end + (end - start).normalized * this.lineThickness / 2f;
				return this.CreateLineSegment(end, end2, UILineRenderer.SegmentType.End, null);
			}
			Debug.LogError("Bad SegmentType passed in to CreateLineCap. Must be SegmentType.Start or SegmentType.End");
			return null;
		}

		// Token: 0x060078F6 RID: 30966 RVA: 0x002A8D9C File Offset: 0x002A6F9C
		private UIVertex[] CreateLineSegment(Vector2 start, Vector2 end, UILineRenderer.SegmentType type, UIVertex[] previousVert = null)
		{
			Vector2 b = new Vector2(start.y - end.y, end.x - start.x).normalized * this.lineThickness / 2f;
			Vector2 vector = Vector2.zero;
			Vector2 vector2 = Vector2.zero;
			if (previousVert != null)
			{
				vector = new Vector2(previousVert[3].position.x, previousVert[3].position.y);
				vector2 = new Vector2(previousVert[2].position.x, previousVert[2].position.y);
			}
			else
			{
				vector = start - b;
				vector2 = start + b;
			}
			Vector2 vector3 = end + b;
			Vector2 vector4 = end - b;
			switch (type)
			{
			case UILineRenderer.SegmentType.Start:
				return base.SetVbo(new Vector2[]
				{
					vector,
					vector2,
					vector3,
					vector4
				}, UILineRenderer.startUvs);
			case UILineRenderer.SegmentType.End:
				return base.SetVbo(new Vector2[]
				{
					vector,
					vector2,
					vector3,
					vector4
				}, UILineRenderer.endUvs);
			case UILineRenderer.SegmentType.Full:
				return base.SetVbo(new Vector2[]
				{
					vector,
					vector2,
					vector3,
					vector4
				}, UILineRenderer.fullUvs);
			}
			return base.SetVbo(new Vector2[]
			{
				vector,
				vector2,
				vector3,
				vector4
			}, UILineRenderer.middleUvs);
		}

		// Token: 0x060078F7 RID: 30967 RVA: 0x002A8F58 File Offset: 0x002A7158
		protected override void GeneratedUVs()
		{
			if (base.activeSprite != null)
			{
				Vector4 outerUV = DataUtility.GetOuterUV(base.activeSprite);
				Vector4 innerUV = DataUtility.GetInnerUV(base.activeSprite);
				UILineRenderer.UV_TOP_LEFT = new Vector2(outerUV.x, outerUV.y);
				UILineRenderer.UV_BOTTOM_LEFT = new Vector2(outerUV.x, outerUV.w);
				UILineRenderer.UV_TOP_CENTER_LEFT = new Vector2(innerUV.x, innerUV.y);
				UILineRenderer.UV_TOP_CENTER_RIGHT = new Vector2(innerUV.z, innerUV.y);
				UILineRenderer.UV_BOTTOM_CENTER_LEFT = new Vector2(innerUV.x, innerUV.w);
				UILineRenderer.UV_BOTTOM_CENTER_RIGHT = new Vector2(innerUV.z, innerUV.w);
				UILineRenderer.UV_TOP_RIGHT = new Vector2(outerUV.z, outerUV.y);
				UILineRenderer.UV_BOTTOM_RIGHT = new Vector2(outerUV.z, outerUV.w);
			}
			else
			{
				UILineRenderer.UV_TOP_LEFT = Vector2.zero;
				UILineRenderer.UV_BOTTOM_LEFT = new Vector2(0f, 1f);
				UILineRenderer.UV_TOP_CENTER_LEFT = new Vector2(0.5f, 0f);
				UILineRenderer.UV_TOP_CENTER_RIGHT = new Vector2(0.5f, 0f);
				UILineRenderer.UV_BOTTOM_CENTER_LEFT = new Vector2(0.5f, 1f);
				UILineRenderer.UV_BOTTOM_CENTER_RIGHT = new Vector2(0.5f, 1f);
				UILineRenderer.UV_TOP_RIGHT = new Vector2(1f, 0f);
				UILineRenderer.UV_BOTTOM_RIGHT = Vector2.one;
			}
			UILineRenderer.startUvs = new Vector2[]
			{
				UILineRenderer.UV_TOP_LEFT,
				UILineRenderer.UV_BOTTOM_LEFT,
				UILineRenderer.UV_BOTTOM_CENTER_LEFT,
				UILineRenderer.UV_TOP_CENTER_LEFT
			};
			UILineRenderer.middleUvs = new Vector2[]
			{
				UILineRenderer.UV_TOP_CENTER_LEFT,
				UILineRenderer.UV_BOTTOM_CENTER_LEFT,
				UILineRenderer.UV_BOTTOM_CENTER_RIGHT,
				UILineRenderer.UV_TOP_CENTER_RIGHT
			};
			UILineRenderer.endUvs = new Vector2[]
			{
				UILineRenderer.UV_TOP_CENTER_RIGHT,
				UILineRenderer.UV_BOTTOM_CENTER_RIGHT,
				UILineRenderer.UV_BOTTOM_RIGHT,
				UILineRenderer.UV_TOP_RIGHT
			};
			UILineRenderer.fullUvs = new Vector2[]
			{
				UILineRenderer.UV_TOP_LEFT,
				UILineRenderer.UV_BOTTOM_LEFT,
				UILineRenderer.UV_BOTTOM_RIGHT,
				UILineRenderer.UV_TOP_RIGHT
			};
		}

		// Token: 0x060078F8 RID: 30968 RVA: 0x002A91BC File Offset: 0x002A73BC
		protected override void ResolutionToNativeSize(float distance)
		{
			if (base.UseNativeSize)
			{
				this.m_Resolution = distance / (base.activeSprite.rect.width / base.pixelsPerUnit);
				this.lineThickness = base.activeSprite.rect.height / base.pixelsPerUnit;
			}
		}

		// Token: 0x060078F9 RID: 30969 RVA: 0x002A9214 File Offset: 0x002A7414
		private int GetSegmentPointCount()
		{
			List<Vector2[]> segments = this.Segments;
			if (segments != null && segments.Count > 0)
			{
				int num = 0;
				foreach (Vector2[] array in this.Segments)
				{
					num += array.Length;
				}
				return num;
			}
			return this.Points.Length;
		}

		// Token: 0x060078FA RID: 30970 RVA: 0x002A928C File Offset: 0x002A748C
		public Vector2 GetPosition(int index, int segmentIndex = 0)
		{
			if (segmentIndex > 0)
			{
				return this.Segments[segmentIndex - 1][index - 1];
			}
			if (this.Segments.Count > 0)
			{
				int num = 0;
				int num2 = index;
				foreach (Vector2[] array in this.Segments)
				{
					if (num2 - array.Length <= 0)
					{
						break;
					}
					num2 -= array.Length;
					num++;
				}
				return this.Segments[num][num2 - 1];
			}
			return this.Points[index - 1];
		}

		// Token: 0x060078FB RID: 30971 RVA: 0x002A933C File Offset: 0x002A753C
		public Vector2 GetPositionBySegment(int index, int segment)
		{
			return this.Segments[segment][index - 1];
		}

		// Token: 0x060078FC RID: 30972 RVA: 0x002A9354 File Offset: 0x002A7554
		public Vector2 GetClosestPoint(Vector2 p1, Vector2 p2, Vector2 p3)
		{
			Vector2 lhs = p3 - p1;
			Vector2 a = p2 - p1;
			float d = Mathf.Clamp01(Vector2.Dot(lhs, a.normalized) / a.magnitude);
			return p1 + a * d;
		}

		// Token: 0x040072E3 RID: 29411
		private const float MIN_MITER_JOIN = 0.2617994f;

		// Token: 0x040072E4 RID: 29412
		private const float MIN_BEVEL_NICE_JOIN = 0.5235988f;

		// Token: 0x040072E5 RID: 29413
		private static Vector2 UV_TOP_LEFT;

		// Token: 0x040072E6 RID: 29414
		private static Vector2 UV_BOTTOM_LEFT;

		// Token: 0x040072E7 RID: 29415
		private static Vector2 UV_TOP_CENTER_LEFT;

		// Token: 0x040072E8 RID: 29416
		private static Vector2 UV_TOP_CENTER_RIGHT;

		// Token: 0x040072E9 RID: 29417
		private static Vector2 UV_BOTTOM_CENTER_LEFT;

		// Token: 0x040072EA RID: 29418
		private static Vector2 UV_BOTTOM_CENTER_RIGHT;

		// Token: 0x040072EB RID: 29419
		private static Vector2 UV_TOP_RIGHT;

		// Token: 0x040072EC RID: 29420
		private static Vector2 UV_BOTTOM_RIGHT;

		// Token: 0x040072ED RID: 29421
		private static Vector2[] startUvs;

		// Token: 0x040072EE RID: 29422
		private static Vector2[] middleUvs;

		// Token: 0x040072EF RID: 29423
		private static Vector2[] endUvs;

		// Token: 0x040072F0 RID: 29424
		private static Vector2[] fullUvs;

		// Token: 0x040072F1 RID: 29425
		[SerializeField]
		[Tooltip("Points to draw lines between\n Can be improved using the Resolution Option")]
		internal Vector2[] m_points;

		// Token: 0x040072F2 RID: 29426
		[Tooltip("Segments to be drawn\n This is a list of arrays of points")]
		[SerializeField]
		internal List<Vector2[]> m_segments;

		// Token: 0x040072F3 RID: 29427
		[Tooltip("Thickness of the line")]
		[SerializeField]
		internal float lineThickness = 2f;

		// Token: 0x040072F4 RID: 29428
		[Tooltip("Use the relative bounds of the Rect Transform (0,0 -> 0,1) or screen space coordinates")]
		[SerializeField]
		internal bool relativeSize;

		// Token: 0x040072F5 RID: 29429
		[Tooltip("Do the points identify a single line or split pairs of lines")]
		[SerializeField]
		internal bool lineList;

		// Token: 0x040072F6 RID: 29430
		[Tooltip("Add end caps to each line\nMultiple caps when used with Line List")]
		[SerializeField]
		internal bool lineCaps;

		// Token: 0x040072F7 RID: 29431
		[Tooltip("Resolution of the Bezier curve, different to line Resolution")]
		[SerializeField]
		internal int bezierSegmentsPerCurve = 10;

		// Token: 0x040072F8 RID: 29432
		[Tooltip("The type of Join used between lines, Square/Mitre or Curved/Bevel")]
		public UILineRenderer.JoinType LineJoins;

		// Token: 0x040072F9 RID: 29433
		[Tooltip("Bezier method to apply to line, see docs for options\nCan't be used in conjunction with Resolution as Bezier already changes the resolution")]
		public UILineRenderer.BezierType BezierMode;

		// Token: 0x040072FA RID: 29434
		[HideInInspector]
		public bool drivenExternally;

		// Token: 0x02001502 RID: 5378
		private enum SegmentType
		{
			// Token: 0x040072FC RID: 29436
			Start,
			// Token: 0x040072FD RID: 29437
			Middle,
			// Token: 0x040072FE RID: 29438
			End,
			// Token: 0x040072FF RID: 29439
			Full
		}

		// Token: 0x02001503 RID: 5379
		public enum JoinType
		{
			// Token: 0x04007301 RID: 29441
			Bevel,
			// Token: 0x04007302 RID: 29442
			Miter
		}

		// Token: 0x02001504 RID: 5380
		public enum BezierType
		{
			// Token: 0x04007304 RID: 29444
			None,
			// Token: 0x04007305 RID: 29445
			Quick,
			// Token: 0x04007306 RID: 29446
			Basic,
			// Token: 0x04007307 RID: 29447
			Improved,
			// Token: 0x04007308 RID: 29448
			Catenary
		}
	}
}
