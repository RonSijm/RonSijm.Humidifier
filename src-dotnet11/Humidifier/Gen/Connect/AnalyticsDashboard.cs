namespace Humidifier.Connect
{
    using global::System.Collections.Generic;
    using AnalyticsDashboardTypes;

    public class AnalyticsDashboard : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveStatus, IHaveConnectAnalyticsDashboardTypesDashboardFilterCriteriaFilters, IHaveDescription, IHaveListOfConnectAnalyticsDashboardTypesDashboardWidgetWidgets, IHaveOwnerId, IHaveInstanceArn, IHaveTemplateVersion_Integer, IHaveTemplateType, IHaveListOfConnectAnalyticsDashboardTypesDataSegmentDataSegments, IHaveListOfConnectAnalyticsDashboardTypesFilterOptionFilterOptions, IHaveName
    {
        public class Attributes
        {
            public static string CreatedTime =  "CreatedTime" ;
            public static string CreatedUser =  "CreatedUser" ;
            public static string LastModifiedTime =  "LastModifiedTime" ;
            public static string DashboardId =  "DashboardId" ;
            public static string DashboardArn =  "DashboardArn" ;
            public static string LastModifiedRegion =  "LastModifiedRegion" ;
            public static string LastModifiedUser =  "LastModifiedUser" ;
        }

        public override string AWSTypeName { get => AWS.Connect.AnalyticsDashboard; }

        /// <summary>
        /// Status
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticsdashboard.html#cfn-connect-analyticsdashboard-status
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? Status { get; set; }
        /// <summary>
        /// Filters
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticsdashboard.html#cfn-connect-analyticsdashboard-filters
        /// Required: False
        /// UpdateType: Mutable
        /// Type: DashboardFilterCriteria
        /// </summary>
        public Union<Humidifier.Connect.AnalyticsDashboardTypes.DashboardFilterCriteria, BaseFunction>? Filters { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticsdashboard.html#cfn-connect-analyticsdashboard-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }

        /// <summary>
        /// Widgets
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticsdashboard.html#cfn-connect-analyticsdashboard-widgets
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: DashboardWidget
        /// </summary>
        [Required]
        public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.DashboardWidget>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.DashboardWidget, BaseFunction>>, BaseFunction>? Widgets { get; set; }
        /// <summary>
        /// OwnerId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticsdashboard.html#cfn-connect-analyticsdashboard-ownerid
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? OwnerId { get; set; }

        /// <summary>
        /// InstanceArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticsdashboard.html#cfn-connect-analyticsdashboard-instancearn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? InstanceArn { get; set; }
        /// <summary>
        /// TemplateVersion
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticsdashboard.html#cfn-connect-analyticsdashboard-templateversion
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? TemplateVersion { get; set; }
        /// <summary>
        /// TemplateType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticsdashboard.html#cfn-connect-analyticsdashboard-templatetype
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? TemplateType { get; set; }

        /// <summary>
        /// DataSegments
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticsdashboard.html#cfn-connect-analyticsdashboard-datasegments
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: DataSegment
        /// </summary>
        [Required]
        public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.DataSegment>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.DataSegment, BaseFunction>>, BaseFunction>? DataSegments { get; set; }
        /// <summary>
        /// FilterOptions
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticsdashboard.html#cfn-connect-analyticsdashboard-filteroptions
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: FilterOption
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.FilterOption>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.FilterOption, BaseFunction>>, BaseFunction>? FilterOptions { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticsdashboard.html#cfn-connect-analyticsdashboard-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace AnalyticsDashboardTypes
    {
        public class BooleanCondition : Humidifier.Base.BaseSubResource, IHaveComparison, IHaveKey
        {
            /// <summary>
            /// Comparison
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-booleancondition.html#cfn-connect-analyticsdashboard-booleancondition-comparison
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Comparison { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-booleancondition.html#cfn-connect-analyticsdashboard-booleancondition-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
        }

        public class CreatedByInfo : Humidifier.Base.BaseSubResource, IHaveAWSIdentityArn, IHaveConnectUserArn
        {
            /// <summary>
            /// AWSIdentityArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-createdbyinfo.html#cfn-connect-analyticsdashboard-createdbyinfo-awsidentityarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AWSIdentityArn { get; set; }
            /// <summary>
            /// ConnectUserArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-createdbyinfo.html#cfn-connect-analyticsdashboard-createdbyinfo-connectuserarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ConnectUserArn { get; set; }
        }

        public class DashboardFilterCriteria : Humidifier.Base.BaseSubResource, IHaveListOfConnectAnalyticsDashboardTypesDashboardFilterCriteriaAndConditions, IHaveListOfConnectAnalyticsDashboardTypesDashboardFilterCriteriaOrConditions, IHaveConnectAnalyticsDashboardTypesBooleanConditionBooleanCondition, IHaveConnectAnalyticsDashboardTypesNumberConditionNumberCondition, IHaveConnectAnalyticsDashboardTypesStringConditionStringCondition
        {
            /// <summary>
            /// AndConditions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardfiltercriteria.html#cfn-connect-analyticsdashboard-dashboardfiltercriteria-andconditions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: DashboardFilterCriteria
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.DashboardFilterCriteria>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.DashboardFilterCriteria, BaseFunction>>, BaseFunction>? AndConditions { get; set; }
            /// <summary>
            /// OrConditions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardfiltercriteria.html#cfn-connect-analyticsdashboard-dashboardfiltercriteria-orconditions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: DashboardFilterCriteria
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.DashboardFilterCriteria>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.DashboardFilterCriteria, BaseFunction>>, BaseFunction>? OrConditions { get; set; }
            /// <summary>
            /// BooleanCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardfiltercriteria.html#cfn-connect-analyticsdashboard-dashboardfiltercriteria-booleancondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: BooleanCondition
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.BooleanCondition, BaseFunction>? BooleanCondition { get; set; }
            /// <summary>
            /// NumberCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardfiltercriteria.html#cfn-connect-analyticsdashboard-dashboardfiltercriteria-numbercondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: NumberCondition
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.NumberCondition, BaseFunction>? NumberCondition { get; set; }
            /// <summary>
            /// StringCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardfiltercriteria.html#cfn-connect-analyticsdashboard-dashboardfiltercriteria-stringcondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: StringCondition
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition, BaseFunction>? StringCondition { get; set; }
        }

        public class DashboardWidget : Humidifier.Base.BaseSubResource, IHaveDescription, IHaveConnectAnalyticsDashboardTypesMetricConfigurationMetricConfiguration, IHaveTemplateVersion_Integer, IHaveOverrides, IHaveId, IHaveTemplateType, IHaveRefId, IHavePresentation, IHaveListOfConnectAnalyticsDashboardTypesFilterOptionFilterOptions, IHaveName
        {
            /// <summary>
            /// Description
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardwidget.html#cfn-connect-analyticsdashboard-dashboardwidget-description
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Description { get; set; }
            /// <summary>
            /// MetricConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardwidget.html#cfn-connect-analyticsdashboard-dashboardwidget-metricconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MetricConfiguration
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration, BaseFunction>? MetricConfiguration { get; set; }
            /// <summary>
            /// TemplateVersion
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardwidget.html#cfn-connect-analyticsdashboard-dashboardwidget-templateversion
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? TemplateVersion { get; set; }
            /// <summary>
            /// Overrides
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardwidget.html#cfn-connect-analyticsdashboard-dashboardwidget-overrides
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Overrides { get; set; }
            /// <summary>
            /// Id
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardwidget.html#cfn-connect-analyticsdashboard-dashboardwidget-id
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Id { get; set; }
            /// <summary>
            /// TemplateType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardwidget.html#cfn-connect-analyticsdashboard-dashboardwidget-templatetype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TemplateType { get; set; }
            /// <summary>
            /// RefId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardwidget.html#cfn-connect-analyticsdashboard-dashboardwidget-refid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RefId { get; set; }
            /// <summary>
            /// Presentation
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardwidget.html#cfn-connect-analyticsdashboard-dashboardwidget-presentation
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Presentation { get; set; }
            /// <summary>
            /// FilterOptions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardwidget.html#cfn-connect-analyticsdashboard-dashboardwidget-filteroptions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: FilterOption
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.FilterOption>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.FilterOption, BaseFunction>>, BaseFunction>? FilterOptions { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-dashboardwidget.html#cfn-connect-analyticsdashboard-dashboardwidget-name
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Name { get; set; }
        }

        public class DataSegment : Humidifier.Base.BaseSubResource, IHaveConnectAnalyticsDashboardTypesTimeRangeTimeRange, IHaveConnectAnalyticsDashboardTypesDataSegmentFilterCriteriaFilters, IHaveId
        {
            /// <summary>
            /// TimeRange
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-datasegment.html#cfn-connect-analyticsdashboard-datasegment-timerange
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TimeRange
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange, BaseFunction>? TimeRange { get; set; }
            /// <summary>
            /// Filters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-datasegment.html#cfn-connect-analyticsdashboard-datasegment-filters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DataSegmentFilterCriteria
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria, BaseFunction>? Filters { get; set; }
            /// <summary>
            /// Id
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-datasegment.html#cfn-connect-analyticsdashboard-datasegment-id
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Id { get; set; }
        }

        public class DataSegmentFilterCriteria : Humidifier.Base.BaseSubResource, IHaveListOfConnectAnalyticsDashboardTypesStringFilterCriteriaAndConditions, IHaveConnectAnalyticsDashboardTypesStringConditionStringCondition
        {
            /// <summary>
            /// AndConditions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-datasegmentfiltercriteria.html#cfn-connect-analyticsdashboard-datasegmentfiltercriteria-andconditions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: StringFilterCriteria
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.StringFilterCriteria>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.StringFilterCriteria, BaseFunction>>, BaseFunction>? AndConditions { get; set; }
            /// <summary>
            /// StringCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-datasegmentfiltercriteria.html#cfn-connect-analyticsdashboard-datasegmentfiltercriteria-stringcondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: StringCondition
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition, BaseFunction>? StringCondition { get; set; }
        }

        public class FilterCriteria : Humidifier.Base.BaseSubResource, IHaveConnectAnalyticsDashboardTypesMetricConditionMetricCondition, IHaveListOfConnectAnalyticsDashboardTypesFilterCriteriaOrConditions, IHaveConnectAnalyticsDashboardTypesBooleanConditionBooleanCondition, IHaveListOfConnectAnalyticsDashboardTypesFilterCriteriaAndConditions, IHaveConnectAnalyticsDashboardTypesTagConditionTagCondition, IHaveConnectAnalyticsDashboardTypesNumberConditionNumberCondition, IHaveConnectAnalyticsDashboardTypesStringConditionStringCondition
        {
            /// <summary>
            /// MetricCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-filtercriteria.html#cfn-connect-analyticsdashboard-filtercriteria-metriccondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MetricCondition
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.MetricCondition, BaseFunction>? MetricCondition { get; set; }
            /// <summary>
            /// OrConditions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-filtercriteria.html#cfn-connect-analyticsdashboard-filtercriteria-orconditions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: FilterCriteria
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.FilterCriteria>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.FilterCriteria, BaseFunction>>, BaseFunction>? OrConditions { get; set; }
            /// <summary>
            /// BooleanCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-filtercriteria.html#cfn-connect-analyticsdashboard-filtercriteria-booleancondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: BooleanCondition
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.BooleanCondition, BaseFunction>? BooleanCondition { get; set; }
            /// <summary>
            /// AndConditions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-filtercriteria.html#cfn-connect-analyticsdashboard-filtercriteria-andconditions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: FilterCriteria
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.FilterCriteria>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.FilterCriteria, BaseFunction>>, BaseFunction>? AndConditions { get; set; }
            /// <summary>
            /// TagCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-filtercriteria.html#cfn-connect-analyticsdashboard-filtercriteria-tagcondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TagCondition
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.TagCondition, BaseFunction>? TagCondition { get; set; }
            /// <summary>
            /// NumberCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-filtercriteria.html#cfn-connect-analyticsdashboard-filtercriteria-numbercondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: NumberCondition
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.NumberCondition, BaseFunction>? NumberCondition { get; set; }
            /// <summary>
            /// StringCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-filtercriteria.html#cfn-connect-analyticsdashboard-filtercriteria-stringcondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: StringCondition
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition, BaseFunction>? StringCondition { get; set; }
        }

        public class FilterOption : Humidifier.Base.BaseSubResource, IHaveId
        {
            /// <summary>
            /// Id
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-filteroption.html#cfn-connect-analyticsdashboard-filteroption-id
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Id { get; set; }
        }

        public class Grouping : Humidifier.Base.BaseSubResource, IHaveId, IHaveDisplayProperties
        {
            /// <summary>
            /// Id
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-grouping.html#cfn-connect-analyticsdashboard-grouping-id
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Id { get; set; }
            /// <summary>
            /// DisplayProperties
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-grouping.html#cfn-connect-analyticsdashboard-grouping-displayproperties
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DisplayProperties { get; set; }
        }

        public class MetricCondition : Humidifier.Base.BaseSubResource, IHaveMetricAlias, IHaveComparison, IHaveDoubleListOfValues
        {
            /// <summary>
            /// MetricAlias
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metriccondition.html#cfn-connect-analyticsdashboard-metriccondition-metricalias
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MetricAlias { get; set; }
            /// <summary>
            /// Comparison
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metriccondition.html#cfn-connect-analyticsdashboard-metriccondition-comparison
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Comparison { get; set; }
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metriccondition.html#cfn-connect-analyticsdashboard-metriccondition-values
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: Double
            /// </summary>
            public Union<IReadOnlyList<double>, IReadOnlyList<Union<double, BaseFunction>>, BaseFunction>? Values { get; set; }
        }

        public class MetricConfiguration : Humidifier.Base.BaseSubResource, IHaveListOfConnectAnalyticsDashboardTypesWidgetMetricMetrics, IHaveConnectAnalyticsDashboardTypesFilterCriteriaFilters, IHaveDefaultResourceType, IHaveListOfConnectAnalyticsDashboardTypesGroupingGroupings, IHaveConnectAnalyticsDashboardTypesSortOrderSortOrder, IHaveConnectAnalyticsDashboardTypesMetricConfigurationOverridesOverrides, IHaveListOfConnectAnalyticsDashboardTypesDataSegmentDataSegments
        {
            /// <summary>
            /// Metrics
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricconfiguration.html#cfn-connect-analyticsdashboard-metricconfiguration-metrics
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: WidgetMetric
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.WidgetMetric>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.WidgetMetric, BaseFunction>>, BaseFunction>? Metrics { get; set; }
            /// <summary>
            /// Filters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricconfiguration.html#cfn-connect-analyticsdashboard-metricconfiguration-filters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: FilterCriteria
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.FilterCriteria, BaseFunction>? Filters { get; set; }
            /// <summary>
            /// DefaultResourceType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricconfiguration.html#cfn-connect-analyticsdashboard-metricconfiguration-defaultresourcetype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DefaultResourceType { get; set; }
            /// <summary>
            /// Groupings
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricconfiguration.html#cfn-connect-analyticsdashboard-metricconfiguration-groupings
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: Grouping
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.Grouping>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.Grouping, BaseFunction>>, BaseFunction>? Groupings { get; set; }
            /// <summary>
            /// SortOrder
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricconfiguration.html#cfn-connect-analyticsdashboard-metricconfiguration-sortorder
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SortOrder
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.SortOrder, BaseFunction>? SortOrder { get; set; }
            /// <summary>
            /// Overrides
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricconfiguration.html#cfn-connect-analyticsdashboard-metricconfiguration-overrides
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MetricConfigurationOverrides
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfigurationOverrides, BaseFunction>? Overrides { get; set; }
            /// <summary>
            /// DataSegments
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricconfiguration.html#cfn-connect-analyticsdashboard-metricconfiguration-datasegments
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: DataSegment
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.DataSegment>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.DataSegment, BaseFunction>>, BaseFunction>? DataSegments { get; set; }
        }

        public class MetricConfigurationOverrides : Humidifier.Base.BaseSubResource, IHaveConnectAnalyticsDashboardTypesFilterCriteriaFilters, IHaveConnectAnalyticsDashboardTypesSortOrderSortOrder
        {
            /// <summary>
            /// Filters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricconfigurationoverrides.html#cfn-connect-analyticsdashboard-metricconfigurationoverrides-filters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: FilterCriteria
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.FilterCriteria, BaseFunction>? Filters { get; set; }
            /// <summary>
            /// SortOrder
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricconfigurationoverrides.html#cfn-connect-analyticsdashboard-metricconfigurationoverrides-sortorder
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SortOrder
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.SortOrder, BaseFunction>? SortOrder { get; set; }
        }

        public class MetricDefinition : Humidifier.Base.BaseSubResource, IHaveMetricId, IHaveListOfConnectAnalyticsDashboardTypesMetricExpressionComponentMetricExpressionComponents, IHaveListOfConnectAnalyticsDashboardTypesMetricThresholdThresholds, IHaveSegmentId, IHaveAlias, IHaveListOfConnectAnalyticsDashboardTypesMetricFilterV2MetricFilters, IHaveMetricExpression
        {
            /// <summary>
            /// MetricId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricdefinition.html#cfn-connect-analyticsdashboard-metricdefinition-metricid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MetricId { get; set; }
            /// <summary>
            /// MetricExpressionComponents
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricdefinition.html#cfn-connect-analyticsdashboard-metricdefinition-metricexpressioncomponents
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: MetricExpressionComponent
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.MetricExpressionComponent>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.MetricExpressionComponent, BaseFunction>>, BaseFunction>? MetricExpressionComponents { get; set; }
            /// <summary>
            /// Thresholds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricdefinition.html#cfn-connect-analyticsdashboard-metricdefinition-thresholds
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: MetricThreshold
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.MetricThreshold>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.MetricThreshold, BaseFunction>>, BaseFunction>? Thresholds { get; set; }
            /// <summary>
            /// SegmentId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricdefinition.html#cfn-connect-analyticsdashboard-metricdefinition-segmentid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SegmentId { get; set; }
            /// <summary>
            /// Alias
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricdefinition.html#cfn-connect-analyticsdashboard-metricdefinition-alias
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Alias { get; set; }
            /// <summary>
            /// MetricFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricdefinition.html#cfn-connect-analyticsdashboard-metricdefinition-metricfilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: MetricFilterV2
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.MetricFilterV2>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.MetricFilterV2, BaseFunction>>, BaseFunction>? MetricFilters { get; set; }
            /// <summary>
            /// MetricExpression
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricdefinition.html#cfn-connect-analyticsdashboard-metricdefinition-metricexpression
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MetricExpression { get; set; }
        }

        public class MetricExpressionComponent : Humidifier.Base.BaseSubResource, IHaveMetricId, IHaveSegmentId, IHaveAlias, IHaveDropLastGrouping_Boolean
        {
            /// <summary>
            /// MetricId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricexpressioncomponent.html#cfn-connect-analyticsdashboard-metricexpressioncomponent-metricid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MetricId { get; set; }
            /// <summary>
            /// SegmentId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricexpressioncomponent.html#cfn-connect-analyticsdashboard-metricexpressioncomponent-segmentid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SegmentId { get; set; }
            /// <summary>
            /// Alias
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricexpressioncomponent.html#cfn-connect-analyticsdashboard-metricexpressioncomponent-alias
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Alias { get; set; }
            /// <summary>
            /// DropLastGrouping
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricexpressioncomponent.html#cfn-connect-analyticsdashboard-metricexpressioncomponent-droplastgrouping
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? DropLastGrouping { get; set; }
        }

        public class MetricFilterV2 : Humidifier.Base.BaseSubResource, IHaveMetricFilterKey, IHaveStringListOfMetricFilterValues, IHaveNegate_Boolean
        {
            /// <summary>
            /// MetricFilterKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricfilterv2.html#cfn-connect-analyticsdashboard-metricfilterv2-metricfilterkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MetricFilterKey { get; set; }
            /// <summary>
            /// MetricFilterValues
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricfilterv2.html#cfn-connect-analyticsdashboard-metricfilterv2-metricfiltervalues
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? MetricFilterValues { get; set; }
            /// <summary>
            /// Negate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricfilterv2.html#cfn-connect-analyticsdashboard-metricfilterv2-negate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? Negate { get; set; }
        }

        public class MetricThreshold : Humidifier.Base.BaseSubResource, IHaveComparison, IHaveThresholdValue_Double, IHaveUnit
        {
            /// <summary>
            /// Comparison
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricthreshold.html#cfn-connect-analyticsdashboard-metricthreshold-comparison
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Comparison { get; set; }
            /// <summary>
            /// ThresholdValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricthreshold.html#cfn-connect-analyticsdashboard-metricthreshold-thresholdvalue
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Double
            /// </summary>
            public Union<double, BaseFunction>? ThresholdValue { get; set; }
            /// <summary>
            /// Unit
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-metricthreshold.html#cfn-connect-analyticsdashboard-metricthreshold-unit
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Unit { get; set; }
        }

        public class NumberCondition : Humidifier.Base.BaseSubResource, IHaveDoubleListOfValues, IHaveUnit, IHaveComparison, IHaveKey, IHaveFilterKeyType
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-numbercondition.html#cfn-connect-analyticsdashboard-numbercondition-values
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: Double
            /// </summary>
            public Union<IReadOnlyList<double>, IReadOnlyList<Union<double, BaseFunction>>, BaseFunction>? Values { get; set; }
            /// <summary>
            /// Unit
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-numbercondition.html#cfn-connect-analyticsdashboard-numbercondition-unit
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Unit { get; set; }
            /// <summary>
            /// Comparison
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-numbercondition.html#cfn-connect-analyticsdashboard-numbercondition-comparison
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Comparison { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-numbercondition.html#cfn-connect-analyticsdashboard-numbercondition-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
            /// <summary>
            /// FilterKeyType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-numbercondition.html#cfn-connect-analyticsdashboard-numbercondition-filterkeytype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? FilterKeyType { get; set; }
        }

        public class SortOrder : Humidifier.Base.BaseSubResource, IHaveMetricAlias, IHaveDirection
        {
            /// <summary>
            /// MetricAlias
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-sortorder.html#cfn-connect-analyticsdashboard-sortorder-metricalias
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MetricAlias { get; set; }
            /// <summary>
            /// Direction
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-sortorder.html#cfn-connect-analyticsdashboard-sortorder-direction
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Direction { get; set; }
        }

        public class StringCondition : Humidifier.Base.BaseSubResource, IHaveStringListOfValues, IHaveComparison, IHaveKey, IHaveFilterKeyType
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-stringcondition.html#cfn-connect-analyticsdashboard-stringcondition-values
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Values { get; set; }
            /// <summary>
            /// Comparison
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-stringcondition.html#cfn-connect-analyticsdashboard-stringcondition-comparison
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Comparison { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-stringcondition.html#cfn-connect-analyticsdashboard-stringcondition-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
            /// <summary>
            /// FilterKeyType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-stringcondition.html#cfn-connect-analyticsdashboard-stringcondition-filterkeytype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? FilterKeyType { get; set; }
        }

        public class StringFilterCriteria : Humidifier.Base.BaseSubResource, IHaveConnectAnalyticsDashboardTypesStringConditionStringCondition
        {
            /// <summary>
            /// StringCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-stringfiltercriteria.html#cfn-connect-analyticsdashboard-stringfiltercriteria-stringcondition
            /// Required: True
            /// UpdateType: Mutable
            /// Type: StringCondition
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition, BaseFunction>? StringCondition { get; set; }
        }

        public class TagCondition : Humidifier.Base.BaseSubResource, IHaveListOfConnectAnalyticsDashboardTypesTagFilterValueValues, IHaveResourceType
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-tagcondition.html#cfn-connect-analyticsdashboard-tagcondition-values
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: TagFilterValue
            /// </summary>
            public Union<IReadOnlyList<Humidifier.Connect.AnalyticsDashboardTypes.TagFilterValue>, IReadOnlyList<Union<Humidifier.Connect.AnalyticsDashboardTypes.TagFilterValue, BaseFunction>>, BaseFunction>? Values { get; set; }
            /// <summary>
            /// ResourceType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-tagcondition.html#cfn-connect-analyticsdashboard-tagcondition-resourcetype
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ResourceType { get; set; }
        }

        public class TagFilterValue : Humidifier.Base.BaseSubResource, IHaveValue, IHaveKey
        {
            /// <summary>
            /// Value
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-tagfiltervalue.html#cfn-connect-analyticsdashboard-tagfiltervalue-value
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Value { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-tagfiltervalue.html#cfn-connect-analyticsdashboard-tagfiltervalue-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
        }

        public class TimeRange : Humidifier.Base.BaseSubResource, IHaveTimezone, IHaveStart, IHaveEnd
        {
            /// <summary>
            /// Timezone
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-timerange.html#cfn-connect-analyticsdashboard-timerange-timezone
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Timezone { get; set; }
            /// <summary>
            /// Start
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-timerange.html#cfn-connect-analyticsdashboard-timerange-start
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Start { get; set; }
            /// <summary>
            /// End
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-timerange.html#cfn-connect-analyticsdashboard-timerange-end
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? End { get; set; }
        }

        public class WidgetMetric : Humidifier.Base.BaseSubResource, IHaveConnectAnalyticsDashboardTypesMetricDefinitionMetricDefinition, IHaveConnectAnalyticsDashboardTypesWidgetMetricOverridesOverrides, IHaveVisibility, IHaveDisplayProperties
        {
            /// <summary>
            /// MetricDefinition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-widgetmetric.html#cfn-connect-analyticsdashboard-widgetmetric-metricdefinition
            /// Required: True
            /// UpdateType: Mutable
            /// Type: MetricDefinition
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.MetricDefinition, BaseFunction>? MetricDefinition { get; set; }
            /// <summary>
            /// Overrides
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-widgetmetric.html#cfn-connect-analyticsdashboard-widgetmetric-overrides
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WidgetMetricOverrides
            /// </summary>
            public Union<Humidifier.Connect.AnalyticsDashboardTypes.WidgetMetricOverrides, BaseFunction>? Overrides { get; set; }
            /// <summary>
            /// Visibility
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-widgetmetric.html#cfn-connect-analyticsdashboard-widgetmetric-visibility
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Visibility { get; set; }
            /// <summary>
            /// DisplayProperties
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-widgetmetric.html#cfn-connect-analyticsdashboard-widgetmetric-displayproperties
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DisplayProperties { get; set; }
        }

        public class WidgetMetricOverrides : Humidifier.Base.BaseSubResource, IHaveName
        {
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticsdashboard-widgetmetricoverrides.html#cfn-connect-analyticsdashboard-widgetmetricoverrides-name
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Name { get; set; }
        }
    }
}