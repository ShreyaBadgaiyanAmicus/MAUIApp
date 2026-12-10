using InspectorManagementApplication.Services;
using UIKit;

namespace InspectorManagementApplication.Platforms.iOS;

public sealed class IosSubmitFeedbackService : ISubmitFeedbackService
{
    public void PerformSuccessFeedback()
    {
        UIImpactFeedbackGenerator generator =
            new(UIImpactFeedbackStyle.Light);
        generator.Prepare();
        generator.ImpactOccurred();
    }
}
