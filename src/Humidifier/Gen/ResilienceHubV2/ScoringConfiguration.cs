namespace Humidifier.ResilienceHubV2
{
    using global::System.Collections.Generic;
    using ScoringConfigurationTypes;

    public class ScoringConfiguration : Humidifier.Base.BaseResource, IHaveScope
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string AccountId =  "AccountId" ;
            public static string UpdatedAt =  "UpdatedAt" ;
            public static string Source =  "Source" ;
        }

        public override string AWSTypeName { get => AWS.ResilienceHubV2.ScoringConfiguration; }

        /// <summary>
        /// ScoreThresholds
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-resiliencehubv2-scoringconfiguration.html#cfn-resiliencehubv2-scoringconfiguration-scorethresholds
        /// Required: True
        /// UpdateType: Mutable
        /// Type: Thresholds
        /// </summary>
        [Required]
        public Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Thresholds ScoreThresholds { get; set; }
        /// <summary>
        /// Scope
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-resiliencehubv2-scoringconfiguration.html#cfn-resiliencehubv2-scoringconfiguration-scope
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Scope { get; set; }

        /// <summary>
        /// Signals
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-resiliencehubv2-scoringconfiguration.html#cfn-resiliencehubv2-scoringconfiguration-signals
        /// Required: True
        /// UpdateType: Mutable
        /// Type: Signals
        /// </summary>
        [Required]
        public Humidifier.ResilienceHubV2.ScoringConfigurationTypes.Signals Signals { get; set; }
    }

    namespace ScoringConfigurationTypes
    {
        public class FailureModeAssessment : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// FailureModeFindingSeverity
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodeassessment.html#cfn-resiliencehubv2-scoringconfiguration-failuremodeassessment-failuremodefindingseverity
            /// Required: False
            /// UpdateType: Mutable
            /// Type: FailureModeFindingSeverity
            /// </summary>
            public Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingSeverity FailureModeFindingSeverity { get; set; }
            /// <summary>
            /// PolicyAchievability
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodeassessment.html#cfn-resiliencehubv2-scoringconfiguration-failuremodeassessment-policyachievability
            /// Required: False
            /// UpdateType: Mutable
            /// Type: PolicyAchievability
            /// </summary>
            public Humidifier.ResilienceHubV2.ScoringConfigurationTypes.PolicyAchievability PolicyAchievability { get; set; }
            /// <summary>
            /// FailureModeAssessmentRecency
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodeassessment.html#cfn-resiliencehubv2-scoringconfiguration-failuremodeassessment-failuremodeassessmentrecency
            /// Required: False
            /// UpdateType: Mutable
            /// Type: FailureModeAssessmentRecency
            /// </summary>
            public Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeAssessmentRecency FailureModeAssessmentRecency { get; set; }
            /// <summary>
            /// FailureModeFindingResolutionRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodeassessment.html#cfn-resiliencehubv2-scoringconfiguration-failuremodeassessment-failuremodefindingresolutionrate
            /// Required: False
            /// UpdateType: Mutable
            /// Type: FailureModeFindingResolutionRate
            /// </summary>
            public Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeFindingResolutionRate FailureModeFindingResolutionRate { get; set; }
        }

        public class FailureModeAssessmentRecency : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveWeight
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodeassessmentrecency.html#cfn-resiliencehubv2-scoringconfiguration-failuremodeassessmentrecency-status
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Status { get; set; }
            /// <summary>
            /// StalenessThresholdDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodeassessmentrecency.html#cfn-resiliencehubv2-scoringconfiguration-failuremodeassessmentrecency-stalenessthresholddays
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic StalenessThresholdDays { get; set; }
            /// <summary>
            /// Weight
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodeassessmentrecency.html#cfn-resiliencehubv2-scoringconfiguration-failuremodeassessmentrecency-weight
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Weight { get; set; }
        }

        public class FailureModeFindingResolutionRate : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveWeight
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodefindingresolutionrate.html#cfn-resiliencehubv2-scoringconfiguration-failuremodefindingresolutionrate-status
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Status { get; set; }
            /// <summary>
            /// ResolutionTargetDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodefindingresolutionrate.html#cfn-resiliencehubv2-scoringconfiguration-failuremodefindingresolutionrate-resolutiontargetdays
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic ResolutionTargetDays { get; set; }
            /// <summary>
            /// Weight
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodefindingresolutionrate.html#cfn-resiliencehubv2-scoringconfiguration-failuremodefindingresolutionrate-weight
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Weight { get; set; }
        }

        public class FailureModeFindingSeverity : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveWeight
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodefindingseverity.html#cfn-resiliencehubv2-scoringconfiguration-failuremodefindingseverity-status
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Status { get; set; }
            /// <summary>
            /// Weight
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-failuremodefindingseverity.html#cfn-resiliencehubv2-scoringconfiguration-failuremodefindingseverity-weight
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Weight { get; set; }
        }

        public class PolicyAchievability : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveWeight
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-policyachievability.html#cfn-resiliencehubv2-scoringconfiguration-policyachievability-status
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Status { get; set; }
            /// <summary>
            /// Weight
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-policyachievability.html#cfn-resiliencehubv2-scoringconfiguration-policyachievability-weight
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Weight { get; set; }
        }

        public class ResilienceTesting : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// TestRunSuccessRate
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-resiliencetesting.html#cfn-resiliencehubv2-scoringconfiguration-resiliencetesting-testrunsuccessrate
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TestRunSuccessRate
            /// </summary>
            public Humidifier.ResilienceHubV2.ScoringConfigurationTypes.TestRunSuccessRate TestRunSuccessRate { get; set; }
        }

        public class Signals : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ResilienceTesting
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-signals.html#cfn-resiliencehubv2-scoringconfiguration-signals-resiliencetesting
            /// Required: False
            /// UpdateType: Mutable
            /// Type: ResilienceTesting
            /// </summary>
            public Humidifier.ResilienceHubV2.ScoringConfigurationTypes.ResilienceTesting ResilienceTesting { get; set; }
            /// <summary>
            /// FailureModeAssessment
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-signals.html#cfn-resiliencehubv2-scoringconfiguration-signals-failuremodeassessment
            /// Required: False
            /// UpdateType: Mutable
            /// Type: FailureModeAssessment
            /// </summary>
            public Humidifier.ResilienceHubV2.ScoringConfigurationTypes.FailureModeAssessment FailureModeAssessment { get; set; }
        }

        public class TestRunSuccessRate : Humidifier.Base.BaseSubResource, IHaveStatus, IHaveWeight
        {
            /// <summary>
            /// Status
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-testrunsuccessrate.html#cfn-resiliencehubv2-scoringconfiguration-testrunsuccessrate-status
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Status { get; set; }
            /// <summary>
            /// Weight
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-testrunsuccessrate.html#cfn-resiliencehubv2-scoringconfiguration-testrunsuccessrate-weight
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Weight { get; set; }
        }

        public class Thresholds : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Fair
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-thresholds.html#cfn-resiliencehubv2-scoringconfiguration-thresholds-fair
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Fair { get; set; }
            /// <summary>
            /// Good
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-resiliencehubv2-scoringconfiguration-thresholds.html#cfn-resiliencehubv2-scoringconfiguration-thresholds-good
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Good { get; set; }
        }
    }
}