namespace EmployeeCoPilot.DataAccess.Models.CareerPathsManagement
{
    public class PositionTrainingProgram : BaseEntity
    {
        public PositionTrainingProgram() : base() { }

        public int PositionTrainingProgramID { get; set; }

        public int OrganizationPositionID { get; set; }
        public string ProgramNameArabic { get; set; }
        public string ProgramNameEnglish { get; set; }

        public override bool IsNew => PositionTrainingProgramID == 0;

        public override int GetIdentity()
        {
            return PositionTrainingProgramID;
        }
    }

}
