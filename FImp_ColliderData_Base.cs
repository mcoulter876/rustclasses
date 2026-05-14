using System;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02001665 RID: 5733
	public abstract class FImp_ColliderData_Base
	{
		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x060080C2 RID: 32962 RVA: 0x002D6204 File Offset: 0x002D4404
		// (set) Token: 0x060080C3 RID: 32963 RVA: 0x002D620C File Offset: 0x002D440C
		public Transform Transform { get; protected set; }

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x060080C4 RID: 32964 RVA: 0x002D6218 File Offset: 0x002D4418
		// (set) Token: 0x060080C5 RID: 32965 RVA: 0x002D6220 File Offset: 0x002D4420
		public Collider Collider { get; protected set; }

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x060080C6 RID: 32966 RVA: 0x002D622C File Offset: 0x002D442C
		// (set) Token: 0x060080C7 RID: 32967 RVA: 0x002D6234 File Offset: 0x002D4434
		public Collider2D Collider2D { get; protected set; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x060080C8 RID: 32968 RVA: 0x002D6240 File Offset: 0x002D4440
		// (set) Token: 0x060080C9 RID: 32969 RVA: 0x002D6248 File Offset: 0x002D4448
		public bool IsStatic { get; private set; }

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x060080CA RID: 32970 RVA: 0x002D6254 File Offset: 0x002D4454
		// (set) Token: 0x060080CB RID: 32971 RVA: 0x002D625C File Offset: 0x002D445C
		public FImp_ColliderData_Base.EFColliderType ColliderType { get; protected set; }

		// Token: 0x060080CC RID: 32972 RVA: 0x002D6268 File Offset: 0x002D4468
		public static FImp_ColliderData_Base GetColliderDataFor(Collider collider)
		{
			SphereCollider sphereCollider = collider as SphereCollider;
			if (sphereCollider)
			{
				return new FImp_ColliderData_Sphere(sphereCollider);
			}
			CapsuleCollider capsuleCollider = collider as CapsuleCollider;
			if (capsuleCollider)
			{
				return new FImp_ColliderData_Capsule(capsuleCollider);
			}
			BoxCollider boxCollider = collider as BoxCollider;
			if (boxCollider)
			{
				return new FImp_ColliderData_Box(boxCollider);
			}
			MeshCollider meshCollider = collider as MeshCollider;
			if (meshCollider)
			{
				return new FImp_ColliderData_Mesh(meshCollider);
			}
			TerrainCollider terrainCollider = collider as TerrainCollider;
			if (terrainCollider)
			{
				return new FImp_ColliderData_Terrain(terrainCollider);
			}
			CharacterController characterController = collider as CharacterController;
			if (characterController)
			{
				return new FImp_ColliderData_CharacterCapsule(characterController);
			}
			return null;
		}

		// Token: 0x060080CD RID: 32973 RVA: 0x002D6300 File Offset: 0x002D4500
		public static FImp_ColliderData_Base GetColliderDataFor(Collider2D collider)
		{
			CircleCollider2D circleCollider2D = collider as CircleCollider2D;
			if (circleCollider2D)
			{
				return new FImp_ColliderData_Sphere(circleCollider2D);
			}
			CapsuleCollider2D capsuleCollider2D = collider as CapsuleCollider2D;
			if (capsuleCollider2D)
			{
				return new FImp_ColliderData_Capsule(capsuleCollider2D);
			}
			BoxCollider2D boxCollider2D = collider as BoxCollider2D;
			if (boxCollider2D)
			{
				return new FImp_ColliderData_Box(boxCollider2D);
			}
			PolygonCollider2D polygonCollider2D = collider as PolygonCollider2D;
			if (polygonCollider2D)
			{
				return new FImp_ColliderData_Mesh(polygonCollider2D);
			}
			return null;
		}

		// Token: 0x060080CE RID: 32974 RVA: 0x002D6368 File Offset: 0x002D4568
		public virtual void RefreshColliderData()
		{
			if (this.Transform.gameObject.isStatic)
			{
				this.IsStatic = true;
				return;
			}
			this.IsStatic = false;
		}

		// Token: 0x060080CF RID: 32975 RVA: 0x002D638C File Offset: 0x002D458C
		public virtual bool PushIfInside(ref Vector3 point, float pointRadius, Vector3 pointOffset)
		{
			if (this.Collider as SphereCollider)
			{
				Debug.Log("It shouldn't appear");
			}
			return false;
		}

		// Token: 0x060080D0 RID: 32976 RVA: 0x002D63AC File Offset: 0x002D45AC
		public virtual bool PushIfInside2D(ref Vector3 point, float pointRadius, Vector3 pointOffset)
		{
			return this.PushIfInside(ref point, pointRadius, pointOffset);
		}

		// Token: 0x060080D1 RID: 32977 RVA: 0x002D63B8 File Offset: 0x002D45B8
		public static bool VIsSame(Vector3 vec1, Vector3 vec2)
		{
			return vec1.x == vec2.x && vec1.y == vec2.y && vec1.z == vec2.z;
		}

		// Token: 0x04007AF7 RID: 31479
		public bool Is2D;

		// Token: 0x04007AFA RID: 31482
		protected Vector3 previousPosition = Vector3.zero;

		// Token: 0x04007AFB RID: 31483
		protected Quaternion previousRotation = Quaternion.identity;

		// Token: 0x04007AFC RID: 31484
		protected Vector3 previousScale = Vector3.one;

		// Token: 0x02001666 RID: 5734
		public enum EFColliderType
		{
			// Token: 0x04007AFE RID: 31486
			Box,
			// Token: 0x04007AFF RID: 31487
			Sphere,
			// Token: 0x04007B00 RID: 31488
			Capsule,
			// Token: 0x04007B01 RID: 31489
			Mesh,
			// Token: 0x04007B02 RID: 31490
			Terrain
		}
	}
}
