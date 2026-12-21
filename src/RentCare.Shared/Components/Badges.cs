using RentCare.Domain.Enums;

namespace RentCare.Shared.Components;

/// <summary>Single mapping of statuses to tones so colours stay consistent everywhere.</summary>
public static class Tones
{
    public static string For(RequestStatus s) => s switch
    {
        RequestStatus.Submitted => "slate",
        RequestStatus.UnderReview => "violet",
        RequestStatus.Assigned => "blue",
        RequestStatus.Accepted => "teal",
        RequestStatus.InProgress => "amber",
        RequestStatus.Completed => "teal",
        RequestStatus.Approved => "green",
        RequestStatus.Rejected => "red",
        RequestStatus.Reopened => "orange",
        _ => "slate"
    };

    public static string For(WorkOrderStatus s) => s switch
    {
        WorkOrderStatus.Pending => "blue",
        WorkOrderStatus.Accepted => "teal",
        WorkOrderStatus.InProgress => "amber",
        WorkOrderStatus.Completed => "teal",
        WorkOrderStatus.Closed => "green",
        WorkOrderStatus.Declined or WorkOrderStatus.Cancelled => "slate",
        _ => "slate"
    };

    public static string For(UnitStatus s) => s switch
    {
        UnitStatus.Occupied => "green",
        UnitStatus.Vacant => "slate",
        _ => "amber"
    };

    public static string For(WorkerAvailability a) => a switch
    {
        WorkerAvailability.Available => "green",
        WorkerAvailability.Busy => "amber",
        _ => "slate"
    };

    public static string For(NoticeCategory c) => c switch
    {
        NoticeCategory.Maintenance => "amber",
        NoticeCategory.Safety => "red",
        NoticeCategory.Event => "violet",
        _ => "blue"
    };

    /// <summary>Hex colours for charts, aligned with the badge tones.</summary>
    public static string ChartColor(string? key) => key switch
    {
        nameof(RequestStatus.Submitted) => "#94a3b8",
        nameof(RequestStatus.UnderReview) => "#7c6ad6",
        nameof(RequestStatus.Assigned) => "#3b76ef",
        nameof(RequestStatus.Accepted) => "#2a9bb5",
        nameof(RequestStatus.InProgress) => "#e0a23a",
        nameof(RequestStatus.Completed) => "#3fb6a0",
        nameof(RequestStatus.Approved) => "#3c9c6a",
        nameof(RequestStatus.Reopened) => "#e07a3a",
        nameof(Priority.Emergency) => "#c7392d",
        nameof(Priority.High) => "#e0a23a",
        nameof(Priority.Medium) => "#3b76ef",
        nameof(Priority.Low) => "#94a3b8",
        _ => "#3b76ef"
    };

    public static readonly string[] Series = ["#2563eb", "#5b8def", "#93b4f5", "#24375a", "#4f6b94", "#8ea2c0", "#3fb6a0", "#e0a23a", "#94a3b8"];

    public static string AvatarColor(string name) => "c" + ((name.Aggregate(7, (h, c) => unchecked(h * 31 + c)) % 5 + 5) % 5 + 1);
}
