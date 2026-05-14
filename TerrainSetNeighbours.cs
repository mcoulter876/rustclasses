using System;
using UnityEngine;

namespace JesseStiller.TerrainFormerExtension
{
	// Token: 0x020013C6 RID: 5062
	public class TerrainSetNeighbours : MonoBehaviour
	{
		// Token: 0x06007460 RID: 29792 RVA: 0x002901D8 File Offset: 0x0028E3D8
		private void Awake()
		{
			base.GetComponent<Terrain>().SetNeighbors(this.leftTerrain, this.topTerrain, this.rightTerrain, this.bottomTerrain);
			UnityEngine.Object.Destroy(this);
		}

		// Token: 0x06007461 RID: 29793 RVA: 0x00290204 File Offset: 0x0028E404
		public void SetNeighbours(Terrain leftTerrain, Terrain topTerrain, Terrain rightTerrain, Terrain bottomTerrain)
		{
			this.leftTerrain = leftTerrain;
			this.topTerrain = topTerrain;
			this.rightTerrain = rightTerrain;
			this.bottomTerrain = bottomTerrain;
		}

		// Token: 0x04006DD0 RID: 28112
		[SerializeField]
		private Terrain leftTerrain;

		// Token: 0x04006DD1 RID: 28113
		[SerializeField]
		private Terrain topTerrain;

		// Token: 0x04006DD2 RID: 28114
		[SerializeField]
		private Terrain rightTerrain;

		// Token: 0x04006DD3 RID: 28115
		[SerializeField]
		private Terrain bottomTerrain;
	}
}
