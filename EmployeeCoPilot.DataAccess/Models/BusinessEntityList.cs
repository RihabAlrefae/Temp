namespace EmployeeCoPilot.DataAccess.Models;

public class BaseEntityList : BaseEntity
{
    public BaseEntityList() : base() { }

    public List<BaseEntity> List { get; set; }

    public int TotalCount { get; set; }
    public override bool IsNew => false;

    public int PageSize { get; set; } = 10;
    public int CurrentPageIndex { get; set; }
    public string SearchText { get; set; } = string.Empty;

    public override int GetIdentity()
    {
        return 0;
    }
}
