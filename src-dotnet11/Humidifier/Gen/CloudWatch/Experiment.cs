namespace Humidifier.CloudWatch
{
    using global::System.Collections.Generic;
    using ExperimentTypes;

    public class Experiment : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveCloudWatchExperimentTypesExperimentTargetTarget, IHaveDescription, IHaveCloudWatchExperimentTypesExperimentConfigExperimentConfig, IHaveExperimentType, IHaveName
    {
        public class Attributes
        {
            public static string ExperimentId =  "ExperimentId" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string Arn =  "Arn" ;
            public static string UpdatedAt =  "UpdatedAt" ;
        }

        public override string AWSTypeName { get => AWS.CloudWatch.Experiment; }

        /// <summary>
        /// Target
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudwatch-experiment.html#cfn-cloudwatch-experiment-target
        /// Required: True
        /// UpdateType: Immutable
        /// Type: ExperimentTarget
        /// </summary>
        [Required]
        public Union<Humidifier.CloudWatch.ExperimentTypes.ExperimentTarget, BaseFunction>? Target { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudwatch-experiment.html#cfn-cloudwatch-experiment-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }

        /// <summary>
        /// ExperimentConfig
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudwatch-experiment.html#cfn-cloudwatch-experiment-experimentconfig
        /// Required: True
        /// UpdateType: Mutable
        /// Type: ExperimentConfig
        /// </summary>
        [Required]
        public Union<Humidifier.CloudWatch.ExperimentTypes.ExperimentConfig, BaseFunction>? ExperimentConfig { get; set; }

        /// <summary>
        /// ExperimentType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudwatch-experiment.html#cfn-cloudwatch-experiment-experimenttype
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ExperimentType { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cloudwatch-experiment.html#cfn-cloudwatch-experiment-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace ExperimentTypes
    {
        public class AgentCoreRuntimeDefinition : Humidifier.Base.BaseSubResource, IHaveRuntimeArn
        {
            /// <summary>
            /// RuntimeArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-agentcoreruntimedefinition.html#cfn-cloudwatch-experiment-agentcoreruntimedefinition-runtimearn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RuntimeArn { get; set; }
        }

        public class DatasetExperimentConfig : Humidifier.Base.BaseSubResource, IHaveExecutionRoleArn, IHaveResultsLogGroup, IHaveStringListOfTraceLogGroups, IHaveCollectTraceStats_Boolean
        {
            /// <summary>
            /// ExecutionRoleArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-datasetexperimentconfig.html#cfn-cloudwatch-experiment-datasetexperimentconfig-executionrolearn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ExecutionRoleArn { get; set; }
            /// <summary>
            /// ResultsLogGroup
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-datasetexperimentconfig.html#cfn-cloudwatch-experiment-datasetexperimentconfig-resultsloggroup
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ResultsLogGroup { get; set; }
            /// <summary>
            /// TraceLogGroups
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-datasetexperimentconfig.html#cfn-cloudwatch-experiment-datasetexperimentconfig-traceloggroups
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? TraceLogGroups { get; set; }
            /// <summary>
            /// CollectTraceStats
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-datasetexperimentconfig.html#cfn-cloudwatch-experiment-datasetexperimentconfig-collecttracestats
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? CollectTraceStats { get; set; }
        }

        public class ExperimentConfig : Humidifier.Base.BaseSubResource, IHaveCloudWatchExperimentTypesDatasetExperimentConfigDataset
        {
            /// <summary>
            /// Dataset
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-experimentconfig.html#cfn-cloudwatch-experiment-experimentconfig-dataset
            /// Required: True
            /// UpdateType: Mutable
            /// Type: DatasetExperimentConfig
            /// </summary>
            public Union<Humidifier.CloudWatch.ExperimentTypes.DatasetExperimentConfig, BaseFunction>? Dataset { get; set; }
        }

        public class ExperimentTarget : Humidifier.Base.BaseSubResource, IHaveServiceName, IHaveCloudWatchExperimentTypesTargetDefinitionDefinition, IHaveEnvironment, IHaveName
        {
            /// <summary>
            /// ServiceName
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-experimenttarget.html#cfn-cloudwatch-experiment-experimenttarget-servicename
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ServiceName { get; set; }
            /// <summary>
            /// Definition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-experimenttarget.html#cfn-cloudwatch-experiment-experimenttarget-definition
            /// Required: True
            /// UpdateType: Immutable
            /// Type: TargetDefinition
            /// </summary>
            public Union<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition, BaseFunction>? Definition { get; set; }
            /// <summary>
            /// Environment
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-experimenttarget.html#cfn-cloudwatch-experiment-experimenttarget-environment
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Environment { get; set; }
            /// <summary>
            /// Name
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-experimenttarget.html#cfn-cloudwatch-experiment-experimenttarget-name
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Name { get; set; }
        }

        public class HttpsEndpointDefinition : Humidifier.Base.BaseSubResource, IHaveBaseUrl
        {
            /// <summary>
            /// BaseUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-httpsendpointdefinition.html#cfn-cloudwatch-experiment-httpsendpointdefinition-baseurl
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BaseUrl { get; set; }
        }

        public class TargetDefinition : Humidifier.Base.BaseSubResource, IHaveCloudWatchExperimentTypesHttpsEndpointDefinitionHttpsEndpoint, IHaveCustom_Json, IHaveCloudWatchExperimentTypesAgentCoreRuntimeDefinitionAgentCoreRuntime
        {
            /// <summary>
            /// HttpsEndpoint
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-targetdefinition.html#cfn-cloudwatch-experiment-targetdefinition-httpsendpoint
            /// Required: False
            /// UpdateType: Immutable
            /// Type: HttpsEndpointDefinition
            /// </summary>
            public Union<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition, BaseFunction>? HttpsEndpoint { get; set; }
            /// <summary>
            /// Custom
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-targetdefinition.html#cfn-cloudwatch-experiment-targetdefinition-custom
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? Custom { get; set; }
            /// <summary>
            /// AgentCoreRuntime
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cloudwatch-experiment-targetdefinition.html#cfn-cloudwatch-experiment-targetdefinition-agentcoreruntime
            /// Required: False
            /// UpdateType: Immutable
            /// Type: AgentCoreRuntimeDefinition
            /// </summary>
            public Union<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition, BaseFunction>? AgentCoreRuntime { get; set; }
        }
    }
}