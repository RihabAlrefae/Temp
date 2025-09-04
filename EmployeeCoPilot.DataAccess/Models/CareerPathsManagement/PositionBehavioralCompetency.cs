namespace EmployeeCoPilot.DataAccess.Models.CareerPathsManagement
{
    public class PositionBehavioralCompetency : BaseEntity
    {
        public PositionBehavioralCompetency() : base() { }

        public int PositionBehavioralCompetencyID { get; set; }

        public int OrganizationPositionID { get; set; }
        public string CompetencyNameArabic { get; set; }
        public string CompetencyNameEnglish { get; set; }

        public override bool IsNew => PositionBehavioralCompetencyID == 0;

        public override int GetIdentity()
        {
            return PositionBehavioralCompetencyID;
        }
    }

}
