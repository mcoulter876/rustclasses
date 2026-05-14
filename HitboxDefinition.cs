using System;
using UnityEngine;

// Token: 0x020006A9 RID: 1705
public class HitboxDefinition : MonoBehaviour
{
	// Token: 0x170004BF RID: 1215
	// (get) Token: 0x060041D5 RID: 16853 RVA: 0x0018D23C File Offset: 0x0018B43C
	// (set) Token: 0x060041D6 RID: 16854 RVA: 0x0018D244 File Offset: 0x0018B444
	public Vector3 Scale
	{
		get
		{
			return this.scale;
		}
		set
		{
			this.scale = new Vector3(Mathf.Abs(value.x), Mathf.Abs(value.y), Mathf.Abs(value.z));
		}
	}

	// Token: 0x170004C0 RID: 1216
	// (get) Token: 0x060041D7 RID: 16855 RVA: 0x0018D274 File Offset: 0x0018B474
	public Matrix4x4 LocalMatrix
	{
		get
		{
			return Matrix4x4.TRS(this.center, Quaternion.Euler(this.rotation), this.scale);
		}
	}

	// Token: 0x060041D8 RID: 16856 RVA: 0x0018D294 File Offset: 0x0018B494
	private void OnValidate()
	{
		this.Scale = this.Scale;
	}

	// Token: 0x060041D9 RID: 16857 RVA: 0x0018D2A4 File Offset: 0x0018B4A4
	protected virtual void OnDrawGizmosSelected()
	{
		global::HitboxDefinition.Type type = this.type;
		if (type == global::HitboxDefinition.Type.BOX)
		{
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.matrix *= Matrix4x4.TRS(this.center, Quaternion.Euler(this.rotation), this.scale);
			Gizmos.color = new Color(0f, 1f, 0f, 0.2f);
			Gizmos.DrawCube(Vector3.zero, Vector3.one);
			Gizmos.color = Color.green;
			Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
			Gizmos.color = Color.white;
			Gizmos.matrix = Matrix4x4.identity;
			return;
		}
		if (type != global::HitboxDefinition.Type.CAPSULE)
		{
			return;
		}
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.matrix *= Matrix4x4.TRS(this.center, Quaternion.Euler(this.rotation), Vector3.one);
		Gizmos.color = Color.green;
		global::GizmosUtil.DrawWireCapsuleY(Vector3.zero, this.scale.x, this.scale.y);
		Gizmos.color = Color.white;
		Gizmos.matrix = Matrix4x4.identity;
	}

	// Token: 0x060041DA RID: 16858 RVA: 0x0018D3D4 File Offset: 0x0018B5D4
	protected virtual void OnDrawGizmos()
	{
		global::HitboxDefinition.Type type = this.type;
		if (type == global::HitboxDefinition.Type.BOX)
		{
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.matrix *= Matrix4x4.TRS(this.center, Quaternion.Euler(this.rotation), this.scale);
			Gizmos.color = Color.black;
			Gizmos.DrawSphere(Vector3.zero, 0.005f);
			Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
			Gizmos.color = new Color(1f, 0f, 0f, 0.2f);
			Gizmos.DrawCube(Vector3.zero, Vector3.one);
			Gizmos.color = Color.white;
			Gizmos.matrix = Matrix4x4.identity;
			return;
		}
		if (type != global::HitboxDefinition.Type.CAPSULE)
		{
			return;
		}
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.matrix *= Matrix4x4.TRS(this.center, Quaternion.Euler(this.rotation), Vector3.one);
		Gizmos.color = Color.black;
		Gizmos.DrawSphere(Vector3.zero, 0.005f);
		global::GizmosUtil.DrawWireCapsuleY(Vector3.zero, this.scale.x, this.scale.y);
		Gizmos.color = Color.white;
		Gizmos.matrix = Matrix4x4.identity;
	}

	// Token: 0x04002F09 RID: 12041
	public Vector3 center;

	// Token: 0x04002F0A RID: 12042
	public Vector3 rotation;

	// Token: 0x04002F0B RID: 12043
	public global::HitboxDefinition.Type type;

	// Token: 0x04002F0C RID: 12044
	public int priority;

	// Token: 0x04002F0D RID: 12045
	public PhysicMaterial physicMaterial;

	// Token: 0x04002F0E RID: 12046
	[SerializeField]
	private Vector3 scale = Vector3.one;

	// Token: 0x020006AA RID: 1706
	public enum Type
	{
		// Token: 0x04002F10 RID: 12048
		BOX,
		// Token: 0x04002F11 RID: 12049
		CAPSULE
	}
}
