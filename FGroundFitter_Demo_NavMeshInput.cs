using System;
using UnityEngine;
using UnityEngine.AI;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016DF RID: 5855
	public class FGroundFitter_Demo_NavMeshInput : MonoBehaviour
	{
		// Token: 0x06008647 RID: 34375 RVA: 0x002F6284 File Offset: 0x002F4484
		private void Update()
		{
			if (Input.GetMouseButtonDown(0) && this.TargetAgent)
			{
				Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
				RaycastHit raycastHit;
				NavMeshHit navMeshHit;
				if (Physics.Raycast(ray.origin, ray.direction, out raycastHit) && NavMesh.SamplePosition(raycastHit.point, out navMeshHit, 1f, 1))
				{
					this.TargetAgent.SetDestination(navMeshHit.position);
				}
			}
		}

		// Token: 0x04007F95 RID: 32661
		public NavMeshAgent TargetAgent;
	}
}
