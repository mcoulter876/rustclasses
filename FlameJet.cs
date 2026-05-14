using System;
using UnityEngine;

// Token: 0x0200049A RID: 1178
public class FlameJet : MonoBehaviour
{
	// Token: 0x06003998 RID: 14744 RVA: 0x001663C8 File Offset: 0x001645C8
	private void Initialize()
	{
		this.currentColor = this.startColor;
		this.tesselation = 0.1f;
		this.numSegments = Mathf.CeilToInt(this.maxLength / this.tesselation);
		this.spacing = this.maxLength / (float)this.numSegments;
		if (this.currentSegments.Length != this.numSegments)
		{
			this.currentSegments = new Vector3[this.numSegments];
		}
	}

	// Token: 0x06003999 RID: 14745 RVA: 0x0016643C File Offset: 0x0016463C
	private void Awake()
	{
		this.Initialize();
	}

	// Token: 0x0600399A RID: 14746 RVA: 0x00166444 File Offset: 0x00164644
	public void LateUpdate()
	{
		if (!this.externalUpdate)
		{
			this.UpdateLine();
		}
	}

	// Token: 0x0600399B RID: 14747 RVA: 0x00166454 File Offset: 0x00164654
	public void SetOn(bool isOn)
	{
		this.on = isOn;
	}

	// Token: 0x0600399C RID: 14748 RVA: 0x00166460 File Offset: 0x00164660
	private float curve(float x)
	{
		return x * x;
	}

	// Token: 0x0600399D RID: 14749 RVA: 0x00166468 File Offset: 0x00164668
	public void UpdateLine()
	{
		this.currentColor.a = Mathf.Lerp(this.currentColor.a, this.on ? 1f : 0f, Time.deltaTime * 40f);
		this.line.SetColors(this.currentColor, this.endColor);
		if (this.lastWorldSegments == null)
		{
			this.lastWorldSegments = new Vector3[this.numSegments];
		}
		int num = this.currentSegments.Length;
		for (int i = 0; i < num; i++)
		{
			float x = 0f;
			float y = 0f;
			if (this.lastWorldSegments != null && this.lastWorldSegments[i] != Vector3.zero && i > 0)
			{
				Vector3 a = base.transform.InverseTransformPoint(this.lastWorldSegments[i]);
				float f = (float)i / (float)this.currentSegments.Length;
				Vector3 vector = Vector3.Lerp(a, Vector3.zero, Time.deltaTime * this.drag);
				vector = Vector3.Lerp(Vector3.zero, vector, Mathf.Sqrt(f));
				x = vector.x;
				y = vector.y;
			}
			if (i == 0)
			{
				y = (x = 0f);
			}
			Vector3 vector2 = new Vector3(x, y, (float)i * this.spacing);
			this.currentSegments[i] = vector2;
			this.lastWorldSegments[i] = base.transform.TransformPoint(vector2);
		}
		this.line.positionCount = this.numSegments;
		this.line.SetPositions(this.currentSegments);
		if (this.autoDisable && !this.on && this.currentColor.a < 0.01f)
		{
			this.currentColor.a = 0f;
			this.line.SetColors(this.currentColor, this.endColor);
			base.enabled = false;
		}
	}

	// Token: 0x040025B0 RID: 9648
	public LineRenderer line;

	// Token: 0x040025B1 RID: 9649
	public float tesselation = 0.025f;

	// Token: 0x040025B2 RID: 9650
	private float length;

	// Token: 0x040025B3 RID: 9651
	public float maxLength = 2f;

	// Token: 0x040025B4 RID: 9652
	public float drag;

	// Token: 0x040025B5 RID: 9653
	private int numSegments;

	// Token: 0x040025B6 RID: 9654
	private float spacing;

	// Token: 0x040025B7 RID: 9655
	public bool on;

	// Token: 0x040025B8 RID: 9656
	public bool autoDisable;

	// Token: 0x040025B9 RID: 9657
	private Vector3[] lastWorldSegments;

	// Token: 0x040025BA RID: 9658
	private Vector3[] currentSegments = new Vector3[0];

	// Token: 0x040025BB RID: 9659
	public Color startColor;

	// Token: 0x040025BC RID: 9660
	public Color endColor;

	// Token: 0x040025BD RID: 9661
	public Color currentColor;

	// Token: 0x040025BE RID: 9662
	public bool externalUpdate;
}
