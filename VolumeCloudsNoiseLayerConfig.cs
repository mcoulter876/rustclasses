using System;
using System.Text;
using UnityEngine;

// Token: 0x02000F25 RID: 3877
[Serializable]
public class VolumeCloudsNoiseLayerConfig
{
	// Token: 0x06006651 RID: 26193 RVA: 0x0024D5A0 File Offset: 0x0024B7A0
	public void CopyFrom(global::VolumeCloudsNoiseLayerConfig copy)
	{
		this.Floor = copy.Floor;
		this.Ceiling = copy.Ceiling;
		this.Frequency = copy.Frequency;
		this.Offset = copy.Offset;
		this.Octaves = copy.Octaves;
		this.Rotation = copy.Rotation;
		this.Exponent = copy.Exponent;
	}

	// Token: 0x06006652 RID: 26194 RVA: 0x0024D604 File Offset: 0x0024B804
	public void Lerp(global::VolumeCloudsNoiseLayerConfig a, global::VolumeCloudsNoiseLayerConfig b, float t)
	{
		this.Floor = Mathf.SmoothStep(a.Floor, b.Floor, t);
		this.Ceiling = Mathf.SmoothStep(a.Ceiling, b.Ceiling, t);
		this.Frequency.x = Mathf.SmoothStep(a.Frequency.x, b.Frequency.x, t);
		this.Frequency.y = Mathf.SmoothStep(a.Frequency.y, b.Frequency.y, t);
		this.Offset.x = Mathf.SmoothStep(a.Offset.x, b.Offset.x, t);
		this.Offset.y = Mathf.SmoothStep(a.Offset.y, b.Offset.y, t);
		this.Offset.z = Mathf.SmoothStep(a.Offset.z, b.Offset.z, t);
		this.Rotation = Mathf.SmoothStep(a.Rotation, b.Rotation, t);
		this.Exponent = Mathf.SmoothStep(a.Exponent, b.Exponent, t);
	}

	// Token: 0x06006653 RID: 26195 RVA: 0x0024D734 File Offset: 0x0024B934
	public void Output(StringBuilder sb, Vector2 ofs)
	{
		sb.AppendLine(string.Format("Ceiling: {0}", this.Ceiling));
		sb.AppendLine(string.Format("Floor: {0}", this.Floor));
		sb.AppendLine(string.Format("Freq: {0}", this.Frequency));
		sb.AppendLine(string.Format("Offset: {0}", ofs));
		sb.AppendLine(string.Format("Octaves: {0}", this.Octaves));
		sb.AppendLine(string.Format("Exp: {0}", this.Exponent));
	}

	// Token: 0x04005672 RID: 22130
	[Range(0f, 6f)]
	public float Ceiling = 1f;

	// Token: 0x04005673 RID: 22131
	[Range(-5f, 1f)]
	public float Floor;

	// Token: 0x04005674 RID: 22132
	public Vector2 Frequency = Vector2.one;

	// Token: 0x04005675 RID: 22133
	public Vector3 Offset = Vector3.zero;

	// Token: 0x04005676 RID: 22134
	public int Octaves = 1;

	// Token: 0x04005677 RID: 22135
	public float Rotation;

	// Token: 0x04005678 RID: 22136
	[Range(0.001f, 10f)]
	public float Exponent = 1f;
}
