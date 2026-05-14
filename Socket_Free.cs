using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020005FA RID: 1530
public class Socket_Free : global::Socket_Base
{
	// Token: 0x06003FF3 RID: 16371 RVA: 0x00182AA4 File Offset: 0x00180CA4
	public override bool TestTarget(global::Construction.Target target)
	{
		return target.onTerrain;
	}

	// Token: 0x06003FF4 RID: 16372 RVA: 0x00182AAC File Offset: 0x00180CAC
	public override global::Construction.Placement DoPlacement(global::Construction.Target target)
	{
		Quaternion rotation = Quaternion.identity;
		if (this.snapToTargetProvidedRotations && !target.isHoldingShift && target.entity != null && target.player != null)
		{
			global::IPlacementDirectionProvider placementDirectionProvider = target.entity as global::IPlacementDirectionProvider;
			if (placementDirectionProvider != null)
			{
				List<Vector3> snapForwardDirections = placementDirectionProvider.GetSnapForwardDirections();
				rotation = this.GetTargetSnappedRotation(target.entity.transform, target.player.transform.position, target.position, target.rotation.y, snapForwardDirections);
				goto IL_173;
			}
		}
		if (this.useTargetNormal)
		{
			Vector3 normal = target.normal;
			Vector3 upwards = this.idealPlacementNormal;
			if (this.blendAimAngle || Mathf.Abs(target.normal.y) > 0.98f)
			{
				Vector3 normalized = (target.position - target.ray.origin).normalized;
				float t = Mathf.Abs(Vector3.Dot(normalized, normal));
				upwards = Vector3.Lerp(normalized, this.idealPlacementNormal, t);
			}
			rotation = Quaternion.LookRotation(normal, upwards) * Quaternion.Inverse(this.rotation) * Quaternion.Euler(target.rotation);
		}
		else
		{
			Vector3 normalized2 = (target.position - target.ray.origin).normalized;
			normalized2.y = 0f;
			rotation = Quaternion.LookRotation(normalized2, this.idealPlacementNormal) * Quaternion.Euler(target.rotation);
		}
		IL_173:
		Vector3 vector = target.position;
		vector -= rotation * this.position;
		return new global::Construction.Placement(target)
		{
			rotation = rotation,
			position = vector
		};
	}

	// Token: 0x06003FF5 RID: 16373 RVA: 0x00182C60 File Offset: 0x00180E60
	private Quaternion GetTargetSnappedRotation(Transform targetTransform, Vector3 playerWorldPos, Vector3 placementWorldPos, float yOffsetDegrees, List<Vector3> cachedLocalDirs)
	{
		Vector3 vector = placementWorldPos - playerWorldPos;
		vector = Vector3.ProjectOnPlane(vector, targetTransform.up);
		vector.Normalize();
		Quaternion rhs = Quaternion.LookRotation(this.SnapToBestTargetLocalCardinal(vector, targetTransform, cachedLocalDirs), targetTransform.up);
		return Quaternion.AngleAxis(yOffsetDegrees, targetTransform.up) * rhs;
	}

	// Token: 0x06003FF6 RID: 16374 RVA: 0x00182CB4 File Offset: 0x00180EB4
	private Vector3 SnapToBestTargetLocalCardinal(Vector3 desiredWorldForward, Transform target, List<Vector3> cachedLocalDirs)
	{
		float num = -1f;
		float num2 = 0f;
		Vector3 vector = target.forward;
		for (int i = 0; i < cachedLocalDirs.Count; i++)
		{
			Vector3 vector2 = Vector3.ProjectOnPlane(target.TransformDirection(cachedLocalDirs[i]), target.up);
			if (vector2.sqrMagnitude >= 0.0001f)
			{
				vector2.Normalize();
				float num3 = Vector3.Dot(desiredWorldForward, vector2);
				float num4 = Mathf.Abs(num3);
				if (num4 > num)
				{
					num = num4;
					num2 = num3;
					vector = vector2;
				}
			}
		}
		if (num2 < 0f)
		{
			return -vector;
		}
		return vector;
	}

	// Token: 0x04002C5B RID: 11355
	public Vector3 idealPlacementNormal = Vector3.up;

	// Token: 0x04002C5C RID: 11356
	public bool useTargetNormal = true;

	// Token: 0x04002C5D RID: 11357
	public bool snapToTargetProvidedRotations;

	// Token: 0x04002C5E RID: 11358
	public bool blendAimAngle = true;
}
