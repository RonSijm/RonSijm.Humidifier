namespace Humidifier.ConnectCampaignsV2
{
    using global::System.Collections.Generic;
    using InstanceOnboardingTypes;

    public class InstanceOnboarding : Humidifier.Base.BaseResource, IHaveConnectInstanceId, IHaveConnectCampaignsV2InstanceOnboardingTypesEncryptionConfigEncryptionConfig
    {
        public class Attributes
        {
            public static string ServiceLinkedRoleArn =  "ServiceLinkedRoleArn" ;
        }

        public override string AWSTypeName { get => AWS.ConnectCampaignsV2.InstanceOnboarding; }

        /// <summary>
        /// ConnectInstanceId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connectcampaignsv2-instanceonboarding.html#cfn-connectcampaignsv2-instanceonboarding-connectinstanceid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ConnectInstanceId { get; set; }

        /// <summary>
        /// EncryptionConfig
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connectcampaignsv2-instanceonboarding.html#cfn-connectcampaignsv2-instanceonboarding-encryptionconfig
        /// Required: True
        /// UpdateType: Immutable
        /// Type: EncryptionConfig
        /// </summary>
        [Required]
        public Union<Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig, BaseFunction>? EncryptionConfig { get; set; }
    }

    namespace InstanceOnboardingTypes
    {
        public class EncryptionConfig : Humidifier.Base.BaseSubResource, IHaveEncryptionType, IHaveEnabled_Boolean, IHaveKeyArn
        {
            /// <summary>
            /// EncryptionType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connectcampaignsv2-instanceonboarding-encryptionconfig.html#cfn-connectcampaignsv2-instanceonboarding-encryptionconfig-encryptiontype
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? EncryptionType { get; set; }
            /// <summary>
            /// Enabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connectcampaignsv2-instanceonboarding-encryptionconfig.html#cfn-connectcampaignsv2-instanceonboarding-encryptionconfig-enabled
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? Enabled { get; set; }
            /// <summary>
            /// KeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connectcampaignsv2-instanceonboarding-encryptionconfig.html#cfn-connectcampaignsv2-instanceonboarding-encryptionconfig-keyarn
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? KeyArn { get; set; }
        }
    }
}