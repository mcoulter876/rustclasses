using System;
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
	// Token: 0x020014FC RID: 5372
	[AddComponentMenu("UI/Extensions/Primitives/UI Circle Simple")]
	public class UICircleSimple : UIPrimitiveBase
	{
		// Token: 0x060078BC RID: 30908 RVA: 0x002A7238 File Offset: 0x002A5438
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			float num = (base.rectTransform.rect.width < base.rectTransform.rect.height) ? base.rectTransform.rect.width : base.rectTransform.rect.height;
			float num2 = this.ThicknessIsOutside ? (-base.rectTransform.pivot.x * num - this.Thickness) : (-base.rectTransform.pivot.x * num);
			float num3 = this.ThicknessIsOutside ? (-base.rectTransform.pivot.x * num) : (-base.rectTransform.pivot.x * num + this.Thickness);
			vh.Clear();
			this.indices.Clear();
			this.vertices.Clear();
			int item = 0;
			int num4 = 1;
			float num5 = 360f / (float)this.ArcSteps;
			float num6 = Mathf.Cos(0f);
			float num7 = Mathf.Sin(0f);
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.color = this.color;
			simpleVert.position = new Vector2(num2 * num6, num2 * num7);
			simpleVert.uv0 = new Vector2(simpleVert.position.x / num + 0.5f, simpleVert.position.y / num + 0.5f);
			this.vertices.Add(simpleVert);
			Vector2 zero = new Vector2(num3 * num6, num3 * num7);
			if (this.Fill)
			{
				zero = Vector2.zero;
			}
			simpleVert.position = zero;
			simpleVert.uv0 = (this.Fill ? this.uvCenter : new Vector2(simpleVert.position.x / num + 0.5f, simpleVert.position.y / num + 0.5f));
			this.vertices.Add(simpleVert);
			for (int i = 1; i <= this.ArcSteps; i++)
			{
				float f = 0.017453292f * ((float)i * num5);
				num6 = Mathf.Cos(f);
				num7 = Mathf.Sin(f);
				simpleVert.color = this.color;
				simpleVert.position = new Vector2(num2 * num6, num2 * num7);
				simpleVert.uv0 = new Vector2(simpleVert.position.x / num + 0.5f, simpleVert.position.y / num + 0.5f);
				this.vertices.Add(simpleVert);
				if (!this.Fill)
				{
					simpleVert.position = new Vector2(num3 * num6, num3 * num7);
					simpleVert.uv0 = new Vector2(simpleVert.position.x / num + 0.5f, simpleVert.position.y / num + 0.5f);
					this.vertices.Add(simpleVert);
					int item2 = num4;
					this.indices.Add(item);
					this.indices.Add(num4 + 1);
					this.indices.Add(num4);
					num4++;
					item = num4;
					num4++;
					this.indices.Add(item);
					this.indices.Add(num4);
					this.indices.Add(item2);
				}
				else
				{
					this.indices.Add(item);
					this.indices.Add(num4 + 1);
					this.indices.Add(1);
					num4++;
					item = num4;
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

		// Token: 0x060078BD RID: 30909 RVA: 0x002A764C File Offset: 0x002A584C
		public void SetArcSteps(int steps)
		{
			this.ArcSteps = steps;
			this.SetVerticesDirty();
		}

		// Token: 0x060078BE RID: 30910 RVA: 0x002A765C File Offset: 0x002A585C
		public void SetFill(bool fill)
		{
			this.Fill = fill;
			this.SetVerticesDirty();
		}

		// Token: 0x060078BF RID: 30911 RVA: 0x002A766C File Offset: 0x002A586C
		public void SetBaseColor(Color color)
		{
			this.color = color;
			this.SetVerticesDirty();
		}

		// Token: 0x060078C0 RID: 30912 RVA: 0x002A767C File Offset: 0x002A587C
		public void UpdateBaseAlpha(float value)
		{
			Color color = this.color;
			color.a = value;
			this.color = color;
			this.SetVerticesDirty();
		}

		// Token: 0x060078C1 RID: 30913 RVA: 0x002A76A8 File Offset: 0x002A58A8
		public void SetThickness(int thickness)
		{
			this.Thickness = (float)thickness;
			this.SetVerticesDirty();
		}

		// Token: 0x040072C6 RID: 29382
		[Range(0f, 1000f)]
		[Tooltip("The Arc Steps property defines the number of segments that the Arc will be divided into.")]
		public int ArcSteps = 100;

		// Token: 0x040072C7 RID: 29383
		public bool Fill = true;

		// Token: 0x040072C8 RID: 29384
		public float Thickness = 5f;

		// Token: 0x040072C9 RID: 29385
		public bool ThicknessIsOutside;

		// Token: 0x040072CA RID: 29386
		private List<int> indices = new List<int>();

		// Token: 0x040072CB RID: 29387
		private List<UIVertex> vertices = new List<UIVertex>();

		// Token: 0x040072CC RID: 29388
		private Vector2 uvCenter = new Vector2(0.5f, 0.5f);
	}
}
