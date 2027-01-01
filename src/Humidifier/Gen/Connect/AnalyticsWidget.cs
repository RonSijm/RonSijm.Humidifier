namespace Humidifier.Connect
{
    using global::System.Collections.Generic;
    using AnalyticsWidgetTypes;

    public class AnalyticsWidget : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveDescription, IHaveStatus, IHaveInstanceArn, IHaveTemplateType
    {
        public class Attributes
        {
            public static string CreatedTime =  "CreatedTime" ;
            public static string CreatedUser =  "CreatedUser" ;
            public static string LastModifiedTime =  "LastModifiedTime" ;
            public static string WidgetId =  "WidgetId" ;
            public static string WidgetArn =  "WidgetArn" ;
            public static string LastModifiedRegion =  "LastModifiedRegion" ;
            public static string LastModifiedUser =  "LastModifiedUser" ;
        }

        public override string AWSTypeName { get => AWS.Connect.AnalyticsWidget; }

        /// <summary>
        /// Status
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticswidget.html#cfn-connect-analyticswidget-status
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic Status { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticswidget.html#cfn-connect-analyticswidget-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Description { get; set; }

        /// <summary>
        /// InstanceArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticswidget.html#cfn-connect-analyticswidget-instancearn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic InstanceArn { get; set; }

        /// <summary>
        /// MetricConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticswidget.html#cfn-connect-analyticswidget-metricconfiguration
        /// Required: True
        /// UpdateType: Mutable
        /// Type: MetricConfiguration
        /// </summary>
        [Required]
        public Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration MetricConfiguration { get; set; }
        /// <summary>
        /// TemplateVersion
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticswidget.html#cfn-connect-analyticswidget-templateversion
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: Integer
        /// </summary>
        public dynamic TemplateVersion { get; set; }
        /// <summary>
        /// TemplateType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticswidget.html#cfn-connect-analyticswidget-templatetype
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic TemplateType { get; set; }

        /// <summary>
        /// Presentation
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticswidget.html#cfn-connect-analyticswidget-presentation
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic Presentation { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connect-analyticswidget.html#cfn-connect-analyticswidget-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace AnalyticsWidgetTypes
    {
        public class BooleanCondition : Humidifier.Base.BaseSubResource, IHaveKey, IHaveComparison
        {
            /// <summary>
            /// Comparison
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-booleancondition.html#cfn-connect-analyticswidget-booleancondition-comparison
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Comparison { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-booleancondition.html#cfn-connect-analyticswidget-booleancondition-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Key { get; set; }
        }

        public class CreatedByInfo : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// AWSIdentityArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-createdbyinfo.html#cfn-connect-analyticswidget-createdbyinfo-awsidentityarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic AWSIdentityArn { get; set; }
            /// <summary>
            /// ConnectUserArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-createdbyinfo.html#cfn-connect-analyticswidget-createdbyinfo-connectuserarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ConnectUserArn { get; set; }
        }

        public class DataSegment : Humidifier.Base.BaseSubResource, IHaveId
        {
            /// <summary>
            /// TimeRange
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-datasegment.html#cfn-connect-analyticswidget-datasegment-timerange
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TimeRange
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.TimeRange TimeRange { get; set; }
            /// <summary>
            /// Filters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-datasegment.html#cfn-connect-analyticswidget-datasegment-filters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DataSegmentFilterCriteria
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.DataSegmentFilterCriteria Filters { get; set; }
            /// <summary>
            /// Id
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-datasegment.html#cfn-connect-analyticswidget-datasegment-id
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Id { get; set; }
        }

        public class DataSegmentFilterCriteria : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// AndConditions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-datasegmentfiltercriteria.html#cfn-connect-analyticswidget-datasegmentfiltercriteria-andconditions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: StringFilterCriteria
            /// </summary>
            public List<Humidifier.Connect.AnalyticsWidgetTypes.StringFilterCriteria> AndConditions { get; set; }
            /// <summary>
            /// StringCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-datasegmentfiltercriteria.html#cfn-connect-analyticswidget-datasegmentfiltercriteria-stringcondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: StringCondition
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.StringCondition StringCondition { get; set; }
        }

        public class FilterCriteria : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// MetricCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-filtercriteria.html#cfn-connect-analyticswidget-filtercriteria-metriccondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: MetricCondition
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.MetricCondition MetricCondition { get; set; }
            /// <summary>
            /// OrConditions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-filtercriteria.html#cfn-connect-analyticswidget-filtercriteria-orconditions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: FilterCriteria
            /// </summary>
            public List<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> OrConditions { get; set; }
            /// <summary>
            /// BooleanCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-filtercriteria.html#cfn-connect-analyticswidget-filtercriteria-booleancondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: BooleanCondition
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.BooleanCondition BooleanCondition { get; set; }
            /// <summary>
            /// AndConditions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-filtercriteria.html#cfn-connect-analyticswidget-filtercriteria-andconditions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: FilterCriteria
            /// </summary>
            public List<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> AndConditions { get; set; }
            /// <summary>
            /// TagCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-filtercriteria.html#cfn-connect-analyticswidget-filtercriteria-tagcondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TagCondition
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.TagCondition TagCondition { get; set; }
            /// <summary>
            /// NumberCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-filtercriteria.html#cfn-connect-analyticswidget-filtercriteria-numbercondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: NumberCondition
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.NumberCondition NumberCondition { get; set; }
            /// <summary>
            /// StringCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-filtercriteria.html#cfn-connect-analyticswidget-filtercriteria-stringcondition
            /// Required: False
            /// UpdateType: Mutable
            /// Type: StringCondition
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.StringCondition StringCondition { get; set; }
        }

        public class Grouping : Humidifier.Base.BaseSubResource, IHaveId
        {
            /// <summary>
            /// Id
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-grouping.html#cfn-connect-analyticswidget-grouping-id
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Id { get; set; }
            /// <summary>
            /// DisplayProperties
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-grouping.html#cfn-connect-analyticswidget-grouping-displayproperties
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DisplayProperties { get; set; }
        }

        public class MetricCondition : Humidifier.Base.BaseSubResource, IHaveComparison
        {
            /// <summary>
            /// MetricAlias
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metriccondition.html#cfn-connect-analyticswidget-metriccondition-metricalias
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic MetricAlias { get; set; }
            /// <summary>
            /// Comparison
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metriccondition.html#cfn-connect-analyticswidget-metriccondition-comparison
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Comparison { get; set; }
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metriccondition.html#cfn-connect-analyticswidget-metriccondition-values
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: Double
            /// </summary>
            public List<double> Values { get; set; }
        }

        public class MetricConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Metrics
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricconfiguration.html#cfn-connect-analyticswidget-metricconfiguration-metrics
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: WidgetMetric
            /// </summary>
            public List<Humidifier.Connect.AnalyticsWidgetTypes.WidgetMetric> Metrics { get; set; }
            /// <summary>
            /// Filters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricconfiguration.html#cfn-connect-analyticswidget-metricconfiguration-filters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: FilterCriteria
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria Filters { get; set; }
            /// <summary>
            /// DefaultResourceType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricconfiguration.html#cfn-connect-analyticswidget-metricconfiguration-defaultresourcetype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DefaultResourceType { get; set; }
            /// <summary>
            /// Groupings
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricconfiguration.html#cfn-connect-analyticswidget-metricconfiguration-groupings
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: Grouping
            /// </summary>
            public List<Humidifier.Connect.AnalyticsWidgetTypes.Grouping> Groupings { get; set; }
            /// <summary>
            /// SortOrder
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricconfiguration.html#cfn-connect-analyticswidget-metricconfiguration-sortorder
            /// Required: False
            /// UpdateType: Mutable
            /// Type: SortOrder
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.SortOrder SortOrder { get; set; }
            /// <summary>
            /// DataSegments
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricconfiguration.html#cfn-connect-analyticswidget-metricconfiguration-datasegments
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: DataSegment
            /// </summary>
            public List<Humidifier.Connect.AnalyticsWidgetTypes.DataSegment> DataSegments { get; set; }
        }

        public class MetricDefinition : Humidifier.Base.BaseSubResource, IHaveAlias
        {
            /// <summary>
            /// MetricId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricdefinition.html#cfn-connect-analyticswidget-metricdefinition-metricid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic MetricId { get; set; }
            /// <summary>
            /// MetricExpressionComponents
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricdefinition.html#cfn-connect-analyticswidget-metricdefinition-metricexpressioncomponents
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: MetricExpressionComponent
            /// </summary>
            public List<Humidifier.Connect.AnalyticsWidgetTypes.MetricExpressionComponent> MetricExpressionComponents { get; set; }
            /// <summary>
            /// Thresholds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricdefinition.html#cfn-connect-analyticswidget-metricdefinition-thresholds
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: MetricThreshold
            /// </summary>
            public List<Humidifier.Connect.AnalyticsWidgetTypes.MetricThreshold> Thresholds { get; set; }
            /// <summary>
            /// SegmentId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricdefinition.html#cfn-connect-analyticswidget-metricdefinition-segmentid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SegmentId { get; set; }
            /// <summary>
            /// Alias
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricdefinition.html#cfn-connect-analyticswidget-metricdefinition-alias
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Alias { get; set; }
            /// <summary>
            /// MetricFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricdefinition.html#cfn-connect-analyticswidget-metricdefinition-metricfilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: MetricFilterV2
            /// </summary>
            public List<Humidifier.Connect.AnalyticsWidgetTypes.MetricFilterV2> MetricFilters { get; set; }
            /// <summary>
            /// MetricExpression
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricdefinition.html#cfn-connect-analyticswidget-metricdefinition-metricexpression
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic MetricExpression { get; set; }
        }

        public class MetricExpressionComponent : Humidifier.Base.BaseSubResource, IHaveAlias
        {
            /// <summary>
            /// MetricId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricexpressioncomponent.html#cfn-connect-analyticswidget-metricexpressioncomponent-metricid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic MetricId { get; set; }
            /// <summary>
            /// SegmentId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricexpressioncomponent.html#cfn-connect-analyticswidget-metricexpressioncomponent-segmentid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SegmentId { get; set; }
            /// <summary>
            /// Alias
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricexpressioncomponent.html#cfn-connect-analyticswidget-metricexpressioncomponent-alias
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Alias { get; set; }
            /// <summary>
            /// DropLastGrouping
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricexpressioncomponent.html#cfn-connect-analyticswidget-metricexpressioncomponent-droplastgrouping
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic DropLastGrouping { get; set; }
        }

        public class MetricFilterV2 : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// MetricFilterKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricfilterv2.html#cfn-connect-analyticswidget-metricfilterv2-metricfilterkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic MetricFilterKey { get; set; }
            /// <summary>
            /// MetricFilterValues
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricfilterv2.html#cfn-connect-analyticswidget-metricfilterv2-metricfiltervalues
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic MetricFilterValues { get; set; }
            /// <summary>
            /// Negate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricfilterv2.html#cfn-connect-analyticswidget-metricfilterv2-negate
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic Negate { get; set; }
        }

        public class MetricThreshold : Humidifier.Base.BaseSubResource, IHaveUnit, IHaveComparison
        {
            /// <summary>
            /// Comparison
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricthreshold.html#cfn-connect-analyticswidget-metricthreshold-comparison
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Comparison { get; set; }
            /// <summary>
            /// ThresholdValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricthreshold.html#cfn-connect-analyticswidget-metricthreshold-thresholdvalue
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Double
            /// </summary>
            public dynamic ThresholdValue { get; set; }
            /// <summary>
            /// Unit
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-metricthreshold.html#cfn-connect-analyticswidget-metricthreshold-unit
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Unit { get; set; }
        }

        public class NumberCondition : Humidifier.Base.BaseSubResource, IHaveKey, IHaveUnit, IHaveComparison
        {
            /// <summary>
            /// Comparison
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-numbercondition.html#cfn-connect-analyticswidget-numbercondition-comparison
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Comparison { get; set; }
            /// <summary>
            /// FilterKeyType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-numbercondition.html#cfn-connect-analyticswidget-numbercondition-filterkeytype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic FilterKeyType { get; set; }
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-numbercondition.html#cfn-connect-analyticswidget-numbercondition-values
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: Double
            /// </summary>
            public List<double> Values { get; set; }
            /// <summary>
            /// Unit
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-numbercondition.html#cfn-connect-analyticswidget-numbercondition-unit
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Unit { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-numbercondition.html#cfn-connect-analyticswidget-numbercondition-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Key { get; set; }
        }

        public class SortOrder : Humidifier.Base.BaseSubResource, IHaveDirection
        {
            /// <summary>
            /// MetricAlias
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-sortorder.html#cfn-connect-analyticswidget-sortorder-metricalias
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic MetricAlias { get; set; }
            /// <summary>
            /// Direction
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-sortorder.html#cfn-connect-analyticswidget-sortorder-direction
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Direction { get; set; }
        }

        public class StringCondition : Humidifier.Base.BaseSubResource, IHaveKey, IHaveValues, IHaveComparison
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-stringcondition.html#cfn-connect-analyticswidget-stringcondition-values
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Values { get; set; }
            /// <summary>
            /// Comparison
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-stringcondition.html#cfn-connect-analyticswidget-stringcondition-comparison
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Comparison { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-stringcondition.html#cfn-connect-analyticswidget-stringcondition-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Key { get; set; }
            /// <summary>
            /// FilterKeyType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-stringcondition.html#cfn-connect-analyticswidget-stringcondition-filterkeytype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic FilterKeyType { get; set; }
        }

        public class StringFilterCriteria : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// StringCondition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-stringfiltercriteria.html#cfn-connect-analyticswidget-stringfiltercriteria-stringcondition
            /// Required: True
            /// UpdateType: Mutable
            /// Type: StringCondition
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.StringCondition StringCondition { get; set; }
        }

        public class TagCondition : Humidifier.Base.BaseSubResource, IHaveResourceType
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-tagcondition.html#cfn-connect-analyticswidget-tagcondition-values
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: TagFilterValue
            /// </summary>
            public List<Humidifier.Connect.AnalyticsWidgetTypes.TagFilterValue> Values { get; set; }
            /// <summary>
            /// ResourceType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-tagcondition.html#cfn-connect-analyticswidget-tagcondition-resourcetype
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ResourceType { get; set; }
        }

        public class TagFilterValue : Humidifier.Base.BaseSubResource, IHaveValue, IHaveKey
        {
            /// <summary>
            /// Value
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-tagfiltervalue.html#cfn-connect-analyticswidget-tagfiltervalue-value
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Value { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-tagfiltervalue.html#cfn-connect-analyticswidget-tagfiltervalue-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Key { get; set; }
        }

        public class TimeRange : Humidifier.Base.BaseSubResource, IHaveEnd, IHaveTimezone, IHaveStart
        {
            /// <summary>
            /// Timezone
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-timerange.html#cfn-connect-analyticswidget-timerange-timezone
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Timezone { get; set; }
            /// <summary>
            /// Start
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-timerange.html#cfn-connect-analyticswidget-timerange-start
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Start { get; set; }
            /// <summary>
            /// End
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-timerange.html#cfn-connect-analyticswidget-timerange-end
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic End { get; set; }
        }

        public class WidgetMetric : Humidifier.Base.BaseSubResource, IHaveVisibility
        {
            /// <summary>
            /// MetricDefinition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-widgetmetric.html#cfn-connect-analyticswidget-widgetmetric-metricdefinition
            /// Required: True
            /// UpdateType: Mutable
            /// Type: MetricDefinition
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.MetricDefinition MetricDefinition { get; set; }
            /// <summary>
            /// Overrides
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-widgetmetric.html#cfn-connect-analyticswidget-widgetmetric-overrides
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WidgetMetricOverrides
            /// </summary>
            public Humidifier.Connect.AnalyticsWidgetTypes.WidgetMetricOverrides Overrides { get; set; }
            /// <summary>
            /// Visibility
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-widgetmetric.html#cfn-connect-analyticswidget-widgetmetric-visibility
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Visibility { get; set; }
            /// <summary>
            /// DisplayProperties
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-widgetmetric.html#cfn-connect-analyticswidget-widgetmetric-displayproperties
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DisplayProperties { get; set; }
        }

        public class WidgetMetricOverrides : Humidifier.Base.BaseSubResource, IHaveName
        {
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connect-analyticswidget-widgetmetricoverrides.html#cfn-connect-analyticswidget-widgetmetricoverrides-name
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Name { get; set; }
        }
    }
}