using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.Ai
{
	// Token: 0x02001845 RID: 6213
	public class WaypointSet : MonoBehaviour, IServerComponent
	{
		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06008FEA RID: 36842 RVA: 0x00330924 File Offset: 0x0032EB24
		// (set) Token: 0x06008FEB RID: 36843 RVA: 0x0033092C File Offset: 0x0032EB2C
		public List<WaypointSet.Waypoint> Points
		{
			get
			{
				return this._points;
			}
			set
			{
				this._points = value;
			}
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06008FEC RID: 36844 RVA: 0x00330938 File Offset: 0x0032EB38
		public WaypointSet.NavModes NavMode
		{
			get
			{
				return this.navMode;
			}
		}

		// Token: 0x06008FED RID: 36845 RVA: 0x00330940 File Offset: 0x0032EB40
		private void OnDrawGizmos()
		{
			for (int i = 0; i < this.Points.Count; i++)
			{
				Transform transform = this.Points[i].Transform;
				if (transform != null)
				{
					if (this.Points[i].IsOccupied)
					{
						Gizmos.color = Color.red;
					}
					else
					{
						Gizmos.color = Color.cyan;
					}
					Gizmos.DrawSphere(transform.position, 0.25f);
					Gizmos.color = Color.cyan;
					if (i + 1 < this.Points.Count)
					{
						Gizmos.DrawLine(transform.position, this.Points[i + 1].Transform.position);
					}
					else if (this.NavMode == WaypointSet.NavModes.Loop)
					{
						Gizmos.DrawLine(transform.position, this.Points[0].Transform.position);
					}
					Gizmos.color = Color.magenta - new Color(0f, 0f, 0f, 0.5f);
					foreach (Transform transform2 in this.Points[i].LookatPoints)
					{
						Gizmos.DrawSphere(transform2.position, 0.1f);
						Gizmos.DrawLine(transform.position, transform2.position);
					}
				}
			}
		}

		// Token: 0x040089D6 RID: 35286
		[SerializeField]
		private List<WaypointSet.Waypoint> _points = new List<WaypointSet.Waypoint>();

		// Token: 0x040089D7 RID: 35287
		[SerializeField]
		private WaypointSet.NavModes navMode;

		// Token: 0x02001846 RID: 6214
		public enum NavModes
		{
			// Token: 0x040089D9 RID: 35289
			Loop,
			// Token: 0x040089DA RID: 35290
			PingPong
		}

		// Token: 0x02001847 RID: 6215
		[Serializable]
		public struct Waypoint
		{
			// Token: 0x040089DB RID: 35291
			public Transform Transform;

			// Token: 0x040089DC RID: 35292
			public float WaitTime;

			// Token: 0x040089DD RID: 35293
			public Transform[] LookatPoints;

			// Token: 0x040089DE RID: 35294
			[NonSerialized]
			public bool IsOccupied;
		}
	}
}
