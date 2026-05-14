using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011CE RID: 4558
[ExecuteInEditMode]
public class PieShape : Graphic
{
	// Token: 0x1700086F RID: 2159
	// (get) Token: 0x06006D2F RID: 27951 RVA: 0x00271390 File Offset: 0x0026F590
	// (set) Token: 0x06006D30 RID: 27952 RVA: 0x00271398 File Offset: 0x0026F598
	public Rect drawRect { get; private set; }

	// Token: 0x17000870 RID: 2160
	// (get) Token: 0x06006D31 RID: 27953 RVA: 0x002713A4 File Offset: 0x0026F5A4
	// (set) Token: 0x06006D32 RID: 27954 RVA: 0x002713AC File Offset: 0x0026F5AC
	public Vector2 centrePosition { get; private set; }

	// Token: 0x17000871 RID: 2161
	// (get) Token: 0x06006D33 RID: 27955 RVA: 0x002713B8 File Offset: 0x0026F5B8
	// (set) Token: 0x06006D34 RID: 27956 RVA: 0x002713C0 File Offset: 0x0026F5C0
	public Vector2 firstPosition { get; private set; }

	// Token: 0x17000872 RID: 2162
	// (get) Token: 0x06006D35 RID: 27957 RVA: 0x002713CC File Offset: 0x0026F5CC
	// (set) Token: 0x06006D36 RID: 27958 RVA: 0x002713D4 File Offset: 0x0026F5D4
	public Vector2 lastPosition { get; private set; }

	// Token: 0x17000873 RID: 2163
	// (get) Token: 0x06006D37 RID: 27959 RVA: 0x002713E0 File Offset: 0x0026F5E0
	// (set) Token: 0x06006D38 RID: 27960 RVA: 0x002713E8 File Offset: 0x0026F5E8
	public Vector3 averagePosition { get; private set; } = default(Vector2);

	// Token: 0x06006D39 RID: 27961 RVA: 0x002713F4 File Offset: 0x0026F5F4
	protected override void OnPopulateMesh(VertexHelper vbo)
	{
		this.drawRect = default(Rect);
		vbo.Clear();
		UIVertex simpleVert = UIVertex.simpleVert;
		float num = this.startRadius;
		float num2 = this.endRadius;
		if (this.startRadius > this.endRadius)
		{
			num2 = this.endRadius + 360f;
		}
		float num3 = Mathf.Floor((num2 - num) / 6f);
		if (num3 <= 1f)
		{
			return;
		}
		float num4 = (num2 - num) / num3;
		float num5 = num + (num2 - num) * 0.5f;
		this.averagePosition = default(Vector3);
		Color color = this.color;
		float num6 = base.rectTransform.rect.height * 0.5f;
		Vector2 b = new Vector2(Mathf.Sin(num5 * 0.017453292f), Mathf.Cos(num5 * 0.017453292f)) * this.border;
		int num7 = 0;
		this.firstPosition = Vector2.zero;
		this.lastPosition = Vector2.zero;
		for (float num8 = num; num8 < num2; num8 += num4)
		{
			if (this.debugDrawing)
			{
				if (color == Color.red)
				{
					color = Color.white;
				}
				else
				{
					color = Color.red;
				}
			}
			simpleVert.color = color;
			float num9 = Mathf.Sin(num8 * 0.017453292f);
			float num10 = Mathf.Cos(num8 * 0.017453292f);
			float num11 = num8 + num4;
			if (num11 > num2)
			{
				num11 = num2;
			}
			float num12 = Mathf.Sin(num11 * 0.017453292f);
			float num13 = Mathf.Cos(num11 * 0.017453292f);
			simpleVert.position = new Vector2(num9 * this.outerSize * num6, num10 * this.outerSize * num6) + b;
			if (vbo.currentVertCount == 0)
			{
				this.firstPosition = simpleVert.position;
				if (this.calculateAverage)
				{
					this.averagePosition = simpleVert.position;
				}
			}
			else if (this.calculateAverage)
			{
				this.averagePosition += simpleVert.position;
			}
			vbo.AddVert(simpleVert);
			simpleVert.position = new Vector2(num12 * this.outerSize * num6, num13 * this.outerSize * num6) + b;
			if (this.calculateAverage)
			{
				this.averagePosition += simpleVert.position;
			}
			vbo.AddVert(simpleVert);
			simpleVert.position = new Vector2(num12 * this.innerSize * num6, num13 * this.innerSize * num6) + b;
			if (this.calculateAverage)
			{
				this.averagePosition += simpleVert.position;
			}
			this.lastPosition = simpleVert.position;
			vbo.AddVert(simpleVert);
			simpleVert.position = new Vector2(num9 * this.innerSize * num6, num10 * this.innerSize * num6) + b;
			if (this.calculateAverage)
			{
				this.averagePosition += simpleVert.position;
			}
			vbo.AddVert(simpleVert);
			vbo.AddTriangle(num7, num7 + 1, num7 + 2);
			vbo.AddTriangle(num7 + 2, num7 + 3, num7);
			num7 += 4;
		}
		if (this.calculateAverage)
		{
			this.averagePosition = new Vector3(this.averagePosition.x / (float)vbo.currentVertCount, this.averagePosition.y / (float)vbo.currentVertCount, this.averagePosition.z / (float)vbo.currentVertCount);
		}
		this.drawRect = new Rect(Mathf.Min(this.firstPosition.x, this.lastPosition.x), Mathf.Min(this.firstPosition.y, this.lastPosition.y), Mathf.Abs(this.firstPosition.x - this.lastPosition.x), Mathf.Abs(this.firstPosition.y - this.lastPosition.y));
		this.centrePosition = Vector2.Lerp(this.firstPosition, this.lastPosition, 0.5f);
	}

	// Token: 0x040065C6 RID: 26054
	[Range(0f, 1f)]
	public float outerSize = 1f;

	// Token: 0x040065C7 RID: 26055
	[Range(0f, 1f)]
	public float innerSize = 0.5f;

	// Token: 0x040065C8 RID: 26056
	public float startRadius = -45f;

	// Token: 0x040065C9 RID: 26057
	public float endRadius = 45f;

	// Token: 0x040065CA RID: 26058
	public float border;

	// Token: 0x040065CB RID: 26059
	public bool debugDrawing;

	// Token: 0x040065D1 RID: 26065
	public bool calculateAverage;
}
