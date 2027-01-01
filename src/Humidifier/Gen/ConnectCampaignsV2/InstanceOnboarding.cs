namespace Humidifier.ConnectCampaignsV2
{
    using global::System.Collections.Generic;
    using InstanceOnboardingTypes;

    public class InstanceOnboarding : Humidifier.Base.BaseResource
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
        public dynamic ConnectInstanceId { get; set; }

        /// <summary>
        /// EncryptionConfig
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connectcampaignsv2-instanceonboarding.html#cfn-connectcampaignsv2-instanceonboarding-encryptionconfig
        /// Required: True
        /// UpdateType: Immutable
        /// Type: EncryptionConfig
        /// </summary>
        [Required]
        public Humidifier.ConnectCampaignsV2.InstanceOnboardingTypes.EncryptionConfig EncryptionConfig { get; set; }
    }

    namespace InstanceOnboardingTypes
    {
        public class EncryptionConfig : Humidifier.Base.BaseSubResource, IHaveEnabled, IHaveEncryptionType, IHaveKeyArn
        {
            /// <summary>
            /// EncryptionType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connectcampaignsv2-instanceonboarding-encryptionconfig.html#cfn-connectcampaignsv2-instanceonboarding-encryptionconfig-encryptiontype
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic EncryptionType { get; set; }
            /// <summary>
            /// Enabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connectcampaignsv2-instanceonboarding-encryptionconfig.html#cfn-connectcampaignsv2-instanceonboarding-encryptionconfig-enabled
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic Enabled { get; set; }
            /// <summary>
            /// KeyArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-connectcampaignsv2-instanceonboarding-encryptionconfig.html#cfn-connectcampaignsv2-instanceonboarding-encryptionconfig-keyarn
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic KeyArn { get; set; }
        }
    }
}