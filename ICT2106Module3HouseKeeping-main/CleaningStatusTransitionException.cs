using System;

class CleaningStatusTransitionException: Exception
{
    public CleaningStatusTransitionException(string currentStatus, string projectedStatus) : base(String.Format("Sorry, Cleaning State failed to transition from {0} to {1}!", currentStatus, projectedStatus)) {
        //This is to display error message in state transition in console
    }
}