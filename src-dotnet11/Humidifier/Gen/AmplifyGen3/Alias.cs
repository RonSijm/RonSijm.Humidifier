namespace Humidifier.AmplifyGen3
{
    using global::System.Collections.Generic;
    using AliasTypes;

    public class Alias : Humidifier.Base.BaseResource
    {
        public class Attributes
        {
            public static string Type =  "Type" ;
            public static string EnvironmentName =  "EnvironmentName" ;
            public static string GradualRolloutConfig =  "GradualRolloutConfig" ;
            public static string AliasName =  "AliasName" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string AliasArn =  "AliasArn" ;
            public static string RoutingConfig =  "RoutingConfig" ;
            public static string Url =  "Url" ;
            public static string Tags =  "Tags" ;
            public static string AppName =  "AppName" ;
        }

        public override string AWSTypeName { get => AWS.AmplifyGen3.Alias; }
    }

    namespace AliasTypes
    {
        public class GradualRolloutConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3AliasTypesPresetConfigPresetConfig
        {
            /// <summary>
            /// PresetConfig
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-alias-gradualrolloutconfig.html#cfn-amplifygen3-alias-gradualrolloutconfig-presetconfig
            /// Required: True
            /// UpdateType: Mutable
            /// Type: PresetConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.AliasTypes.PresetConfig, BaseFunction>? PresetConfig { get; set; }
        }

        public class PresetConfig : Humidifier.Base.BaseSubResource, IHavePreset
        {
            /// <summary>
            /// Preset
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-alias-presetconfig.html#cfn-amplifygen3-alias-presetconfig-preset
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Preset { get; set; }
        }

        public class RoutingConfigEntry : Humidifier.Base.BaseSubResource, IHaveDeploymentId, IHaveWeight_Integer
        {
            /// <summary>
            /// DeploymentId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-alias-routingconfigentry.html#cfn-amplifygen3-alias-routingconfigentry-deploymentid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DeploymentId { get; set; }
            /// <summary>
            /// Weight
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-alias-routingconfigentry.html#cfn-amplifygen3-alias-routingconfigentry-weight
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? Weight { get; set; }
        }
    }
}