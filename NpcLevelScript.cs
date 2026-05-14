using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200186C RID: 6252
	public class NpcLevelScript : global::TriggerBase, IServerComponent
	{
		// Token: 0x0600908C RID: 37004 RVA: 0x003352E0 File Offset: 0x003334E0
		public void OnDrawGizmosSelected()
		{
			foreach (NpcLevelTrigger npcLevelTrigger in this.linkedTriggers)
			{
				BoxCollider boxCollider;
				if (npcLevelTrigger.isActiveAndEnabled && npcLevelTrigger.TryGetComponent<BoxCollider>(out boxCollider))
				{
					Gizmos.color = Color.cyan;
					Matrix4x4 matrix = Gizmos.matrix;
					Gizmos.matrix = Matrix4x4.TRS(boxCollider.transform.position, boxCollider.transform.rotation, boxCollider.transform.lossyScale);
					Gizmos.DrawWireCube(boxCollider.center, boxCollider.size);
					Gizmos.matrix = matrix;
				}
			}
			foreach (NpcPositionHint npcPositionHint in this.positionHints)
			{
				if (!(npcPositionHint == null) && npcPositionHint.isActiveAndEnabled && !(npcPositionHint is NpcGrenadePositionHint))
				{
					Vector3? vector = null;
					float num = float.PositiveInfinity;
					foreach (NpcLevelTrigger npcLevelTrigger2 in this.linkedTriggers)
					{
						Collider collider;
						if (!(npcLevelTrigger2 == null) && npcLevelTrigger2.isActiveAndEnabled && npcLevelTrigger2.TryGetComponent<Collider>(out collider))
						{
							Vector3 vector2 = collider.ClosestPoint(npcPositionHint.transform.position);
							float sqrMagnitude = (vector2 - npcPositionHint.transform.position).sqrMagnitude;
							if (sqrMagnitude < num)
							{
								num = sqrMagnitude;
								vector = new Vector3?(vector2);
							}
						}
					}
					Gizmos.color = Color.cyan;
					Gizmos.DrawWireSphere(npcPositionHint.transform.position, 0.2f);
					Gizmos.DrawLine(npcPositionHint.transform.position, npcPositionHint.transform.position + 1.8f * Vector3.up);
					if (vector != null)
					{
						Gizmos.DrawLine(npcPositionHint.transform.position + 1.8f * Vector3.up, vector.Value);
					}
				}
			}
			foreach (NpcPositionHint npcPositionHint2 in this.positionHints)
			{
				if (!(npcPositionHint2 == null) && npcPositionHint2.isActiveAndEnabled)
				{
					NpcGrenadePositionHint npcGrenadePositionHint = npcPositionHint2 as NpcGrenadePositionHint;
					if (npcGrenadePositionHint != null)
					{
						Gizmos.color = Color.red;
						Gizmos.DrawWireSphere(npcPositionHint2.transform.position, 0.2f);
						Gizmos.DrawLine(npcPositionHint2.transform.position, npcPositionHint2.transform.position + 1.8f * Vector3.up);
						if (!(npcGrenadePositionHint.landingPoint == null))
						{
							Vector3 vector3 = npcGrenadePositionHint.transform.position + 1.8f * Vector3.up;
							Vector3 position = npcGrenadePositionHint.landingPoint.position;
							Vector3 vector4 = ((vector3 + position) * 0.5f).WithY(Mathf.Max(vector3.y, position.y) + npcGrenadePositionHint.apexHeight);
							int num2 = 20;
							Vector3 from = vector3;
							for (int i = 1; i <= num2; i++)
							{
								float t = (float)i / (float)num2;
								Vector3 vector5 = Vector3.Lerp(Vector3.Lerp(vector3, vector4, t), Vector3.Lerp(vector4, position, t), t);
								Gizmos.DrawLine(from, vector5);
								from = vector5;
							}
						}
					}
				}
			}
		}

		// Token: 0x04008A89 RID: 35465
		public List<NpcLevelTrigger> linkedTriggers = new List<NpcLevelTrigger>();

		// Token: 0x04008A8A RID: 35466
		public List<NpcPositionHint> positionHints = new List<NpcPositionHint>();
	}
}
