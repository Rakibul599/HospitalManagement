namespace HospitalManagement.Models.Enums
{
    /// <summary>
    /// "Payment" filter of the Patient Report.
    /// </summary>
    public enum PaymentFilter
    {
        Paid = 1,   // due is 0
        Due = 2     // due is more than 0
    }
}
