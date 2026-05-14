using System;
using UnityEngine;

namespace VLB
{
	// Token: 0x0200139D RID: 5021
	[DisallowMultipleComponent]
	[RequireComponent(typeof(VolumetricLightBeam))]
	[HelpURL("http://saladgamer.com/vlb-doc/comp-triggerzone/")]
	public class TriggerZone : MonoBehaviour
	{
		// Token: 0x06007348 RID: 29512 RVA: 0x0028BE5C File Offset: 0x0028A05C
		private void Update()
		{
			VolumetricLightBeam component = base.GetComponent<VolumetricLightBeam>();
			if (component)
			{
				MeshCollider orAddComponent = base.gameObject.GetOrAddComponent<MeshCollider>();
				Debug.Assert(orAddComponent);
				float lengthZ = component.fadeEnd * this.rangeMultiplier;
				float radiusEnd = Mathf.LerpUnclamped(component.coneRadiusStart, component.coneRadiusEnd, this.rangeMultiplier);
				this.m_Mesh = MeshGenerator.GenerateConeZ_Radius(lengthZ, component.coneRadiusStart, radiusEnd, 8, 0, false);
				this.m_Mesh.hideFlags = Consts.ProceduralObjectsHideFlags;
				orAddComponent.sharedMesh = this.m_Mesh;
				if (this.setIsTrigger)
				{
					orAddComponent.convex = true;
					orAddComponent.isTrigger = true;
				}
				UnityEngine.Object.Destroy(this);
			}
		}

		// Token: 0x04006D20 RID: 27936
		public bool setIsTrigger = true;

		// Token: 0x04006D21 RID: 27937
		public float rangeMultiplier = 1f;

		// Token: 0x04006D22 RID: 27938
		private const int kMeshColliderNumSides = 8;

		// Token: 0x04006D23 RID: 27939
		private Mesh m_Mesh;
	}
}
