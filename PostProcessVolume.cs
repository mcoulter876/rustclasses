using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001589 RID: 5513
	[ExecuteAlways]
	[AddComponentMenu("Rendering/Post-process Volume", 1001)]
	public sealed class PostProcessVolume : MonoBehaviour
	{
		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06007B27 RID: 31527 RVA: 0x002B75F8 File Offset: 0x002B57F8
		// (set) Token: 0x06007B28 RID: 31528 RVA: 0x002B768C File Offset: 0x002B588C
		public PostProcessProfile profile
		{
			get
			{
				if (this.m_InternalProfile == null)
				{
					this.m_InternalProfile = ScriptableObject.CreateInstance<PostProcessProfile>();
					if (this.sharedProfile != null)
					{
						foreach (PostProcessEffectSettings original in this.sharedProfile.settings)
						{
							PostProcessEffectSettings item = Object.Instantiate<PostProcessEffectSettings>(original);
							this.m_InternalProfile.settings.Add(item);
						}
					}
				}
				return this.m_InternalProfile;
			}
			set
			{
				this.m_InternalProfile = value;
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06007B29 RID: 31529 RVA: 0x002B7698 File Offset: 0x002B5898
		internal PostProcessProfile profileRef
		{
			get
			{
				if (!(this.m_InternalProfile == null))
				{
					return this.m_InternalProfile;
				}
				return this.sharedProfile;
			}
		}

		// Token: 0x06007B2A RID: 31530 RVA: 0x002B76B8 File Offset: 0x002B58B8
		public bool HasInstantiatedProfile()
		{
			return this.m_InternalProfile != null;
		}

		// Token: 0x06007B2B RID: 31531 RVA: 0x002B76C8 File Offset: 0x002B58C8
		private void OnEnable()
		{
			PostProcessManager.instance.Register(this);
			this.m_PreviousLayer = base.gameObject.layer;
		}

		// Token: 0x06007B2C RID: 31532 RVA: 0x002B76E8 File Offset: 0x002B58E8
		private void OnDisable()
		{
			PostProcessManager.instance.Unregister(this);
		}

		// Token: 0x06007B2D RID: 31533 RVA: 0x002B76F8 File Offset: 0x002B58F8
		private void Update()
		{
			int layer = base.gameObject.layer;
			if (layer != this.m_PreviousLayer)
			{
				PostProcessManager.instance.UpdateVolumeLayer(this, this.m_PreviousLayer, layer);
				this.m_PreviousLayer = layer;
			}
			if (this.priority != this.m_PreviousPriority)
			{
				PostProcessManager.instance.SetLayerDirty(layer);
				this.m_PreviousPriority = this.priority;
			}
		}

		// Token: 0x06007B2E RID: 31534 RVA: 0x002B7758 File Offset: 0x002B5958
		private void OnDrawGizmos()
		{
			if (this.isGlobal)
			{
				return;
			}
			Vector3 lossyScale = base.transform.lossyScale;
			Vector3 a = new Vector3(1f / lossyScale.x, 1f / lossyScale.y, 1f / lossyScale.z);
			Gizmos.matrix = Matrix4x4.TRS(base.transform.position, base.transform.rotation, lossyScale);
			Gizmos.DrawCube(this.bounds.center, this.bounds.size);
			Gizmos.DrawWireCube(this.bounds.center, this.bounds.size + a * this.blendDistance * 4f);
			Gizmos.matrix = Matrix4x4.identity;
		}

		// Token: 0x0400757D RID: 30077
		public PostProcessProfile sharedProfile;

		// Token: 0x0400757E RID: 30078
		[Tooltip("Check this box to mark this volume as global. This volume's Profile will be applied to the whole Scene.")]
		public bool isGlobal;

		// Token: 0x0400757F RID: 30079
		public Bounds bounds;

		// Token: 0x04007580 RID: 30080
		[Min(0f)]
		[Tooltip("The distance (from the attached Collider) to start blending from. A value of 0 means there will be no blending and the Volume overrides will be applied immediatly upon entry to the attached Collider.")]
		public float blendDistance;

		// Token: 0x04007581 RID: 30081
		[Tooltip("The total weight of this Volume in the Scene. A value of 0 signifies that it will have no effect, 1 signifies full effect.")]
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x04007582 RID: 30082
		[Tooltip("The volume priority in the stack. A higher value means higher priority. Negative values are supported.")]
		public float priority;

		// Token: 0x04007583 RID: 30083
		private int m_PreviousLayer;

		// Token: 0x04007584 RID: 30084
		private float m_PreviousPriority;

		// Token: 0x04007585 RID: 30085
		private PostProcessProfile m_InternalProfile;
	}
}
