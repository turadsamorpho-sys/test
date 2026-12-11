using System;

namespace MissionControl.Data
{
    /// <summary>
    /// A single mission on the flight plan.
    /// </summary>
    [Serializable]
    public class MissionTask
    {
        public string title;
        public bool done;

        public MissionTask(string title, bool done = false)
        {
            this.title = title;
            this.done = done;
        }
    }
}
