using System;
using System.Collections.Generic;

namespace Bible_Blazer_PWA.Components.Interactor.LessonPlans
{
    public class PlanLessonsInteractionModel : InteractionModelBase<PlanLessonsInteractionModel>
    {
        public override bool IsSide => true;
        public override bool ShouldPersistInHistory => false;

        public override Type ComponentType => typeof(PlanLessonsInteractionComponent);

        public override IEnumerable<BreadcrumbsFacade.BreadcrumbRecord> GetBreadcrumbs()
        {
            foreach (var breadcrumb in PlanBlocksInteractionModel.GetRootBreadcrumbs(this))
                yield return breadcrumb;
            yield return GetBreadcrumb(BlockId, BlockTitle, this);
        }

        internal static BreadcrumbsFacade.BreadcrumbRecord GetBreadcrumb(int blockId, string blockTitle, IInteractionModel sender) => new()
        {
            Text = blockTitle,
            Action = () => WithParameters<SelectedBlock>.ApplyToCurrentPanel(new(blockId, blockTitle), sender),
            Icon = null
        };

        #region Parameters

        public int BlockId { get; set; }
        public string BlockTitle { get; set; }

        public class SelectedBlock : Parameters
        {
            public int BlockId { get; set; }
            public string BlockTitle { get; set; }

            public SelectedBlock(int blockId, string blockTitle)
            {
                BlockId = blockId;
                BlockTitle = blockTitle;
            }

            public override void ApplyParametersToModel(PlanLessonsInteractionModel model)
            {
                model.BlockId = BlockId;
                model.BlockTitle = BlockTitle;
            }
        }
        #endregion
    }
}
