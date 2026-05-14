using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018F1 RID: 6385
	public class NpcZone : MonoBehaviour, IServerComponent
	{
		// Token: 0x060092D2 RID: 37586 RVA: 0x003436C0 File Offset: 0x003418C0
		private void Awake()
		{
			NpcZone.zones.Add(this);
		}

		// Token: 0x060092D3 RID: 37587 RVA: 0x003436D0 File Offset: 0x003418D0
		private void OnDestroy()
		{
			NpcZone.zones.Remove(this);
		}

		// Token: 0x060092D4 RID: 37588 RVA: 0x003436E0 File Offset: 0x003418E0
		public bool IsPointInside(global::BaseEntity querier, Vector3 point)
		{
			bool result;
			using (TimeWarning.New("NpcZone.IsPointInside", 0))
			{
				result = new OBB(base.transform.position, base.transform.lossyScale, base.transform.rotation, this.bounds).Contains(point);
			}
			return result;
		}

		// Token: 0x060092D5 RID: 37589 RVA: 0x0034374C File Offset: 0x0034194C
		public static NpcZone GetForPoint(global::BaseEntity querier, Vector3 point, bool fallBackToNearest = false)
		{
			NpcZone result;
			using (TimeWarning.New("NpcZone.GetForPoint", 0))
			{
				if (NpcZone.zones == null || NpcZone.zones.Count == 0)
				{
					result = null;
				}
				else
				{
					foreach (NpcZone npcZone in NpcZone.zones)
					{
						if (!(npcZone == null) && npcZone.IsPointInside(querier, point))
						{
							return npcZone;
						}
					}
					if (!fallBackToNearest)
					{
						result = null;
					}
					else
					{
						float num = float.PositiveInfinity;
						NpcZone npcZone2 = NpcZone.zones[0];
						foreach (NpcZone npcZone3 in NpcZone.zones)
						{
							if (!(npcZone3 == null) && !(npcZone3.transform == null))
							{
								float num2 = Vector3.Distance(npcZone3.transform.position, point);
								if (num2 < num)
								{
									num = num2;
									npcZone2 = npcZone3;
								}
							}
						}
						result = npcZone2;
					}
				}
			}
			return result;
		}

		// Token: 0x04008C62 RID: 35938
		private static List<NpcZone> zones = new List<NpcZone>();

		// Token: 0x04008C63 RID: 35939
		public Bounds bounds = new Bounds(Vector3.zero, new Vector3(10f, 3.5f, 10f));

		// Token: 0x04008C64 RID: 35940
		public bool drawBounds = true;
	}
}
