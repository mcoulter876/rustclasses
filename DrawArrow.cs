using System;
using UnityEngine;

// Token: 0x020006BF RID: 1727
public class DrawArrow : MonoBehaviour
{
	// Token: 0x06004285 RID: 17029 RVA: 0x0019109C File Offset: 0x0018F29C
	private void OnDrawGizmos()
	{
		Vector3 forward = base.transform.forward;
		Vector3 up = Camera.current.transform.up;
		Vector3 position = base.transform.position;
		Vector3 vector = base.transform.position + forward * this.length;
		Gizmos.color = this.color;
		Gizmos.DrawLine(position, vector);
		Gizmos.DrawLine(vector, vector + up * this.arrowLength - forward * this.arrowLength);
		Gizmos.DrawLine(vector, vector - up * this.arrowLength - forward * this.arrowLength);
		Gizmos.DrawLine(vector + up * this.arrowLength - forward * this.arrowLength, vector - up * this.arrowLength - forward * this.arrowLength);
	}

	// Token: 0x04002F8A RID: 12170
	public Color color = new Color(1f, 1f, 1f, 1f);

	// Token: 0x04002F8B RID: 12171
	public float length = 0.2f;

	// Token: 0x04002F8C RID: 12172
	public float arrowLength = 0.02f;
}
