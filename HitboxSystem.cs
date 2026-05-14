using System;
using System.Collections.Generic;
using System.Linq;
using Development.Attributes;
using Facepunch;
using UnityEngine;

// Token: 0x020006AB RID: 1707
[Development.Attributes.ResetStaticFields]
public class HitboxSystem : MonoBehaviour, IPrefabPreProcess
{
	// Token: 0x170004C1 RID: 1217
	// (get) Token: 0x060041DC RID: 16860 RVA: 0x0018D534 File Offset: 0x0018B734
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060041DD RID: 16861 RVA: 0x0018D538 File Offset: 0x0018B738
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		List<global::HitboxDefinition> list = Pool.Get<List<global::HitboxDefinition>>();
		base.GetComponentsInChildren<global::HitboxDefinition>(list);
		if (serverside)
		{
			foreach (global::HitboxDefinition component in list)
			{
				if (preProcess != null)
				{
					preProcess.RemoveComponent(component);
				}
			}
			if (preProcess != null)
			{
				preProcess.RemoveComponent(this);
			}
		}
		if (clientside)
		{
			this.hitboxes.Clear();
			foreach (global::HitboxDefinition hitboxDefinition in from x in list
			orderby x.priority
			select x)
			{
				global::HitboxSystem.HitboxShape item = new global::HitboxSystem.HitboxShape
				{
					bone = hitboxDefinition.transform,
					localTransform = hitboxDefinition.LocalMatrix,
					colliderMaterial = hitboxDefinition.physicMaterial,
					type = hitboxDefinition.type
				};
				this.hitboxes.Add(item);
				if (preProcess != null)
				{
					preProcess.RemoveComponent(hitboxDefinition);
				}
			}
		}
		Pool.FreeUnmanaged<global::HitboxDefinition>(ref list);
	}

	// Token: 0x04002F12 RID: 12050
	public List<global::HitboxSystem.HitboxShape> hitboxes = new List<global::HitboxSystem.HitboxShape>();

	// Token: 0x020006AC RID: 1708
	[Serializable]
	public class HitboxShape
	{
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060041DF RID: 16863 RVA: 0x0018D67C File Offset: 0x0018B87C
		public Matrix4x4 Transform
		{
			get
			{
				return this.transform;
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060041E0 RID: 16864 RVA: 0x0018D684 File Offset: 0x0018B884
		public Vector3 Position
		{
			get
			{
				return this.transform.MultiplyPoint(Vector3.zero);
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060041E1 RID: 16865 RVA: 0x0018D698 File Offset: 0x0018B898
		public Quaternion Rotation
		{
			get
			{
				return this.transform.rotation;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060041E2 RID: 16866 RVA: 0x0018D6A8 File Offset: 0x0018B8A8
		// (set) Token: 0x060041E3 RID: 16867 RVA: 0x0018D6B0 File Offset: 0x0018B8B0
		public Vector3 Size { get; private set; }

		// Token: 0x060041E4 RID: 16868 RVA: 0x0018D6BC File Offset: 0x0018B8BC
		public void UpdateTransform()
		{
			using (TimeWarning.New("HitboxSystem.UpdateTransform", 0))
			{
				this.transform = this.bone.localToWorldMatrix * this.localTransform;
				this.Size = this.transform.lossyScale;
				this.transform = Matrix4x4.TRS(this.Position, this.Rotation, Vector3.one);
				this.inverseTransform = this.transform.inverse;
			}
		}

		// Token: 0x060041E5 RID: 16869 RVA: 0x0018D74C File Offset: 0x0018B94C
		public Vector3 TransformPoint(Vector3 pt)
		{
			return this.transform.MultiplyPoint(pt);
		}

		// Token: 0x060041E6 RID: 16870 RVA: 0x0018D75C File Offset: 0x0018B95C
		public Vector3 InverseTransformPoint(Vector3 pt)
		{
			return this.inverseTransform.MultiplyPoint(pt);
		}

		// Token: 0x060041E7 RID: 16871 RVA: 0x0018D76C File Offset: 0x0018B96C
		public Vector3 TransformDirection(Vector3 pt)
		{
			return this.transform.MultiplyVector(pt);
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x0018D77C File Offset: 0x0018B97C
		public Vector3 InverseTransformDirection(Vector3 pt)
		{
			return this.inverseTransform.MultiplyVector(pt);
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x0018D78C File Offset: 0x0018B98C
		public global::HitboxSystem.HitboxShape.JobStruct GetJobStruct()
		{
			return new global::HitboxSystem.HitboxShape.JobStruct
			{
				transform = this.transform,
				inverseTransform = this.inverseTransform,
				size = this.Size,
				type = this.type
			};
		}

		// Token: 0x060041EA RID: 16874 RVA: 0x0018D7D8 File Offset: 0x0018B9D8
		public bool Trace(Ray ray, out RaycastHit hit, float forgivness = 0f, float maxDistance = float.PositiveInfinity)
		{
			bool result;
			using (TimeWarning.New("Hitbox.Trace", 0))
			{
				ray.origin = this.InverseTransformPoint(ray.origin);
				ray.direction = this.InverseTransformDirection(ray.direction);
				if (this.type == global::HitboxDefinition.Type.BOX)
				{
					AABB aabb = new AABB(Vector3.zero, this.Size);
					if (!aabb.Trace(ray, out hit, forgivness, maxDistance))
					{
						return false;
					}
				}
				else
				{
					Capsule capsule = new Capsule(Vector3.zero, this.Size.x, this.Size.y * 0.5f);
					if (!capsule.Trace(ray, out hit, forgivness, maxDistance))
					{
						return false;
					}
				}
				hit.point = this.TransformPoint(hit.point);
				hit.normal = this.TransformDirection(hit.normal);
				result = true;
			}
			return result;
		}

		// Token: 0x060041EB RID: 16875 RVA: 0x0018D8C4 File Offset: 0x0018BAC4
		public Bounds GetBounds()
		{
			Matrix4x4 matrix4x = this.Transform;
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 3; j++)
				{
					matrix4x[i, j] = Mathf.Abs(matrix4x[i, j]);
				}
			}
			return new Bounds
			{
				center = this.Transform.MultiplyPoint(Vector3.zero),
				extents = matrix4x.MultiplyVector(this.Size)
			};
		}

		// Token: 0x04002F13 RID: 12051
		public Transform bone;

		// Token: 0x04002F14 RID: 12052
		public global::HitboxDefinition.Type type;

		// Token: 0x04002F15 RID: 12053
		public Matrix4x4 localTransform;

		// Token: 0x04002F16 RID: 12054
		public PhysicMaterial colliderMaterial;

		// Token: 0x04002F17 RID: 12055
		private Matrix4x4 transform;

		// Token: 0x04002F18 RID: 12056
		private Matrix4x4 inverseTransform;

		// Token: 0x020006AD RID: 1709
		public struct JobStruct
		{
			// Token: 0x04002F1A RID: 12058
			public Matrix4x4 transform;

			// Token: 0x04002F1B RID: 12059
			public Matrix4x4 inverseTransform;

			// Token: 0x04002F1C RID: 12060
			public Vector3 size;

			// Token: 0x04002F1D RID: 12061
			public global::HitboxDefinition.Type type;
		}
	}
}
