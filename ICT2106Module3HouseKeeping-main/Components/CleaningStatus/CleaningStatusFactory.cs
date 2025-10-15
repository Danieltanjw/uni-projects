using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ICT2106Module3.Components.Scheduler;

namespace ICT2106Module3.Components.CleaningStatus
{
    public class CleaningStatusFactory
    {
        private static readonly string CLEANED = "Cleaned";
        private static readonly string CLEANING = "Cleaning";
        private static readonly string DIRTY = "Dirty";
        private static readonly string OUT_OF_ORDER = "Out of Order";
        private static readonly string UNKNOWN = "Unknown";
        public static ICleaningStatus CleaningStateCreator(string projectedStatus, IScheduler scheduler)
        {
            ICleaningStatus cleaningStatus;
            if (projectedStatus == CLEANED)
            {
                cleaningStatus = new Cleaned();
            }
            else if (projectedStatus == CLEANING)
            {
                cleaningStatus = new Cleaning();
            }
            else if (projectedStatus == DIRTY)
            {
                cleaningStatus = new Dirty(scheduler);
            }
            else if (projectedStatus == OUT_OF_ORDER)
            {
                cleaningStatus = new OutOfOrder();
            } else {
                cleaningStatus = null;
                throw new CleaningStatusTransitionException(UNKNOWN, projectedStatus);
            }
            return cleaningStatus;
        }
    }
}
