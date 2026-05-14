using System;
using UnityEngine;

// Token: 0x020006D6 RID: 1750
public class TriangleIdentifier : MonoBehaviour
{
	// Token: 0x060042ED RID: 17133 RVA: 0x00192D70 File Offset: 0x00190F70
	private void OnDrawGizmosSelected()
	{
		MeshFilter component = base.GetComponent<MeshFilter>();
		if (component == null || component.sharedMesh == null)
		{
			return;
		}
		int[] triangles = component.sharedMesh.GetTriangles(this.SubmeshID);
		if (this.TriangleID < 0 || this.TriangleID * 3 > triangles.Length)
		{
			return;
		}
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Vector3 a = component.sharedMesh.vertices[this.TriangleID * 3];
		Vector3 b = component.sharedMesh.vertices[this.TriangleID * 3 + 1];
		Vector3 b2 = component.sharedMesh.vertices[this.TriangleID * 3 + 2];
		Vector3 a2 = component.sharedMesh.normals[this.TriangleID * 3];
		Vector3 b3 = component.sharedMesh.normals[this.TriangleID * 3 + 1];
		Vector3 b4 = component.sharedMesh.normals[this.TriangleID * 3 + 2];
		Vector3 vector = (a + b + b2) / 3f;
		Vector3 a3 = (a2 + b3 + b4) / 3f;
		Gizmos.DrawLine(vector, vector + a3 * this.LineLength);
	}

	// Token: 0x04002FDA RID: 12250
	public int TriangleID;

	// Token: 0x04002FDB RID: 12251
	public int SubmeshID;

	// Token: 0x04002FDC RID: 12252
	public float LineLength = 1.5f;
}
