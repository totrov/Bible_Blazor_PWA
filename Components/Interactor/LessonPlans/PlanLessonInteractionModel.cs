using Bible_Blazer_PWA.Pages.Lesson;
using Bible_Blazer_PWA.Services.Menu;
using System;
using System.Collections.Generic;

namespace Bible_Blazer_PWA.Components.Interactor.LessonPlans
{
    public class PlanLessonInteractionModel : InteractionModelBase<PlanLessonInteractionModel>
    {
        public override bool IsSide => true;
        public override bool ShouldPersistInHistory => true;

        public override Type ComponentType => typeof(PlanLessonInteractionComponent);

        public override IEnumerable<BreadcrumbsFacade.BreadcrumbRecord> GetBreadcrumbs()
        {
            foreach (var breadcrumb in PlanBlocksInteractionModel.GetRootBreadcrumbs(this))
                yield return breadcrumb;
            yield return PlanLessonsInteractionModel.GetBreadcrumb(BlockId, BlockTitle, this);
            yield return new BreadcrumbsFacade.BreadcrumbRecord
            {
                Text = LessonTitle,
                Action = () => WithParameters<SelectedLesson>.ApplyToCurrentPanel(new(BlockId, BlockTitle, LessonId, LessonTitle), this),
                Icon = null
            };
        }

        public event Action OnRefreshNeeded;
        protected void RefreshNeeded() => OnRefreshNeeded?.Invoke();

        #region Buttons
        public override IEnumerable<(IButtonStateHandler, IButtonVisibilityHandler)> GetButtons()
        {
            IconResolver iconResolver = new IconResolver();

            yield return (new FontSizeIncreaseHandler(iconResolver, RefreshNeeded), null);
            yield return (new FontSizeDecreaseHandler(iconResolver, RefreshNeeded), null);
        }
        #endregion

        #region Parameters

        public int BlockId { get; set; }
        public string BlockTitle { get; set; }
        public int LessonId { get; set; }
        public string LessonTitle { get; set; }

        public class SelectedLesson : Parameters
        {
            public int BlockId { get; set; }
            public string BlockTitle { get; set; }
            public int LessonId { get; set; }
            public string LessonTitle { get; set; }

            public SelectedLesson(int blockId, string blockTitle, int lessonId, string lessonTitle)
            {
                BlockId = blockId;
                BlockTitle = blockTitle;
                LessonId = lessonId;
                LessonTitle = lessonTitle;
            }

            public override void ApplyParametersToModel(PlanLessonInteractionModel model)
            {
                model.BlockId = BlockId;
                model.BlockTitle = BlockTitle;
                model.LessonId = LessonId;
                model.LessonTitle = LessonTitle;
            }
        }
        #endregion
    }
}
