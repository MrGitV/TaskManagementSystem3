using System;
using System.Linq;
using System.Threading.Tasks;

namespace TaskManagementWinUI.UI.ViewModels
{
    // A simple static messenger class to allow ViewModels to communicate without having direct references to each other.
    public static class AppMessenger
    {
        public static event Func<Task>? TaskDataChanged;

        // Notifies all subscribers that task data has changed.
        public static async Task NotifyTaskDataChanged()
        {
            if (TaskDataChanged != null)
            {
                var invocationList = TaskDataChanged.GetInvocationList();
                var handlerTasks = invocationList.Select(handler => ((Func<Task>)handler)());
                await Task.WhenAll(handlerTasks);
            }
        }
    }
}