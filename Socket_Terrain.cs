using System;
using UnityEngine;

// Token: 0x02000602 RID: 1538
public class Socket_Terrain : global::Socket_Base
{
	// Token: 0x06004015 RID: 16405 RVA: 0x00184874 File Offset: 0x00182A74
	private void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(Vector3.zero, Vector3.forward * 0.2f);
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(Vector3.zero, Vector3.right * 0.1f);
		Gizmos.color = Color.green;
		Gizmos.DrawLine(Vector3.zero, Vector3.up * 0.1f);
		Gizmos.color = new Color(0f, 1f, 0f, 0.2f);
		Gizmos.DrawCube(Vector3.zero, new Vector3(0.1f, 0.1f, this.placementHeight));
		Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
		Gizmos.DrawWireCube(Vector3.zero, new Vector3(0.1f, 0.1f, this.placementHeight));
		Gizmos.DrawIcon(base.transform.position, "light_circle_green.png", false);
	}

	// Token: 0x06004016 RID: 16406 RVA: 0x0018498C File Offset: 0x00182B8C
	public override bool TestTarget(global::Construction.Target target)
	{
		return target.onTerrain;
	}

	// Token: 0x06004017 RID: 16407 RVA: 0x00184994 File Offset: 0x00182B94
	public override global::Construction.Placement DoPlacement(global::Construction.Target target)
	{
		Vector3 eulerAngles = this.rotation.eulerAngles;
		eulerAngles.x = 0f;
		eulerAngles.z = 0f;
		Vector3 direction = target.ray.direction;
		direction.y = 0f;
		direction.Normalize();
		Vector3 upwards = Vector3.up;
		if (this.alignToNormal)
		{
			upwards = target.normal;
		}
		Quaternion rotation = Quaternion.LookRotation(direction, upwards) * Quaternion.Euler(0f, eulerAngles.y, 0f) * Quaternion.Euler(target.rotation);
		Vector3 vector = target.position;
		vector -= rotation * this.position;
		return new global::Construction.Placement(target)
		{
			rotation = rotation,
			position = vector
		};
	}

	// Token: 0x04002C83 RID: 11395
	public float placementHeight;

	// Token: 0x04002C84 RID: 11396
	public bool alignToNormal;
}
