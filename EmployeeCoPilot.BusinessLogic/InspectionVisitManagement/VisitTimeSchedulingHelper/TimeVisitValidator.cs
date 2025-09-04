using EmployeeCoPilot.DataAccess.Models;
using EmployeeCoPilot.DataAccess.Models.Inspection;

namespace EmployeeCoPilot.BusinessLogic.InspectionVisitManagement.VisitTimeSchedulingHelper;

internal class TimeVisitValidator
{
    private readonly List<VW_INSPECTION_VISIT> _inspectionVisits;

    public TimeVisitValidator(List<VW_INSPECTION_VISIT> inspectionVisits)
    {
        _inspectionVisits = inspectionVisits;
    }
    public TimeVisitValidator()
    {
        
    }

    public BusinessValidationResult? ValidateVisitTimeWithCurrentVisits(TimeOnly startTime, TimeOnly endTime, double requiredBuffer, string conflictedWith_Type)
    {
        //  Check for conflicts with existing slots and required buffer
        TimeSpan requiredBufferSpan = TimeSpan.FromHours(requiredBuffer); // The one-hour buffer specified
        string conflictedTimeSlotStart = "";
        string conflictedTimeSlotEnd = "";
        string visitName = "";
        string inspectorName = "";
     


        if (HasConflict(startTime, endTime, requiredBufferSpan, out conflictedTimeSlotStart, out conflictedTimeSlotEnd, out visitName, out inspectorName))
        {
            string conflictedName = "";
            if (conflictedWith_Type == "SITE")
                conflictedName = visitName;
            else if(conflictedWith_Type == "INSPECTOR")
                conflictedName = inspectorName;
            return new BusinessValidationResult()
            {
                ValidationType = ValidationResultType.Error,
                ValidationCode = "ERROR_INSPECTION_VISTI_SCHEDULED_TIME_HAS_CONFLICT_WITH_INSPECTOR_OR_OFFICE",
                LocalizedNeeded = true,
                ValidationText = string.Format($"وقت الزيارة المحدد يتعارض مع موعد {0} المدرج سابقاً من {1} إلى {2} من نفس اليوم مع الأخذ بعين الاعتبار {3} كفترة زمنية قبل وبعد الزيارة"),
                ArabicDelimetersValues = new List<string> { conflictedName, conflictedTimeSlotStart, conflictedTimeSlotEnd, requiredBufferSpan.TotalMinutes.ToString() },
                EnglishDelimetersValues = new List<string> { conflictedName, conflictedTimeSlotStart, conflictedTimeSlotEnd, requiredBufferSpan.Hours.ToString() },
           };
        }
        //"وقت الزيارة المحدد يتعارض مع موعد المكتب أو المفتش. يرجى اختيار وقت آخر."
        return null;

    }

    public List<BusinessValidationResult> ValidateVisitTime(TimeOnly startTime, TimeOnly endTime, TimeOnly officialTimeStart,TimeOnly officialTimeEnd)
    {
        // 1. Basic validation: Ensure the new slot has a positive duration
        // If it starts and ends at the same time, it's 0 duration, usually invalid for scheduling.
        var validations = new List<BusinessValidationResult>();
        if (startTime >= endTime)
        {
            validations.Add(new BusinessValidationResult()
            {
                ValidationType = ValidationResultType.Error,
                ValidationCode = "ERROR_INSPECTION_VISTI_SCHEDULED_START_TIME_NOT_VALID_WITH_END_TIME",
                LocalizedNeeded = true,
                ValidationText = "مدة الزيارة غير صالحة: لا يمكن أن يكون وقت البداية في نفس وقت النهاية أو بعدها",
            });
        }

        if (!IsWithinOperatingHours(startTime, endTime, officialTimeStart, officialTimeEnd))
        {
            validations.Add(new BusinessValidationResult()
            {
                ValidationType = ValidationResultType.Error,
                ValidationCode = "ERROR_INSPECTION_VISTI_SCHEDULED_TIME_NOT_WITHIN_OFFICIAL_HOURS",
                LocalizedNeeded = true,
                ValidationText = string.Format($"وقت الزيارة المحدد يقع خارج ساعات العمل الرسمية (من {0} إلى {1}). يرجى اختيار وقت آخر.", $"{officialTimeStart}:HH:mm", $"{officialTimeEnd}:HH:mm"),
                ArabicDelimetersValues = new List<string> { $"{officialTimeStart.ToString("HH:mm tt")}", $"{officialTimeEnd.ToString("HH:mm tt")}" },
                EnglishDelimetersValues = new List<string> { $"{officialTimeStart.ToString("HH:mm")}", $"{officialTimeEnd.ToString("HH:mm")}" },
            });
        }

       
        return validations;
    }


    private bool IsWithinOperatingHours(TimeOnly newVisitStartTime, TimeOnly newVisitEndTime,
        TimeOnly officialTimeStart, TimeOnly officialTimeEnd)
    {
        // 1. Get the segments for the proposed new visit.
        // This handles cases where the new visit itself might try to wrap midnight
        // (e.g., 22:00 - 02:00), even though the operating window doesn't.
        List<TimeOfDayRange> newVisitSegments = GetNormalizedSegments(newVisitStartTime, newVisitEndTime);

        // 2. Define the operating window as a single segment since 8 AM to 3 PM is not wrapping.
        TimeOfDayRange operatingWindowRange = new TimeOfDayRange(officialTimeStart, officialTimeEnd);

        // 3. Check if ALL segments of the new visit are contained within the operating window.
        foreach (var newSegment in newVisitSegments)
        {
            // A segment is contained if its start is >= window start AND its end is <= window end.
            // (Note: TimeOnly(23,59,59,999) will be correctly handled by comparisons)
            if (!(newSegment.Start >= operatingWindowRange.Start && newSegment.End <= operatingWindowRange.End))
            {
                // Console.WriteLine($"Operating Hours Check Failed: Proposed segment {newSegment} is outside {operatingWindowRange}.");
                return false; // Found a segment outside operating hours
            }
        }
        return true; // All segments are within operating hours
    }

    private bool HasConflict(TimeOnly newVisitStartTime, TimeOnly newVisitEndTime, TimeSpan bufferTime
        , out string conflictedTimeSlotStart, out string conflictedTimeSlotEnd
        , out string visitSiteName, out string visitInspectorName)
    {
        // Define the "occupied" zone for the NEW visit, including its required buffer.
        // TimeOnly.Add() methods automatically handle wrapping around midnight.
        TimeOnly bufferedNewStart = newVisitStartTime.Add(bufferTime * -1);
        TimeOnly bufferedNewEnd = newVisitEndTime.Add(bufferTime);

        // Get segments for this buffered new visit.
        List<TimeOfDayRange> newVisitBufferedSegments = GetNormalizedSegments(bufferedNewStart, bufferedNewEnd);

        // Iterate through all existing daily slots to check for conflicts.
        foreach (var existingSlot in _inspectionVisits)
        {
            // Get segments for the existing slot (it might also wrap midnight, though unlikely with 8am-3pm rule for new slots).
            List<TimeOfDayRange> existingSlotSegments = GetNormalizedSegments(existingSlot.ScheduledTimeStart, existingSlot.ScheduledTimeEnd);

            // Check for overlap: Any segment of the NEW buffered visit conflicting with any segment of the EXISTING slot.
            foreach (var newBufferedSegment in newVisitBufferedSegments)
            {
                foreach (var existingSegment in existingSlotSegments)
                {
                    if (newBufferedSegment.Overlaps(existingSegment))
                    {
                        Console.WriteLine($"Conflict detected! Proposed visit (buffered {bufferedNewStart:HH:mm}-{bufferedNewEnd:HH:mm}) " +
                                          $"overlaps with existing slot {existingSlot.InspectionSiteID} ({existingSlot.ScheduledTimeStart:HH:mm}-{existingSlot.ScheduledTimeEnd:HH:mm}). " +
                                          $"Conflicting segments: Proposed Buffered [{newBufferedSegment}], Existing [{existingSegment}].");
                        conflictedTimeSlotStart = existingSlot.ScheduledTimeStart.ToString("HH:mm tt");
                        conflictedTimeSlotEnd = existingSlot.ScheduledTimeEnd.ToString("HH:mm tt");
                        visitSiteName = "(<b>" + existingSlot.ArabicInspectionSiteName + ", " + existingSlot.ArabicInspectionTypeName + " </b>)";
                        visitInspectorName = "(<b>" + existingSlot.ArabicInspectorName + " </b>)";
                        return true; // Conflict found
                    }
                }
            }
        }
        conflictedTimeSlotStart = "";
        conflictedTimeSlotEnd = "";
        visitSiteName = "";
        visitInspectorName = "";
        return false; // No conflicts found
    }

    private static List<TimeOfDayRange> GetNormalizedSegments(TimeOnly start, TimeOnly end)
    {
        var segments = new List<TimeOfDayRange>();
        if (start <= end)
        {
            // Simple case: The interval does not wrap around midnight (e.g., 09:00 - 10:00)
            segments.Add(new TimeOfDayRange(start, end));
        }
        else // The interval wraps around midnight (e.g., 22:00 - 02:00)
        {
            // Segment from start to end of day (23:59:59.999...)
            segments.Add(new TimeOfDayRange(start, new TimeOnly(23, 59, 59, 999)));
            // Segment from start of day (00:00:00) to end
            segments.Add(new TimeOfDayRange(new TimeOnly(0, 0), end));
        }
        return segments;
    }

}
