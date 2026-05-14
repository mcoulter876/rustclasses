using System;
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
	// Token: 0x020014FB RID: 5371
	[AddComponentMenu("UI/Extensions/Primitives/UI Circle")]
	public class UICircle : UIPrimitiveBase
	{
		// Token: 0x060078AF RID: 30895 RVA: 0x002A6C78 File Offset: 0x002A4E78
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			int num = this.ArcInvert ? -1 : 1;
			float num2 = ((base.rectTransform.rect.width < base.rectTransform.rect.height) ? base.rectTransform.rect.width : base.rectTransform.rect.height) - (float)this.Padding;
			float num3 = -base.rectTransform.pivot.x * num2;
			float num4 = -base.rectTransform.pivot.x * num2 + this.Thickness;
			vh.Clear();
			this.indices.Clear();
			this.vertices.Clear();
			int item = 0;
			int num5 = 1;
			float num6 = this.Arc * 360f / (float)this.ArcSteps;
			this._progress = (float)this.ArcSteps * this.Progress;
			float f = (float)num * 0.017453292f * (float)this.ArcRotation;
			float num7 = Mathf.Cos(f);
			float num8 = Mathf.Sin(f);
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.color = ((this._progress > 0f) ? this.ProgressColor : this.color);
			simpleVert.position = new Vector2(num3 * num7, num3 * num8);
			simpleVert.uv0 = new Vector2(simpleVert.position.x / num2 + 0.5f, simpleVert.position.y / num2 + 0.5f);
			this.vertices.Add(simpleVert);
			Vector2 zero = new Vector2(num4 * num7, num4 * num8);
			if (this.Fill)
			{
				zero = Vector2.zero;
			}
			simpleVert.position = zero;
			simpleVert.uv0 = (this.Fill ? this.uvCenter : new Vector2(simpleVert.position.x / num2 + 0.5f, simpleVert.position.y / num2 + 0.5f));
			this.vertices.Add(simpleVert);
			for (int i = 1; i <= this.ArcSteps; i++)
			{
				float f2 = (float)num * 0.017453292f * ((float)i * num6 + (float)this.ArcRotation);
				num7 = Mathf.Cos(f2);
				num8 = Mathf.Sin(f2);
				simpleVert.color = (((float)i > this._progress) ? this.color : this.ProgressColor);
				simpleVert.position = new Vector2(num3 * num7, num3 * num8);
				simpleVert.uv0 = new Vector2(simpleVert.position.x / num2 + 0.5f, simpleVert.position.y / num2 + 0.5f);
				this.vertices.Add(simpleVert);
				if (!this.Fill)
				{
					simpleVert.position = new Vector2(num4 * num7, num4 * num8);
					simpleVert.uv0 = new Vector2(simpleVert.position.x / num2 + 0.5f, simpleVert.position.y / num2 + 0.5f);
					this.vertices.Add(simpleVert);
					int item2 = num5;
					this.indices.Add(item);
					this.indices.Add(num5 + 1);
					this.indices.Add(num5);
					num5++;
					item = num5;
					num5++;
					this.indices.Add(item);
					this.indices.Add(num5);
					this.indices.Add(item2);
				}
				else
				{
					this.indices.Add(item);
					this.indices.Add(num5 + 1);
					if ((float)i > this._progress)
					{
						this.indices.Add(this.ArcSteps + 2);
					}
					else
					{
						this.indices.Add(1);
					}
					num5++;
					item = num5;
				}
			}
			if (this.Fill)
			{
				simpleVert.position = zero;
				simpleVert.color = this.color;
				simpleVert.uv0 = this.uvCenter;
				this.vertices.Add(simpleVert);
			}
			vh.AddUIVertexStream(this.vertices, this.indices);
		}

		// Token: 0x060078B0 RID: 30896 RVA: 0x002A70DC File Offset: 0x002A52DC
		public void SetProgress(float progress)
		{
			this.Progress = progress;
			this.SetVerticesDirty();
		}

		// Token: 0x060078B1 RID: 30897 RVA: 0x002A70EC File Offset: 0x002A52EC
		public void SetArcSteps(int steps)
		{
			this.ArcSteps = steps;
			this.SetVerticesDirty();
		}

		// Token: 0x060078B2 RID: 30898 RVA: 0x002A70FC File Offset: 0x002A52FC
		public void SetInvertArc(bool invert)
		{
			this.ArcInvert = invert;
			this.SetVerticesDirty();
		}

		// Token: 0x060078B3 RID: 30899 RVA: 0x002A710C File Offset: 0x002A530C
		public void SetArcRotation(int rotation)
		{
			this.ArcRotation = rotation;
			this.SetVerticesDirty();
		}

		// Token: 0x060078B4 RID: 30900 RVA: 0x002A711C File Offset: 0x002A531C
		public void SetFill(bool fill)
		{
			this.Fill = fill;
			this.SetVerticesDirty();
		}

		// Token: 0x060078B5 RID: 30901 RVA: 0x002A712C File Offset: 0x002A532C
		public void SetBaseColor(Color color)
		{
			this.color = color;
			this.SetVerticesDirty();
		}

		// Token: 0x060078B6 RID: 30902 RVA: 0x002A713C File Offset: 0x002A533C
		public void UpdateBaseAlpha(float value)
		{
			Color color = this.color;
			color.a = value;
			this.color = color;
			this.SetVerticesDirty();
		}

		// Token: 0x060078B7 RID: 30903 RVA: 0x002A7168 File Offset: 0x002A5368
		public void SetProgressColor(Color color)
		{
			this.ProgressColor = color;
			this.SetVerticesDirty();
		}

		// Token: 0x060078B8 RID: 30904 RVA: 0x002A7178 File Offset: 0x002A5378
		public void UpdateProgressAlpha(float value)
		{
			this.ProgressColor.a = value;
			this.SetVerticesDirty();
		}

		// Token: 0x060078B9 RID: 30905 RVA: 0x002A718C File Offset: 0x002A538C
		public void SetPadding(int padding)
		{
			this.Padding = padding;
			this.SetVerticesDirty();
		}

		// Token: 0x060078BA RID: 30906 RVA: 0x002A719C File Offset: 0x002A539C
		public void SetThickness(int thickness)
		{
			this.Thickness = (float)thickness;
			this.SetVerticesDirty();
		}

		// Token: 0x040072B9 RID: 29369
		[Tooltip("The Arc Invert property will invert the construction of the Arc.")]
		public bool ArcInvert = true;

		// Token: 0x040072BA RID: 29370
		[Range(0f, 1f)]
		[Tooltip("The Arc property is a percentage of the entire circumference of the circle.")]
		public float Arc = 1f;

		// Token: 0x040072BB RID: 29371
		[Range(0f, 1000f)]
		[Tooltip("The Arc Steps property defines the number of segments that the Arc will be divided into.")]
		public int ArcSteps = 100;

		// Token: 0x040072BC RID: 29372
		[Tooltip("The Arc Rotation property permits adjusting the geometry orientation around the Z axis.")]
		[Range(0f, 360f)]
		public int ArcRotation;

		// Token: 0x040072BD RID: 29373
		[Range(0f, 1f)]
		[Tooltip("The Progress property allows the primitive to be used as a progression indicator.")]
		public float Progress;

		// Token: 0x040072BE RID: 29374
		private float _progress;

		// Token: 0x040072BF RID: 29375
		public Color ProgressColor = new Color(255f, 255f, 255f, 255f);

		// Token: 0x040072C0 RID: 29376
		public bool Fill = true;

		// Token: 0x040072C1 RID: 29377
		public float Thickness = 5f;

		// Token: 0x040072C2 RID: 29378
		public int Padding;

		// Token: 0x040072C3 RID: 29379
		private List<int> indices = new List<int>();

		// Token: 0x040072C4 RID: 29380
		private List<UIVertex> vertices = new List<UIVertex>();

		// Token: 0x040072C5 RID: 29381
		private Vector2 uvCenter = new Vector2(0.5f, 0.5f);
	}
}
