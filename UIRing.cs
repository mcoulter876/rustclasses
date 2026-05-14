using System;
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
	// Token: 0x0200150E RID: 5390
	[AddComponentMenu("UI/Extensions/Primitives/UI Ring")]
	public class UIRing : UIPrimitiveBase
	{
		// Token: 0x0600794B RID: 31051 RVA: 0x002AB1C4 File Offset: 0x002A93C4
		protected override void OnPopulateMesh(VertexHelper vh)
		{
			float num = this.innerRadius * 2f;
			float num2 = this.outerRadius * 2f;
			vh.Clear();
			this.indices.Clear();
			this.vertices.Clear();
			int item = 0;
			int num3 = 1;
			float num4 = 360f / (float)this.ArcSteps;
			float num5 = Mathf.Cos(0f);
			float num6 = Mathf.Sin(0f);
			UIVertex simpleVert = UIVertex.simpleVert;
			simpleVert.color = this.color;
			simpleVert.position = new Vector2(num2 * num5, num2 * num6);
			this.vertices.Add(simpleVert);
			Vector2 v = new Vector2(num * num5, num * num6);
			simpleVert.position = v;
			this.vertices.Add(simpleVert);
			for (int i = 1; i <= this.ArcSteps; i++)
			{
				float f = 0.017453292f * ((float)i * num4);
				num5 = Mathf.Cos(f);
				num6 = Mathf.Sin(f);
				simpleVert.color = this.color;
				simpleVert.position = new Vector2(num2 * num5, num2 * num6);
				this.vertices.Add(simpleVert);
				simpleVert.position = new Vector2(num * num5, num * num6);
				this.vertices.Add(simpleVert);
				int item2 = num3;
				this.indices.Add(item);
				this.indices.Add(num3 + 1);
				this.indices.Add(num3);
				num3++;
				item = num3;
				num3++;
				this.indices.Add(item);
				this.indices.Add(num3);
				this.indices.Add(item2);
			}
			vh.AddUIVertexStream(this.vertices, this.indices);
		}

		// Token: 0x0600794C RID: 31052 RVA: 0x002AB39C File Offset: 0x002A959C
		public void SetArcSteps(int steps)
		{
			this.ArcSteps = steps;
			this.SetVerticesDirty();
		}

		// Token: 0x0600794D RID: 31053 RVA: 0x002AB3AC File Offset: 0x002A95AC
		public void SetBaseColor(Color color)
		{
			this.color = color;
			this.SetVerticesDirty();
		}

		// Token: 0x0600794E RID: 31054 RVA: 0x002AB3BC File Offset: 0x002A95BC
		public void UpdateBaseAlpha(float value)
		{
			Color color = this.color;
			color.a = value;
			this.color = color;
			this.SetVerticesDirty();
		}

		// Token: 0x04007346 RID: 29510
		public float innerRadius = 16f;

		// Token: 0x04007347 RID: 29511
		public float outerRadius = 32f;

		// Token: 0x04007348 RID: 29512
		[Range(0f, 1000f)]
		[Tooltip("The Arc Steps property defines the number of segments that the Arc will be divided into.")]
		public int ArcSteps = 100;

		// Token: 0x04007349 RID: 29513
		private List<int> indices = new List<int>();

		// Token: 0x0400734A RID: 29514
		private List<UIVertex> vertices = new List<UIVertex>();
	}
}
