using System;
using UnityEngine;

// Token: 0x02000AA5 RID: 2725
[ExecuteAlways]
public class FakePhysicsRope : FacepunchBehaviour, IClientComponent
{
	// Token: 0x1700069F RID: 1695
	// (get) Token: 0x060054F3 RID: 21747 RVA: 0x001E43C4 File Offset: 0x001E25C4
	protected Vector3 EndPointPosition
	{
		get
		{
			return this.endPoint.position + this.endPointOffset;
		}
	}

	// Token: 0x060054F4 RID: 21748 RVA: 0x001E43DC File Offset: 0x001E25DC
	public static Vector3 GetRationalBezierPoint(Vector3 p0, Vector3 p1, Vector3 p2, float t, float w0 = 1f, float w1 = 1f, float w2 = 1f)
	{
		Vector3 a = w0 * p0;
		Vector3 a2 = w1 * p1;
		Vector3 a3 = w2 * p2;
		float d = w0 * Mathf.Pow(1f - t, 2f) + 2f * w1 * (1f - t) * t + w2 * Mathf.Pow(t, 2f);
		return (a * Mathf.Pow(1f - t, 2f) + a2 * 2f * (1f - t) * t + a3 * Mathf.Pow(t, 2f)) / d;
	}

	// Token: 0x04004292 RID: 17042
	[Header("References")]
	public Transform startPoint;

	// Token: 0x04004293 RID: 17043
	public Transform endPoint;

	// Token: 0x04004294 RID: 17044
	public Transform leadPoint;

	// Token: 0x04004295 RID: 17045
	public Vector3 endPointOffset;

	// Token: 0x04004296 RID: 17046
	[Header("Settings")]
	[Range(2f, 100f)]
	public int linePoints = 10;

	// Token: 0x04004297 RID: 17047
	[Tooltip("Value highly dependent on use case, a metal cable would have high stiffness, a rubber rope would have a low one")]
	public float stiffness = 350f;

	// Token: 0x04004298 RID: 17048
	[Tooltip("0 is no damping, 50 is a lot")]
	public float damping = 15f;

	// Token: 0x04004299 RID: 17049
	[Tooltip("How long is the rope. It will hang more or less from starting point to end point depending on this value")]
	public float ropeLength = 15f;

	// Token: 0x0400429A RID: 17050
	[Tooltip("The Rope width set at start (changing this value during run time will produce no effect)")]
	public float ropeWidth = 0.1f;

	// Token: 0x0400429B RID: 17051
	[Tooltip("Adjust the middle control point weight for the Rational Bezier curve")]
	[Range(1f, 15f)]
	public float midPointWeight = 1f;

	// Token: 0x0400429C RID: 17052
	[Tooltip("Use local positions instead of world positions (relative to this object)")]
	public bool useLocalPositions;

	// Token: 0x0400429D RID: 17053
	[Header("Rendering")]
	public global::FakePhysicsRope.RenderMode renderMode;

	// Token: 0x0400429E RID: 17054
	[Header("Wind")]
	public bool AddFakeWind;

	// Token: 0x0400429F RID: 17055
	public float windFrequency;

	// Token: 0x040042A0 RID: 17056
	public float windAmplitude;

	// Token: 0x02000AA6 RID: 2726
	public enum RenderMode
	{
		// Token: 0x040042A2 RID: 17058
		LineRenderer2D,
		// Token: 0x040042A3 RID: 17059
		TubeRenderer3D,
		// Token: 0x040042A4 RID: 17060
		Both
	}
}
