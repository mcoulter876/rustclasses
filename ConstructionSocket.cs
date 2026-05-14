using System;
using UnityEngine;

// Token: 0x020005BE RID: 1470
public class ConstructionSocket : global::Socket_Base
{
	// Token: 0x06003F28 RID: 16168 RVA: 0x0017ED3C File Offset: 0x0017CF3C
	private void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(Vector3.zero, Vector3.forward * 0.6f);
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(Vector3.zero, Vector3.right * 0.1f);
		Gizmos.color = Color.green;
		Gizmos.DrawLine(Vector3.zero, Vector3.up * 0.1f);
		Gizmos.DrawIcon(base.transform.position, "light_circle_green.png", false);
	}

	// Token: 0x06003F29 RID: 16169 RVA: 0x0017EDD8 File Offset: 0x0017CFD8
	private void OnDrawGizmosSelected()
	{
		if (this.female)
		{
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.DrawWireCube(this.selectCenter, this.selectSize);
		}
	}

	// Token: 0x06003F2A RID: 16170 RVA: 0x0017EE04 File Offset: 0x0017D004
	public override bool TestTarget(global::Construction.Target target)
	{
		return base.TestTarget(target) && this.IsCompatible(target.socket);
	}

	// Token: 0x06003F2B RID: 16171 RVA: 0x0017EE20 File Offset: 0x0017D020
	public override bool IsCompatible(global::Socket_Base socket)
	{
		if (!base.IsCompatible(socket))
		{
			return false;
		}
		global::ConstructionSocket constructionSocket = socket as global::ConstructionSocket;
		return !(constructionSocket == null) && constructionSocket.socketType != global::ConstructionSocket.Type.None && this.socketType != global::ConstructionSocket.Type.None && constructionSocket.socketType == this.socketType && constructionSocket.blockType == this.blockType;
	}

	// Token: 0x06003F2C RID: 16172 RVA: 0x0017EE80 File Offset: 0x0017D080
	public override bool CanConnect(Vector3 position, Quaternion rotation, global::Socket_Base socket, Vector3 socketPosition, Quaternion socketRotation)
	{
		if (!base.CanConnect(position, rotation, socket, socketPosition, socketRotation))
		{
			return false;
		}
		Matrix4x4 matrix4x = Matrix4x4.TRS(position, rotation, Vector3.one);
		Matrix4x4 matrix4x2 = Matrix4x4.TRS(socketPosition, socketRotation, Vector3.one);
		Vector3 a = matrix4x.MultiplyPoint3x4(this.worldPosition);
		Vector3 b = matrix4x2.MultiplyPoint3x4(socket.worldPosition);
		if (Vector3.Distance(a, b) > 0.02f)
		{
			return false;
		}
		Vector3 vector = matrix4x.MultiplyVector(this.worldRotation * Vector3.forward);
		Vector3 vector2 = matrix4x2.MultiplyVector(socket.worldRotation * Vector3.forward);
		float num = Vector3.Angle(vector, vector2);
		if (this.male && this.female)
		{
			num = Mathf.Min(num, Vector3.Angle(-vector, vector2));
		}
		if (socket.male && socket.female)
		{
			num = Mathf.Min(num, Vector3.Angle(vector, -vector2));
		}
		return num <= 2f;
	}

	// Token: 0x06003F2D RID: 16173 RVA: 0x0017EF78 File Offset: 0x0017D178
	public bool TestRestrictedAngles(Vector3 suggestedPos, Quaternion suggestedAng, global::Construction.Target target)
	{
		if (this.restrictPlacementAngle)
		{
			Quaternion rotation = Quaternion.Euler(0f, this.faceAngle, 0f) * suggestedAng;
			float num = target.ray.direction.XZ3D().DotDegrees(rotation * Vector3.forward);
			if (num > this.angleAllowed * 0.5f)
			{
				return false;
			}
			if (num < this.angleAllowed * -0.5f)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003F2E RID: 16174 RVA: 0x0017EFF0 File Offset: 0x0017D1F0
	public override global::Construction.Placement DoPlacement(global::Construction.Target target)
	{
		if (!target.entity || !target.entity.transform)
		{
			return default(global::Construction.Placement);
		}
		if (!this.CanConnectToEntity(target))
		{
			return default(global::Construction.Placement);
		}
		global::ConstructionSocket constructionSocket = target.socket as global::ConstructionSocket;
		Vector3 worldPosition = target.GetWorldPosition();
		Quaternion worldRotation = target.GetWorldRotation(true);
		if (constructionSocket != null && !this.IsCompatible(constructionSocket))
		{
			return default(global::Construction.Placement);
		}
		if (this.wantsInside)
		{
			Vector3 pos = target.entity.transform.position + this.localPosition + target.entity.transform.right * 0.2f;
			if (this.IsOutside(pos, target.entity.transform))
			{
				global::Construction.lastPlacementError = global::ConstructionErrors.WantsInside;
				return default(global::Construction.Placement);
			}
		}
		if (this.rotationDegrees > 0 && (constructionSocket == null || !constructionSocket.restrictPlacementRotation))
		{
			global::Construction.Placement result = new global::Construction.Placement(target);
			float num = float.MaxValue;
			float num2 = 0f;
			for (int i = 0; i < 360; i += this.rotationDegrees)
			{
				Quaternion lhs = Quaternion.Euler(0f, (float)(this.rotationOffset + i), 0f);
				Vector3 direction = target.ray.direction;
				Vector3 to = lhs * worldRotation * Vector3.up;
				float num3 = Vector3.Angle(direction, to);
				if (num3 < num)
				{
					num = num3;
					num2 = (float)i;
				}
			}
			for (int j = 0; j < 360; j += this.rotationDegrees)
			{
				Quaternion rhs = worldRotation * Quaternion.Inverse(this.rotation);
				Quaternion lhs2 = Quaternion.Euler(target.rotation);
				Quaternion rhs2 = Quaternion.Euler(0f, (float)(this.rotationOffset + j) + num2, 0f);
				Quaternion rotation = lhs2 * rhs2 * rhs;
				Vector3 b = rotation * this.position;
				result.position = worldPosition - b;
				result.rotation = rotation;
				if (this.CheckSocketMods(ref result))
				{
					return result;
				}
			}
		}
		global::Construction.Placement result2 = new global::Construction.Placement(target);
		Quaternion quaternion = worldRotation * Quaternion.Inverse(this.rotation);
		if (this.ShouldInheritFemaleSocketRotation(this.socketType))
		{
			Quaternion rhs3 = Quaternion.Euler(target.rotation);
			quaternion *= rhs3;
		}
		Vector3 b2 = quaternion * this.position;
		result2.position = worldPosition - b2;
		result2.rotation = quaternion;
		if (!this.TestRestrictedAngles(worldPosition, worldRotation, target))
		{
			return default(global::Construction.Placement);
		}
		return result2;
	}

	// Token: 0x06003F2F RID: 16175 RVA: 0x0017F2A0 File Offset: 0x0017D4A0
	protected virtual bool CanConnectToEntity(global::Construction.Target target)
	{
		return true;
	}

	// Token: 0x06003F30 RID: 16176 RVA: 0x0017F2A4 File Offset: 0x0017D4A4
	private bool ShouldInheritFemaleSocketRotation(global::ConstructionSocket.Type type)
	{
		return type == global::ConstructionSocket.Type.WallFrame || type == global::ConstructionSocket.Type.Doorway || type == global::ConstructionSocket.Type.FloorFrameTriangle || type == global::ConstructionSocket.Type.FloorFrame || type == global::ConstructionSocket.Type.Window || type == global::ConstructionSocket.Type.Shutters;
	}

	// Token: 0x06003F31 RID: 16177 RVA: 0x0017F2C8 File Offset: 0x0017D4C8
	public bool IsOutside(Vector3 pos, Transform tr)
	{
		float num = 5f;
		for (int i = 0; i < global::ConstructionSocket.outsideLookupDirs.Length; i++)
		{
			Vector3 a = tr.TransformDirection(global::ConstructionSocket.outsideLookupDirs[i]);
			Vector3 origin = pos + a * num;
			if (!Physics.Raycast(new Ray(origin, -a), num - 0.5f, 2097152))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04002B75 RID: 11125
	public global::ConstructionSocket.Type socketType;

	// Token: 0x04002B76 RID: 11126
	public global::ConstructionSocket.BlockType blockType;

	// Token: 0x04002B77 RID: 11127
	public int rotationDegrees;

	// Token: 0x04002B78 RID: 11128
	public int rotationOffset;

	// Token: 0x04002B79 RID: 11129
	public bool restrictPlacementRotation;

	// Token: 0x04002B7A RID: 11130
	public bool restrictPlacementAngle;

	// Token: 0x04002B7B RID: 11131
	public float faceAngle;

	// Token: 0x04002B7C RID: 11132
	public float angleAllowed = 150f;

	// Token: 0x04002B7D RID: 11133
	public bool wantsInside;

	// Token: 0x04002B7E RID: 11134
	[Range(0f, 1f)]
	public float support = 1f;

	// Token: 0x04002B7F RID: 11135
	private static readonly Vector3[] outsideLookupDirs = new Vector3[]
	{
		new Vector3(0f, 1f, 0f).normalized,
		new Vector3(1f, 0f, 0f).normalized,
		new Vector3(0f, 0f, 1f).normalized,
		new Vector3(0f, 0f, -1f).normalized
	};

	// Token: 0x020005BF RID: 1471
	public enum Type
	{
		// Token: 0x04002B81 RID: 11137
		None,
		// Token: 0x04002B82 RID: 11138
		Foundation,
		// Token: 0x04002B83 RID: 11139
		Floor,
		// Token: 0x04002B84 RID: 11140
		Misc,
		// Token: 0x04002B85 RID: 11141
		Doorway,
		// Token: 0x04002B86 RID: 11142
		Wall,
		// Token: 0x04002B87 RID: 11143
		Block,
		// Token: 0x04002B88 RID: 11144
		Ramp,
		// Token: 0x04002B89 RID: 11145
		StairsTriangle,
		// Token: 0x04002B8A RID: 11146
		Stairs,
		// Token: 0x04002B8B RID: 11147
		FloorFrameTriangle,
		// Token: 0x04002B8C RID: 11148
		Window,
		// Token: 0x04002B8D RID: 11149
		Shutters,
		// Token: 0x04002B8E RID: 11150
		WallFrame,
		// Token: 0x04002B8F RID: 11151
		FloorFrame,
		// Token: 0x04002B90 RID: 11152
		WindowDressing,
		// Token: 0x04002B91 RID: 11153
		DoorDressing,
		// Token: 0x04002B92 RID: 11154
		Elevator,
		// Token: 0x04002B93 RID: 11155
		DoubleDoorDressing
	}

	// Token: 0x020005C0 RID: 1472
	public enum BlockType
	{
		// Token: 0x04002B95 RID: 11157
		Building,
		// Token: 0x04002B96 RID: 11158
		Boat
	}
}
