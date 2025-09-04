using DocumentFormat.OpenXml.Spreadsheet;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.BaseClasses;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.BusinessLogic.CareerPathManagement;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.AspNetCore.Mvc;
using static EmployeeCoPilot.BusinessLogic.BaseClasses.CacheServiceHelper;

namespace EmployeeCoPilot.API.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class CareerPathController : BaseApiController
{
    public CareerPathController(ApplicationUIManager applicationUIManager,
     UIContent uIContent,
     CacheService cacheService) : base(applicationUIManager, uIContent, cacheService)
    {

    }

    [HttpPost(Name = "GetHierarchyTree")]
    public IActionResult GetHierarchyTree(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.CAREER_PATH, null, null) as OrganizationSectorBusinessLogic)
        {
            var applicationFormComponent = GetFormComponnetById(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults, uiRenderContainer.ApplicationFormComponentId) as ApplicationFormComponent;

            var hierarchyTree = new BaseEntityList();
            hierarchyTree.List = businessEntityLogic.GetOrganizationHierarchyTree(businessEntityLogic.Context);

            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), ObjectsContants.CAREER_PATH, hierarchyTree,true);
        }

        return Ok(_uIContent);
    }


    [HttpPost(Name = "GetPositions")]
    public IActionResult GetPositions(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.ORGANIZATION_POSITION, null, null) as OrganizationPositionBusinessLogic)
        {
            var applicationFormBusinessLogic = new ApplicationFormBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            ApplicationForm applicationForm = applicationFormBusinessLogic.GetByFormCode(ObjectsContants.CAREER_PATH, _applicationUIManager.CurrentUserAccount.UserAccountID);
            ApplicationFormComponentBusinessLogic applicationFormComponentBusinessLogic   = new ApplicationFormComponentBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            ApplicationFormComponent applicationFormComponent = applicationFormComponentBusinessLogic.GetByComponentUniqueID(applicationForm.ApplicationFormID, "divCarrerPathPositions", _applicationUIManager.CurrentUserAccount.UserAccountID);

            var positions = new BaseEntityList();
            var careerPathId = string.Empty;
            if (uiRenderContainer.ObjectId != string.Empty)
            {
                careerPathId = uiRenderContainer.ObjectId;

                positions.List = businessEntityLogic.GetByCareerPathID(int.Parse(careerPathId), CurrentUserAccount.UserAccountID);
            }
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), applicationForm.FormCode, positions, true);

            _uIContent.SuccessCallbackFunction = uiRenderContainer.SuccessCallbackFunction!;
            _uIContent.ObjectId = uiRenderContainer.ObjectId!;
            _uIContent.ApplicationFormComponentId = uiRenderContainer.ApplicationFormComponentId;
        }

        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetPositionRequiredSkills")]
    public IActionResult GetPositionRequiredSkills(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.POSITION_REQUIRED_SKILL, null, null) as PositionRequiredSkillBusinessLogic)
        {
            var applicationFormBusinessLogic = new ApplicationFormBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            ApplicationForm applicationForm = applicationFormBusinessLogic.GetByFormCode(ObjectsContants.CAREER_PATH, _applicationUIManager.CurrentUserAccount.UserAccountID);
            ApplicationFormComponentBusinessLogic applicationFormComponentBusinessLogic = new ApplicationFormComponentBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            ApplicationFormComponent applicationFormComponent = applicationFormComponentBusinessLogic.GetByComponentUniqueID(applicationForm.ApplicationFormID, "divPositionRequiredSkills", _applicationUIManager.CurrentUserAccount.UserAccountID);

            var skills = new BaseEntityList();

            string positionId =   string.Empty; ;
            if (uiRenderContainer.ObjectId != string.Empty)
            {
                positionId = uiRenderContainer.ObjectId;
                skills.List = businessEntityLogic.GetByPositionID(int.Parse(positionId), CurrentUserAccount.UserAccountID);
            }
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), applicationForm.FormCode, skills, true);

            _uIContent.SuccessCallbackFunction = uiRenderContainer.SuccessCallbackFunction!;
            _uIContent.ObjectId = uiRenderContainer.ObjectId!;
            _uIContent.ApplicationFormComponentId = uiRenderContainer.ApplicationFormComponentId;
        }

        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetPositionTrainingPrograms")]
    public IActionResult GetPositionTrainingPrograms(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.POSITION_TRAINING_PROGRAM, null, null) as PositionTrainingProgramBusinessLogic)
        {
            var applicationFormBusinessLogic = new ApplicationFormBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            ApplicationForm applicationForm = applicationFormBusinessLogic.GetByFormCode(ObjectsContants.CAREER_PATH, _applicationUIManager.CurrentUserAccount.UserAccountID);
            ApplicationFormComponentBusinessLogic applicationFormComponentBusinessLogic = new ApplicationFormComponentBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            ApplicationFormComponent applicationFormComponent = applicationFormComponentBusinessLogic.GetByComponentUniqueID(applicationForm.ApplicationFormID, "divPositionTrainingProgramsComponent", _applicationUIManager.CurrentUserAccount.UserAccountID);

            var programs = new BaseEntityList();
            string positionId = string.Empty; ;
            if (uiRenderContainer.ObjectId != string.Empty)
            {
                positionId = uiRenderContainer.ObjectId;
                programs.List = businessEntityLogic.GetByPositionID(int.Parse(positionId), CurrentUserAccount.UserAccountID);
            }
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), applicationForm.FormCode, programs, true);

            _uIContent.SuccessCallbackFunction = uiRenderContainer.SuccessCallbackFunction!;
            _uIContent.ObjectId = uiRenderContainer.ObjectId!;
            _uIContent.ApplicationFormComponentId = uiRenderContainer.ApplicationFormComponentId;

        }

        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetPositionLeadershipCompetencies")]
    public IActionResult GetPositionLeadershipCompetencies(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.POSITION_LEADERSHIP_COMPETENCY, null, null) as PositionLeadershipCompetencyBusinessLogic)
        {
            var applicationFormBusinessLogic = new ApplicationFormBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            ApplicationForm applicationForm = applicationFormBusinessLogic.GetByFormCode(ObjectsContants.CAREER_PATH, _applicationUIManager.CurrentUserAccount.UserAccountID);
            ApplicationFormComponentBusinessLogic applicationFormComponentBusinessLogic = new ApplicationFormComponentBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            ApplicationFormComponent applicationFormComponent = applicationFormComponentBusinessLogic.GetByComponentUniqueID(applicationForm.ApplicationFormID, "divPositionBehavioralCompetenciesComponent", _applicationUIManager.CurrentUserAccount.UserAccountID);

            var competencies = new BaseEntityList();

            string positionId = string.Empty; ;
            if (uiRenderContainer.ObjectId != string.Empty)
            {
                positionId = uiRenderContainer.ObjectId;
                competencies.List = businessEntityLogic.GetByPositionID(int.Parse(positionId), CurrentUserAccount.UserAccountID);
            }
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), applicationForm.FormCode, competencies, true);

            _uIContent.SuccessCallbackFunction = uiRenderContainer.SuccessCallbackFunction!;
            _uIContent.ObjectId = uiRenderContainer.ObjectId!;
            _uIContent.ApplicationFormComponentId = uiRenderContainer.ApplicationFormComponentId;

        }

        return Ok(_uIContent);
    }

    [HttpPost(Name = "GetPositionBehavioralCompetencies")]
    public IActionResult GetPositionBehavioralCompetencies(UIRenderContainer uiRenderContainer)
    {
        BusinessEntitiesFactoryEngine businessEntitiesFactory = new BusinessEntitiesFactoryEngine();

        using (var businessEntityLogic = businessEntitiesFactory.GetBusinessEntityFactory(ObjectsContants.POSITION_BEHAVIORAL_COMPETENCY, null, null) as PositionBehavioralCompetencyBusinessLogic)
        {
            var applicationFormBusinessLogic = new ApplicationFormBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);

            ApplicationForm applicationForm = applicationFormBusinessLogic.GetByFormCode(ObjectsContants.CAREER_PATH, _applicationUIManager.CurrentUserAccount.UserAccountID);
            ApplicationFormComponentBusinessLogic applicationFormComponentBusinessLogic = new ApplicationFormComponentBusinessLogic(businessEntityLogic.Context, businessEntityLogic.BusinessValidationResults);
            ApplicationFormComponent applicationFormComponent = applicationFormComponentBusinessLogic.GetByComponentUniqueID(applicationForm.ApplicationFormID, "divPositionLeadershipCompetenciesComponent", _applicationUIManager.CurrentUserAccount.UserAccountID);

            var competencies = new BaseEntityList();

            string positionId = string.Empty; ;
            if (uiRenderContainer.ObjectId != string.Empty)
            {
                positionId = uiRenderContainer.ObjectId;
                competencies.List = businessEntityLogic.GetByPositionID(int.Parse(positionId), CurrentUserAccount.UserAccountID);
            }
            _uIContent.HTML = _applicationUIManager.PopulateHTMLData(_applicationUIManager.LoadHTML(applicationFormComponent.EditHTML), applicationForm.FormCode, competencies, true);

            _uIContent.SuccessCallbackFunction = uiRenderContainer.SuccessCallbackFunction!;
            _uIContent.ObjectId = uiRenderContainer.ObjectId!;
            _uIContent.ApplicationFormComponentId = uiRenderContainer.ApplicationFormComponentId;

        }

        return Ok(_uIContent);
    }

}
