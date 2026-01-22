namespace CoreAPIIkys_1.Models.Enums
{
    public enum DataStatus
    {
        Inserted = 1,
        Updated = 2,
        Deleted = 3,
    }
    public enum ApplicationStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
    }

    public enum Gender
    {
        Unknown = 0,
        Male = 1,
        Female = 2,
        Other = 3
    }

    public enum MaritalStatus
    {
        Unknown = 0,
        Single = 1,
        Married = 2,
        Divorced = 3,
        Widowed = 4
    }

    public enum JobType
    {
        FullTime = 1,
        PartTime = 2,
        Contract = 3,
        Internship = 4,
        Temporary = 5
    }
}
