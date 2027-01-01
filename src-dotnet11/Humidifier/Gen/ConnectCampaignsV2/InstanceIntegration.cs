namespace Humidifier.ConnectCampaignsV2
{
    using global::System.Collections.Generic;

    public class InstanceIntegration : Humidifier.Base.BaseResource, IHaveIntegrationArn, IHaveStringDictionaryOfObjectTypeNames, IHaveConnectInstanceId, IHaveIntegrationType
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
        public Union<string, BaseFunction>? IntegrationArn { get; set; }
        /// <summary>
        /// ObjectTypeNames
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connectcampaignsv2-instanceintegration.html#cfn-connectcampaignsv2-instanceintegration-objecttypenames
        /// Required: False
        /// UpdateType: Mutable
        /// Type: Map
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyDictionary<string, string>, IReadOnlyDictionary<string, Union<string, BaseFunction>>, BaseFunction>? ObjectTypeNames { get; set; }

        /// <summary>
        /// ConnectInstanceId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connectcampaignsv2-instanceintegration.html#cfn-connectcampaignsv2-instanceintegration-connectinstanceid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ConnectInstanceId { get; set; }

        /// <summary>
        /// IntegrationType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-connectcampaignsv2-instanceintegration.html#cfn-connectcampaignsv2-instanceintegration-integrationtype
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? IntegrationType { get; set; }
    }
}