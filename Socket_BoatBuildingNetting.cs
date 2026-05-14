using System;
using UnityEngine;

// Token: 0x020005F8 RID: 1528
public class Socket_BoatBuildingNetting : global::Socket_Base
{
	// Token: 0x06003FEE RID: 16366 RVA: 0x001828AC File Offset: 0x00180AAC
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

	// Token: 0x06003FEF RID: 16367 RVA: 0x001829C4 File Offset: 0x00180BC4
	public override bool TestTarget(global::Construction.Target target)
	{
		return target.onTerrain;
	}

	// Token: 0x06003FF0 RID: 16368 RVA: 0x001829CC File Offset: 0x00180BCC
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

	// Token: 0x04002C59 RID: 11353
	public float placementHeight;

	// Token: 0x04002C5A RID: 11354
	public bool alignToNormal;
}
