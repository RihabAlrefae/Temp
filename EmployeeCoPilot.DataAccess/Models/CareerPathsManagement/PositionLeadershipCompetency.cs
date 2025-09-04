namespace EmployeeCoPilot.DataAccess.Models.CareerPathsManagement
{
    public class PositionLeadershipCompetency : BaseEntity
    {
        public PositionLeadershipCompetency() : base() { }

        public int PositionLeadershipCompetencyID { get; set; }

        public int OrganizationPositionID { get; set; }
        public string CompetencyNameArabic { get; set; }
        public string CompetencyNameEnglish { get; set; }

        public override bool IsNew => PositionLeadershipCompetencyID == 0;

        public override int GetIdentity()
        {
            return PositionLeadershipCompetencyID;
        }
    }

}
