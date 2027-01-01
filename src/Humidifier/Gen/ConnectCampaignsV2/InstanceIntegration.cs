namespace Humidifier.ConnectCampaignsV2
{
    using global::System.Collections.Generic;

    public class InstanceIntegration : Humidifier.Base.BaseResource, IHaveIntegrationType
    {
        public override string AWSTypeName { get => AWS.ConnectCampaignsV2.InstanceIntegration; }

        /// <summary>
        /// IntegrationArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connectcampaignsv2-instanceintegration.html#cfn-connectcampaignsv2-instanceintegration-integrationarn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic IntegrationArn { get; set; }
        /// <summary>
        /// ObjectTypeNames
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connectcampaignsv2-instanceintegration.html#cfn-connectcampaignsv2-instanceintegration-objecttypenames
        /// Required: False
        /// UpdateType: Mutable
        /// Type: Map
        /// PrimitiveItemType: String
        /// </summary>
        public Dictionary<string, dynamic> ObjectTypeNames { get; set; }

        /// <summary>
        /// ConnectInstanceId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connectcampaignsv2-instanceintegration.html#cfn-connectcampaignsv2-instanceintegration-connectinstanceid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic ConnectInstanceId { get; set; }

        /// <summary>
        /// IntegrationType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connectcampaignsv2-instanceintegration.html#cfn-connectcampaignsv2-instanceintegration-integrationtype
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic IntegrationType { get; set; }
    }
}