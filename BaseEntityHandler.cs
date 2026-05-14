using System;

namespace CompanionServer.Handlers
{
	// Token: 0x020013FF RID: 5119
	public abstract class BaseEntityHandler<T> : BasePlayerHandler<T> where T : class
	{
		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06007556 RID: 30038 RVA: 0x002950F8 File Offset: 0x002932F8
		// (set) Token: 0x06007557 RID: 30039 RVA: 0x00295100 File Offset: 0x00293300
		private protected global::AppIOEntity Entity { protected get; private set; }

		// Token: 0x06007558 RID: 30040 RVA: 0x0029510C File Offset: 0x0029330C
		public override void EnterPool()
		{
			base.EnterPool();
			this.Entity = null;
		}

		// Token: 0x06007559 RID: 30041 RVA: 0x0029511C File Offset: 0x0029331C
		public override ValidationResult Validate()
		{
			ValidationResult validationResult = base.Validate();
			if (validationResult != ValidationResult.Success)
			{
				return validationResult;
			}
			global::AppIOEntity appIOEntity = global::BaseNetworkable.serverEntities.Find(base.Request.entityId) as global::AppIOEntity;
			if (appIOEntity == null)
			{
				return ValidationResult.NotFound;
			}
			global::BuildingPrivlidge buildingPrivilege = appIOEntity.GetBuildingPrivilege();
			if (buildingPrivilege != null && !buildingPrivilege.IsAuthed(base.UserId))
			{
				return ValidationResult.NotFound;
			}
			this.Entity = appIOEntity;
			base.Client.Subscribe(new EntityTarget(base.Request.entityId));
			return ValidationResult.Success;
		}
	}
}
