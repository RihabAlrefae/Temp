namespace EmployeeCoPilot.BusinessLogic.InspectionVisitManagement.VisitTimeSchedulingHelper;

internal class TimeOfDayRange
{
    internal TimeOnly Start { get; }
    internal TimeOnly End { get; }

    internal TimeOfDayRange(TimeOnly start, TimeOnly end)
    {
        Start = start;
        End = end;
    }

    public bool Overlaps(TimeOfDayRange requested)
    {
        // overlap happened if the start current is less than  end of  requested one
        // and start of requested is less that end of current
        // ex : Current :   10:00 AM - 11:30 AM
        //    : Requested : 11:00 AM - 11:45 AM
        return Start < requested.End && requested.Start < End;
    }
}
