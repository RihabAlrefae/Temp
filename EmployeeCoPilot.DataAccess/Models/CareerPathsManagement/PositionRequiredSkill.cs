namespace EmployeeCoPilot.DataAccess.Models.CareerPathsManagement
{
    public class PositionRequiredSkill : BaseEntity
    {
        public PositionRequiredSkill() : base() { }

        public int PositionRequiredSkillID { get; set; }

        public int OrganizationPositionID { get; set; }
        public string SkillNameArabic { get; set; }
        public string SkillNameEnglish { get; set; }

        public override bool IsNew => PositionRequiredSkillID == 0;

        public override int GetIdentity()
        {
            return PositionRequiredSkillID;
        }
    }

}
