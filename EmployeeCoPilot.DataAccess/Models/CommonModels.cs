using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeCoPilot.DataAccess.Models
{
    internal class CommonModels
    {
    }

    public class BaseRequestMessage
    {
        public string CommonRequestMessage { get; set; }

        public string? ClientId { get; set; }
    }
    public class QueryChartUIBuilderRequest : BaseRequestMessage
    {
        public string QueryCode { get; set; }

        public string GroupByCode { get; set; }

        public string AggByCode { get; set; }

        public Dictionary<string, string>? FiltersData { get; set; }

        public List<CardFilter> Filters { get; set; }
    }

    public class BaseResponseMessage
    {
        public string CommonResponseMessage { get; set; }
    }

    public class OrderContainerRequest : BaseRequestMessage
    {
        public string OrderExpression { get; set; }
        public string OrderCode { get; set; }

        public string ParentOrderExpression { get; set; }

        public UserAccount? OperatingUserAccount { get; set; }
    }

    public class AggregationsByGroupByCodeRequest : BaseRequestMessage
    {
        public string GroupByCode { get; set; }
        public string CardCode { get; set; }

        public string OrderId { get; set; }
    }

    public class FormInitialization : BaseRequestMessage
    {
        public string FormCode { get; set; }

        public string? ObjectID { get; set; }

        public string? AdditionalData { get; set; }
    }

    public class UserAccountProfile
    {
        public string Username { get; set; }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }
    }

    public class UIRenderContainer
    {
        public int ApplicationFormComponentId { get; set; }

        public string? ObjectId { get; set; }
        public string? ActionControlId { get; set; }

        public string? FormEncoder { get; set; }

        public string? AdditionalData { get; set; }

        public string? CallerFormEncoder { get; set; }

        public string? SuccessCallbackFunction { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public List<ComponentContent>? ComponentContents { get; set; }

        public List<FileContent>? Files { get; set; }

        public List<SearchCriteria>? SearchCriterias { get; set; }
    }

    public class UIContent
    {
        public string FormEncoder { get; set; }
        public string HTML { get; set; }

        public int ApplicationFormComponentId { get; set; }

        public string Actions { get; set; }
        public string CallbackURL { get; set; }

        public string SuccessCallbackFunction { get; set; }

        public string FailureCallbackFunction { get; set; }

        public string CallbackFunction { get; set; }

        public List<BusinessValidationResult> BusinessValidations { get; set; }
        public List<ControlValidation> ControlsValidations { get; set; } = new();

        public List<SearchCriteria> SearchCriteria { get; set; }

        public string ActionControlId { get; set; }

        public string ObjectId { get; set; }

        public string NextActionEncoder { get; set; }

        public object BusinessObject { get; set; }

    }

    public class FormContent : UIRenderContainer
    {
        public string FormEncoder { get; set; }

    }

    public class ControlValidation
    {
        public string ControlId { get; set; }

        public string ValidationText { get; set; }

    }

    public class SearchCriteria
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class ComponentContent
    {
        public string ComponentUnqiueId { get; set; }
        public List<ControlContent> ControlContents { get; set; }
    }

    public class ControlContent
    {
        public string? ControlId { get; set; }
        public string Content { get; set; }

        public string? PropertyName { get; set; }
    }

    public class FileContent
    {
        public string Name { get; set; }

        public string Content { get; set; }
    }

    public class CardBuilderRequest : BaseRequestMessage
    {
        public string CardCode { get; set; }

        public List<CardFilter> FiltersData { get; set; }

        public string? FiltersToHide { get; set; }

        public string? GroupByCode { get; set; }

        public string? AggByCode { get; set; }

        public string? OrderDefinition { get; set; }

        public string? OrderExpression { get; set; }

        public UserAccount? OperatingUserAccount { get; set; }
    }

    public class CardFilter : BaseRequestMessage
    {
        public string FilterCode { get; set; }

        public string FilterValue { get; set; }
    }

    public class ChartRenderer
    {
        public string ChartType { get; set; }

        public List<string> Columns { get; set; }

        public Dictionary<string, List<float>> Data { get; set; }
    }


    public class ChartUIBuilderResponse : BaseResponseMessage
    {
        public string QueryCode { get; set; }

        public ChartRenderer ChartRendererOptions { get; set; }
    }

    public partial class ListContainer : BaseEntity
    {
        public override bool IsNew { get { return false; } }

        public int TotalCount { get; set; }
        public int PageSize { get; set; }
        public int CurrentPageIndex { get; set; }

        public List<BaseEntity> List { get; set; }

        public override int GetIdentity()
        {
            return 0;
        }
    }

    public class CardBuilderResponse : BaseResponseMessage
    {
        public string CardHTML { get; set; }
    }

    public class HTMLBuilderResponse
    {
        public string GeneratedQueryStatement { get; set; }
        public BarChartCardBuilderResponse BarChartCardBuilderResponse { get; set; }
    }

    public class BarChartCardBuilderResponse : CardBuilderResponse
    {
        public List<BarChartSeriesData> ChartSeries { get; set; }

        public List<string> Categories { get; set; }

        public bool Stacked { get; set; }

        public bool Horizontal { get; set; }

        public string OrderId { get; set; }

    }

    public class BarChartSeriesData
    {
        public string Name { get; set; }

        public List<float> Data { get; set; }
    }
}
