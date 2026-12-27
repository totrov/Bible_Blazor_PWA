using Bible_Blazer_PWA.Components.Interactor.Home;
using MudBlazor;
using System;
using System.Collections.Generic;

namespace Bible_Blazer_PWA.Components.Interactor.LessonPlans
{
    public class PlanBlocksInteractionModel : InteractionModelBase<PlanBlocksInteractionModel>
    {
        public override bool IsSide => true;
        public override bool ShouldPersistInHistory => false;

        public override Type ComponentType => typeof(PlanBlocksInteractionComponent);

        public override IEnumerable<BreadcrumbsFacade.BreadcrumbRecord> GetBreadcrumbs() => GetRootBreadcrumbs(this);

        internal static IEnumerable<BreadcrumbsFacade.BreadcrumbRecord> GetRootBreadcrumbs(IInteractionModel sender)
        {
            yield return new BreadcrumbsFacade.BreadcrumbRecord
            {
                Text = "",
                Action = () => HomeInteractionModel.ApplyToCurrentPanel(sender),
                Icon = Icons.Material.Filled.Home
            };

            yield return new BreadcrumbsFacade.BreadcrumbRecord
            {
                Text = "Планы уроков",
                Action = () => PlanBlocksInteractionModel.ApplyToCurrentPanel(sender),
                Icon = null
            };
        }
    }
}
