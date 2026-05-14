using System;

// Token: 0x02000523 RID: 1315
public class NPCPlayerNavigatorTester : global::BaseMonoBehaviour
{
	// Token: 0x06003D3C RID: 15676 RVA: 0x00175D6C File Offset: 0x00173F6C
	private void Update()
	{
		if (this.TargetNode != this.currentNode)
		{
			base.GetComponent<global::BaseNavigator>().SetDestination(this.TargetNode.Path, this.TargetNode, 0.5f);
			this.currentNode = this.TargetNode;
		}
	}

	// Token: 0x04002814 RID: 10260
	public global::BasePathNode TargetNode;

	// Token: 0x04002815 RID: 10261
	private global::BasePathNode currentNode;
}
