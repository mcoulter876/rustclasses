using System;
using UnityEngine;

// Token: 0x02000601 RID: 1537
public class Socket_Specific_Female : global::Socket_Base
{
	// Token: 0x06004010 RID: 16400 RVA: 0x00184768 File Offset: 0x00182968
	private void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(Vector3.zero, Vector3.forward * 0.2f);
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(Vector3.zero, Vector3.right * 0.1f);
		Gizmos.color = Color.green;
		Gizmos.DrawLine(Vector3.zero, Vector3.up * 0.1f);
		Gizmos.DrawIcon(base.transform.position, "light_circle_green.png", false);
	}

	// Token: 0x06004011 RID: 16401 RVA: 0x00184804 File Offset: 0x00182A04
	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.DrawWireCube(this.selectCenter, this.selectSize);
	}

	// Token: 0x06004012 RID: 16402 RVA: 0x00184828 File Offset: 0x00182A28
	public bool CanAccept(global::Socket_Specific socket)
	{
		foreach (string b in this.allowedMaleSockets)
		{
			if (socket.targetSocketName == b)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004013 RID: 16403 RVA: 0x00184860 File Offset: 0x00182A60
	public override global::Construction.Placement DoPlacement(global::Construction.Target target)
	{
		return base.DoPlacement(target);
	}

	// Token: 0x04002C7E RID: 11390
	public int rotationDegrees;

	// Token: 0x04002C7F RID: 11391
	public int rotationOffset;

	// Token: 0x04002C80 RID: 11392
	public string[] allowedMaleSockets;

	// Token: 0x04002C81 RID: 11393
	public bool parentToBone;

	// Token: 0x04002C82 RID: 11394
	public string boneName;
}
