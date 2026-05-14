using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02001661 RID: 5729
	public static class FEngineering
	{
		// Token: 0x0600804E RID: 32846 RVA: 0x002D45D4 File Offset: 0x002D27D4
		public static bool VIsZero(this Vector3 vec)
		{
			return vec.sqrMagnitude == 0f;
		}

		// Token: 0x0600804F RID: 32847 RVA: 0x002D45E8 File Offset: 0x002D27E8
		public static bool VIsSame(this Vector3 vec1, Vector3 vec2)
		{
			return vec1.x == vec2.x && vec1.y == vec2.y && vec1.z == vec2.z;
		}

		// Token: 0x06008050 RID: 32848 RVA: 0x002D461C File Offset: 0x002D281C
		public static Vector3 TransformVector(this Quaternion parentRot, Vector3 parentLossyScale, Vector3 childLocalPos)
		{
			return parentRot * Vector3.Scale(childLocalPos, parentLossyScale);
		}

		// Token: 0x06008051 RID: 32849 RVA: 0x002D462C File Offset: 0x002D282C
		public static Vector3 TransformInDirection(this Quaternion childRotation, Vector3 parentLossyScale, Vector3 childLocalPos)
		{
			return childRotation * Vector3.Scale(childLocalPos, new Vector3((float)((parentLossyScale.x > 0f) ? 1 : -1), (float)((parentLossyScale.y > 0f) ? 1 : -1), (float)((parentLossyScale.y > 0f) ? 1 : -1)));
		}

		// Token: 0x06008052 RID: 32850 RVA: 0x002D4680 File Offset: 0x002D2880
		public static Vector3 InverseTransformVector(this Quaternion tRotation, Vector3 tLossyScale, Vector3 worldPos)
		{
			worldPos = Quaternion.Inverse(tRotation) * worldPos;
			return new Vector3(worldPos.x / tLossyScale.x, worldPos.y / tLossyScale.y, worldPos.z / tLossyScale.z);
		}

		// Token: 0x06008053 RID: 32851 RVA: 0x002D46BC File Offset: 0x002D28BC
		public static Vector3 VAxis2DLimit(this Transform parent, Vector3 parentPos, Vector3 childPos, int axis = 3)
		{
			if (axis == 3)
			{
				FEngineering.axis2DProjection.SetNormalAndPosition(parent.forward, parentPos);
			}
			else if (axis == 2)
			{
				FEngineering.axis2DProjection.SetNormalAndPosition(parent.up, parentPos);
			}
			else
			{
				FEngineering.axis2DProjection.SetNormalAndPosition(parent.right, parentPos);
			}
			return FEngineering.axis2DProjection.normal * FEngineering.axis2DProjection.GetDistanceToPoint(childPos);
		}

		// Token: 0x06008054 RID: 32852 RVA: 0x002D4724 File Offset: 0x002D2924
		public static Quaternion QToLocal(this Quaternion parentRotation, Quaternion worldRotation)
		{
			return Quaternion.Inverse(parentRotation) * worldRotation;
		}

		// Token: 0x06008055 RID: 32853 RVA: 0x002D4734 File Offset: 0x002D2934
		public static Quaternion QToWorld(this Quaternion parentRotation, Quaternion localRotation)
		{
			return parentRotation * localRotation;
		}

		// Token: 0x06008056 RID: 32854 RVA: 0x002D4740 File Offset: 0x002D2940
		public static Quaternion QRotateChild(this Quaternion offset, Quaternion parentRot, Quaternion childLocalRot)
		{
			return offset * parentRot * childLocalRot;
		}

		// Token: 0x06008057 RID: 32855 RVA: 0x002D4750 File Offset: 0x002D2950
		public static Quaternion ClampRotation(this Vector3 current, Vector3 bounds)
		{
			FEngineering.WrapVector(current);
			if (current.x < -bounds.x)
			{
				current.x = -bounds.x;
			}
			else if (current.x > bounds.x)
			{
				current.x = bounds.x;
			}
			if (current.y < -bounds.y)
			{
				current.y = -bounds.y;
			}
			else if (current.y > bounds.y)
			{
				current.y = bounds.y;
			}
			if (current.z < -bounds.z)
			{
				current.z = -bounds.z;
			}
			else if (current.z > bounds.z)
			{
				current.z = bounds.z;
			}
			return Quaternion.Euler(current);
		}

		// Token: 0x06008058 RID: 32856 RVA: 0x002D4818 File Offset: 0x002D2A18
		public static Vector3 QToAngularVelocity(this Quaternion deltaRotation, bool fix = false)
		{
			return deltaRotation.QToAngularVelocity(fix ? (1f / Time.fixedDeltaTime) : 1f);
		}

		// Token: 0x06008059 RID: 32857 RVA: 0x002D4838 File Offset: 0x002D2A38
		public static Vector3 QToAngularVelocity(this Quaternion deltaRotation, float multiplyAngle)
		{
			float num;
			Vector3 vector;
			deltaRotation.ToAngleAxis(out num, out vector);
			if (num == 0f)
			{
				return Vector3.zero;
			}
			num = Mathf.DeltaAngle(0f, num);
			vector *= num * 0.017453292f * multiplyAngle;
			if (float.IsNaN(vector.x))
			{
				return Vector3.zero;
			}
			if (float.IsNaN(vector.y))
			{
				return Vector3.zero;
			}
			if (float.IsNaN(vector.z))
			{
				return Vector3.zero;
			}
			return vector;
		}

		// Token: 0x0600805A RID: 32858 RVA: 0x002D48B8 File Offset: 0x002D2AB8
		public static Vector3 QToAngularVelocity(this Quaternion currentRotation, Quaternion targetRotation, bool fix = false)
		{
			return (targetRotation * Quaternion.Inverse(currentRotation)).QToAngularVelocity(fix);
		}

		// Token: 0x0600805B RID: 32859 RVA: 0x002D48CC File Offset: 0x002D2ACC
		public static Vector3 QToAngularVelocity(this Quaternion currentRotation, Quaternion targetRotation, float multiply)
		{
			return (targetRotation * Quaternion.Inverse(currentRotation)).QToAngularVelocity(multiply);
		}

		// Token: 0x0600805C RID: 32860 RVA: 0x002D48E0 File Offset: 0x002D2AE0
		public static bool QIsZero(this Quaternion rot)
		{
			return rot.x == 0f && rot.y == 0f && rot.z == 0f;
		}

		// Token: 0x0600805D RID: 32861 RVA: 0x002D4910 File Offset: 0x002D2B10
		public static bool QIsSame(this Quaternion rot1, Quaternion rot2)
		{
			return rot1.x == rot2.x && rot1.y == rot2.y && rot1.z == rot2.z && rot1.w == rot2.w;
		}

		// Token: 0x0600805E RID: 32862 RVA: 0x002D4960 File Offset: 0x002D2B60
		public static float WrapAngle(float angle)
		{
			angle %= 360f;
			if (angle > 180f)
			{
				return angle - 360f;
			}
			return angle;
		}

		// Token: 0x0600805F RID: 32863 RVA: 0x002D497C File Offset: 0x002D2B7C
		public static Vector3 WrapVector(Vector3 angles)
		{
			return new Vector3(FEngineering.WrapAngle(angles.x), FEngineering.WrapAngle(angles.y), FEngineering.WrapAngle(angles.z));
		}

		// Token: 0x06008060 RID: 32864 RVA: 0x002D49A4 File Offset: 0x002D2BA4
		public static float UnwrapAngle(float angle)
		{
			if (angle >= 0f)
			{
				return angle;
			}
			angle = -angle % 360f;
			return 360f - angle;
		}

		// Token: 0x06008061 RID: 32865 RVA: 0x002D49C4 File Offset: 0x002D2BC4
		public static Vector3 UnwrapVector(Vector3 angles)
		{
			return new Vector3(FEngineering.UnwrapAngle(angles.x), FEngineering.UnwrapAngle(angles.y), FEngineering.UnwrapAngle(angles.z));
		}

		// Token: 0x06008062 RID: 32866 RVA: 0x002D49EC File Offset: 0x002D2BEC
		public static Quaternion SmoothDampRotation(this Quaternion current, Quaternion target, ref Quaternion velocityRef, float duration, float delta)
		{
			return current.SmoothDampRotation(target, ref velocityRef, duration, float.PositiveInfinity, delta);
		}

		// Token: 0x06008063 RID: 32867 RVA: 0x002D4A00 File Offset: 0x002D2C00
		public static Quaternion SmoothDampRotation(this Quaternion current, Quaternion target, ref Quaternion velocityRef, float duration, float maxSpeed, float delta)
		{
			float num = (Quaternion.Dot(current, target) > 0f) ? 1f : -1f;
			target.x *= num;
			target.y *= num;
			target.z *= num;
			target.w *= num;
			Vector4 normalized = new Vector4(Mathf.SmoothDamp(current.x, target.x, ref velocityRef.x, duration, maxSpeed, delta), Mathf.SmoothDamp(current.y, target.y, ref velocityRef.y, duration, maxSpeed, delta), Mathf.SmoothDamp(current.z, target.z, ref velocityRef.z, duration, maxSpeed, delta), Mathf.SmoothDamp(current.w, target.w, ref velocityRef.w, duration, maxSpeed, delta)).normalized;
			Vector4 vector = Vector4.Project(new Vector4(velocityRef.x, velocityRef.y, velocityRef.z, velocityRef.w), normalized);
			velocityRef.x -= vector.x;
			velocityRef.y -= vector.y;
			velocityRef.z -= vector.z;
			velocityRef.w -= vector.w;
			return new Quaternion(normalized.x, normalized.y, normalized.z, normalized.w);
		}

		// Token: 0x06008064 RID: 32868 RVA: 0x002D4B58 File Offset: 0x002D2D58
		public static float PerlinNoise3D(float x, float y, float z)
		{
			y += 1f;
			z += 2f;
			float num = Mathf.Sin(3.1415927f * Mathf.PerlinNoise(x, y));
			float num2 = Mathf.Sin(3.1415927f * Mathf.PerlinNoise(x, z));
			float num3 = Mathf.Sin(3.1415927f * Mathf.PerlinNoise(y, z));
			float num4 = Mathf.Sin(3.1415927f * Mathf.PerlinNoise(y, x));
			float num5 = Mathf.Sin(3.1415927f * Mathf.PerlinNoise(z, x));
			float num6 = Mathf.Sin(3.1415927f * Mathf.PerlinNoise(z, y));
			return num * num2 * num3 * num4 * num5 * num6;
		}

		// Token: 0x06008065 RID: 32869 RVA: 0x002D4BF4 File Offset: 0x002D2DF4
		public static float PerlinNoise3D(Vector3 pos)
		{
			return FEngineering.PerlinNoise3D(pos.x, pos.y, pos.z);
		}

		// Token: 0x06008066 RID: 32870 RVA: 0x002D4C10 File Offset: 0x002D2E10
		public static bool SameDirection(this float a, float b)
		{
			return (a > 0f && b > 0f) || (a < 0f && b < 0f);
		}

		// Token: 0x06008067 RID: 32871 RVA: 0x002D4C38 File Offset: 0x002D2E38
		public static float PointDisperse01(int index, int baseV = 2)
		{
			float num = 0f;
			float num2 = 1f / (float)baseV;
			int i = index;
			while (i > 0)
			{
				num += num2 * (float)(i % baseV);
				i = Mathf.FloorToInt((float)(i / baseV));
				num2 /= (float)baseV;
			}
			return num;
		}

		// Token: 0x06008068 RID: 32872 RVA: 0x002D4C78 File Offset: 0x002D2E78
		public static float PointDisperse(int index, int baseV = 2)
		{
			float num = 0f;
			float num2 = 1f / (float)baseV;
			int i = index;
			while (i > 0)
			{
				num += num2 * (float)(i % baseV);
				i = Mathf.FloorToInt((float)(i / baseV));
				num2 /= (float)baseV;
			}
			return num - 0.5f;
		}

		// Token: 0x06008069 RID: 32873 RVA: 0x002D4CBC File Offset: 0x002D2EBC
		public static float GetScaler(this Transform transform)
		{
			float result;
			if (transform.lossyScale.x > transform.lossyScale.y)
			{
				if (transform.lossyScale.y > transform.lossyScale.z)
				{
					result = transform.lossyScale.y;
				}
				else
				{
					result = transform.lossyScale.z;
				}
			}
			else
			{
				result = transform.lossyScale.x;
			}
			return result;
		}

		// Token: 0x0600806A RID: 32874 RVA: 0x002D4D24 File Offset: 0x002D2F24
		public static Vector3 PosFromMatrix(this Matrix4x4 m)
		{
			return m.GetColumn(3);
		}

		// Token: 0x0600806B RID: 32875 RVA: 0x002D4D34 File Offset: 0x002D2F34
		public static Quaternion RotFromMatrix(this Matrix4x4 m)
		{
			return Quaternion.LookRotation(m.GetColumn(2), m.GetColumn(1));
		}

		// Token: 0x0600806C RID: 32876 RVA: 0x002D4D58 File Offset: 0x002D2F58
		public static Vector3 ScaleFromMatrix(this Matrix4x4 m)
		{
			return new Vector3(m.GetColumn(0).magnitude, m.GetColumn(1).magnitude, m.GetColumn(2).magnitude);
		}

		// Token: 0x0600806D RID: 32877 RVA: 0x002D4D9C File Offset: 0x002D2F9C
		public static Bounds TransformBounding(Bounds b, Transform by)
		{
			return FEngineering.TransformBounding(b, by.localToWorldMatrix);
		}

		// Token: 0x0600806E RID: 32878 RVA: 0x002D4DAC File Offset: 0x002D2FAC
		public static Bounds TransformBounding(Bounds b, Matrix4x4 mx)
		{
			Vector3 vector = mx.MultiplyPoint(b.min);
			Vector3 point = mx.MultiplyPoint(b.max);
			Vector3 point2 = mx.MultiplyPoint(new Vector3(b.max.x, b.center.y, b.min.z));
			Vector3 point3 = mx.MultiplyPoint(new Vector3(b.min.x, b.center.y, b.max.z));
			b = new Bounds(vector, Vector3.zero);
			b.Encapsulate(vector);
			b.Encapsulate(point);
			b.Encapsulate(point2);
			b.Encapsulate(point3);
			return b;
		}

		// Token: 0x0600806F RID: 32879 RVA: 0x002D4E68 File Offset: 0x002D3068
		public static Bounds RotateBoundsByMatrix(this Bounds b, Quaternion rotation)
		{
			if (rotation.QIsZero())
			{
				return b;
			}
			Matrix4x4 matrix4x = Matrix4x4.Rotate(rotation);
			Bounds result = default(Bounds);
			Vector3 point = matrix4x.MultiplyPoint(new Vector3(b.max.x, b.min.y, b.max.z));
			Vector3 point2 = matrix4x.MultiplyPoint(new Vector3(b.max.x, b.min.y, b.min.z));
			Vector3 point3 = matrix4x.MultiplyPoint(new Vector3(b.min.x, b.min.y, b.min.z));
			Vector3 point4 = matrix4x.MultiplyPoint(new Vector3(b.min.x, b.min.y, b.max.z));
			result.Encapsulate(point);
			result.Encapsulate(point2);
			result.Encapsulate(point3);
			result.Encapsulate(point4);
			Vector3 point5 = matrix4x.MultiplyPoint(new Vector3(b.max.x, b.max.y, b.max.z));
			Vector3 point6 = matrix4x.MultiplyPoint(new Vector3(b.max.x, b.max.y, b.min.z));
			Vector3 point7 = matrix4x.MultiplyPoint(new Vector3(b.min.x, b.max.y, b.min.z));
			Vector3 point8 = matrix4x.MultiplyPoint(new Vector3(b.min.x, b.max.y, b.max.z));
			result.Encapsulate(point5);
			result.Encapsulate(point6);
			result.Encapsulate(point7);
			result.Encapsulate(point8);
			return result;
		}

		// Token: 0x06008070 RID: 32880 RVA: 0x002D5064 File Offset: 0x002D3264
		public static Bounds RotateLocalBounds(this Bounds b, Quaternion rotation)
		{
			float num = Quaternion.Angle(rotation, Quaternion.identity);
			if (num > 45f && num < 135f)
			{
				b.size = new Vector3(b.size.z, b.size.y, b.size.x);
			}
			if (num < 315f && num > 225f)
			{
				b.size = new Vector3(b.size.z, b.size.y, b.size.x);
			}
			return b;
		}

		// Token: 0x06008071 RID: 32881 RVA: 0x002D5100 File Offset: 0x002D3300
		public static int[] GetLayermaskValues(int mask, int optionsCount)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < optionsCount; i++)
			{
				int num = 1 << i;
				if ((mask & num) != 0)
				{
					list.Add(i);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06008072 RID: 32882 RVA: 0x002D5138 File Offset: 0x002D3338
		public static LayerMask GetLayerMaskUsingPhysicsProjectSettingsMatrix(int maskForLayer)
		{
			LayerMask layerMask = 0;
			for (int i = 0; i < 32; i++)
			{
				if (!Physics.GetIgnoreLayerCollision(maskForLayer, i))
				{
					layerMask |= 1 << i;
				}
			}
			return layerMask;
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06008073 RID: 32883 RVA: 0x002D5178 File Offset: 0x002D3378
		public static PhysicMaterial PMSliding
		{
			get
			{
				if (FEngineering._slidingMat)
				{
					return FEngineering._slidingMat;
				}
				FEngineering._slidingMat = new PhysicMaterial("Slide");
				FEngineering._slidingMat.frictionCombine = PhysicMaterialCombine.Minimum;
				FEngineering._slidingMat.dynamicFriction = 0f;
				FEngineering._slidingMat.staticFriction = 0f;
				return FEngineering._slidingMat;
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06008074 RID: 32884 RVA: 0x002D51D4 File Offset: 0x002D33D4
		public static PhysicMaterial PMFrict
		{
			get
			{
				if (FEngineering._frictMat)
				{
					return FEngineering._frictMat;
				}
				FEngineering._frictMat = new PhysicMaterial("Friction");
				FEngineering._frictMat.frictionCombine = PhysicMaterialCombine.Maximum;
				FEngineering._frictMat.dynamicFriction = 10f;
				FEngineering._frictMat.staticFriction = 10f;
				return FEngineering._frictMat;
			}
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06008075 RID: 32885 RVA: 0x002D5230 File Offset: 0x002D3430
		public static PhysicsMaterial2D PMSliding2D
		{
			get
			{
				if (FEngineering._slidingMat2D)
				{
					return FEngineering._slidingMat2D;
				}
				FEngineering._slidingMat2D = new PhysicsMaterial2D("Slide2D");
				FEngineering._slidingMat2D.friction = 0f;
				return FEngineering._slidingMat2D;
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06008076 RID: 32886 RVA: 0x002D5268 File Offset: 0x002D3468
		public static PhysicsMaterial2D PMFrict2D
		{
			get
			{
				if (FEngineering._frictMat2D)
				{
					return FEngineering._frictMat2D;
				}
				FEngineering._frictMat2D = new PhysicsMaterial2D("Friction2D");
				FEngineering._frictMat2D.friction = 5f;
				return FEngineering._frictMat2D;
			}
		}

		// Token: 0x06008077 RID: 32887 RVA: 0x002D52A0 File Offset: 0x002D34A0
		public static float DistanceTo_2D(Vector3 aPos, Vector3 bPos)
		{
			return Vector2.Distance(new Vector2(aPos.x, aPos.z), new Vector2(bPos.x, bPos.z));
		}

		// Token: 0x06008078 RID: 32888 RVA: 0x002D52CC File Offset: 0x002D34CC
		public static float DistanceTo_2DSqrt(Vector3 aPos, Vector3 bPos)
		{
			return Vector2.SqrMagnitude(new Vector2(aPos.x, aPos.z) - new Vector2(bPos.x, bPos.z));
		}

		// Token: 0x06008079 RID: 32889 RVA: 0x002D52FC File Offset: 0x002D34FC
		public static Vector2 GetAngleDirection2D(float angle)
		{
			float f = angle * 0.017453292f;
			return new Vector2(Mathf.Sin(f), Mathf.Cos(f));
		}

		// Token: 0x0600807A RID: 32890 RVA: 0x002D5324 File Offset: 0x002D3524
		public static Vector3 GetAngleDirection(float angle)
		{
			float f = angle * 0.017453292f;
			return new Vector3(Mathf.Sin(f), 0f, Mathf.Cos(f));
		}

		// Token: 0x0600807B RID: 32891 RVA: 0x002D5350 File Offset: 0x002D3550
		public static Vector3 GetAngleDirectionXZ(float angle)
		{
			return FEngineering.GetAngleDirection(angle);
		}

		// Token: 0x0600807C RID: 32892 RVA: 0x002D5358 File Offset: 0x002D3558
		public static Vector3 GetAngleDirectionZX(float angle)
		{
			float f = angle * 0.017453292f;
			return new Vector3(Mathf.Cos(f), 0f, Mathf.Sin(f));
		}

		// Token: 0x0600807D RID: 32893 RVA: 0x002D5384 File Offset: 0x002D3584
		public static Vector3 GetAngleDirectionXY(float angle, float radOffset = 0f, float secAxisRadOffset = 0f)
		{
			float num = angle * 0.017453292f;
			return new Vector3(Mathf.Sin(num + radOffset), Mathf.Cos(num + secAxisRadOffset), 0f);
		}

		// Token: 0x0600807E RID: 32894 RVA: 0x002D53B4 File Offset: 0x002D35B4
		public static Vector3 GetAngleDirectionYX(float angle, float firstAxisRadOffset = 0f, float secAxisRadOffset = 0f)
		{
			float num = angle * 0.017453292f;
			return new Vector3(Mathf.Cos(num + secAxisRadOffset), Mathf.Sin(num + firstAxisRadOffset), 0f);
		}

		// Token: 0x0600807F RID: 32895 RVA: 0x002D53E4 File Offset: 0x002D35E4
		public static Vector3 GetAngleDirectionYZ(float angle)
		{
			float f = angle * 0.017453292f;
			return new Vector3(0f, Mathf.Sin(f), Mathf.Cos(f));
		}

		// Token: 0x06008080 RID: 32896 RVA: 0x002D5410 File Offset: 0x002D3610
		public static Vector3 GetAngleDirectionZY(float angle)
		{
			float f = angle * 0.017453292f;
			return new Vector3(0f, Mathf.Cos(f), Mathf.Sin(f));
		}

		// Token: 0x06008081 RID: 32897 RVA: 0x002D543C File Offset: 0x002D363C
		public static Vector3 V2ToV3TopDown(Vector2 v)
		{
			return new Vector3(v.x, 0f, v.y);
		}

		// Token: 0x06008082 RID: 32898 RVA: 0x002D5454 File Offset: 0x002D3654
		public static Vector2 V3ToV2(Vector3 a)
		{
			return new Vector2(a.x, a.z);
		}

		// Token: 0x06008083 RID: 32899 RVA: 0x002D5468 File Offset: 0x002D3668
		public static Vector2 V3TopDownDiff(Vector3 target, Vector3 me)
		{
			return FEngineering.V3ToV2(target) - FEngineering.V3ToV2(me);
		}

		// Token: 0x06008084 RID: 32900 RVA: 0x002D547C File Offset: 0x002D367C
		public static float GetAngleDeg(Vector3 v)
		{
			return FEngineering.GetAngleDeg(v.x, v.z);
		}

		// Token: 0x06008085 RID: 32901 RVA: 0x002D5490 File Offset: 0x002D3690
		public static float GetAngleDeg(Vector2 v)
		{
			return FEngineering.GetAngleDeg(v.x, v.y);
		}

		// Token: 0x06008086 RID: 32902 RVA: 0x002D54A4 File Offset: 0x002D36A4
		public static float GetAngleDeg(float x, float z)
		{
			return FEngineering.GetAngleRad(x, z) * 57.29578f;
		}

		// Token: 0x06008087 RID: 32903 RVA: 0x002D54B4 File Offset: 0x002D36B4
		public static float GetAngleRad(float x, float z)
		{
			return Mathf.Atan2(x, z);
		}

		// Token: 0x06008088 RID: 32904 RVA: 0x002D54C0 File Offset: 0x002D36C0
		public static float Rnd(float val, int dec = 0)
		{
			if (dec <= 0)
			{
				return Mathf.Round(val);
			}
			return (float)Math.Round((double)val, dec);
		}

		// Token: 0x06008089 RID: 32905 RVA: 0x002D54D8 File Offset: 0x002D36D8
		internal static float ManhattanTopDown2D(Vector3 probePos, Vector3 worldPosition)
		{
			float num = probePos.x - worldPosition.x;
			if (num < 0f)
			{
				num = -num;
			}
			float num2 = probePos.z - worldPosition.z;
			if (num2 < 0f)
			{
				num2 = -num2;
			}
			return num + num2;
		}

		// Token: 0x0600808A RID: 32906 RVA: 0x002D551C File Offset: 0x002D371C
		internal static bool IsInSqureBounds2D(Vector3 probePos, Vector3 boundsPos, float boundsRange)
		{
			return boundsRange > 0f && (probePos.x > boundsPos.x - boundsRange && probePos.x < boundsPos.x + boundsRange && probePos.z > boundsPos.z - boundsRange && probePos.z < boundsPos.z + boundsRange);
		}

		// Token: 0x0600808B RID: 32907 RVA: 0x002D5578 File Offset: 0x002D3778
		internal static bool IsInSqureBounds2D(Vector3 boundsAPos, float boundsAHalfRange, Vector3 boundsBPos, float boundsBHRange)
		{
			return boundsAPos.x - boundsAHalfRange <= boundsBPos.x + boundsBHRange && boundsAPos.x + boundsAHalfRange >= boundsBPos.x - boundsBHRange && boundsAPos.z - boundsAHalfRange <= boundsBPos.z + boundsBHRange && boundsAPos.z + boundsAHalfRange >= boundsBPos.z - boundsBHRange;
		}

		// Token: 0x0600808C RID: 32908 RVA: 0x002D55D4 File Offset: 0x002D37D4
		internal static Vector3 GetDirectionTowards(Vector3 me, Vector3 target)
		{
			return new Vector3(target.x - me.x, 0f, target.z - me.z);
		}

		// Token: 0x04007AEF RID: 31471
		private static Plane axis2DProjection;

		// Token: 0x04007AF0 RID: 31472
		private static PhysicMaterial _slidingMat;

		// Token: 0x04007AF1 RID: 31473
		private static PhysicMaterial _frictMat;

		// Token: 0x04007AF2 RID: 31474
		private static PhysicsMaterial2D _slidingMat2D;

		// Token: 0x04007AF3 RID: 31475
		private static PhysicsMaterial2D _frictMat2D;
	}
}
