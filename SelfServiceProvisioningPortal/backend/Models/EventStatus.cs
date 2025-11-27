using System.ComponentModel;
namespace backend.Models
{
    public enum EventStatus
    {
        Pending,
        Canceled,
        [Description("Not Approved")]
        NotApproved,
        [Description("In Progress")]
        InProgress,
        Success,
        Unsuccess


    }
}