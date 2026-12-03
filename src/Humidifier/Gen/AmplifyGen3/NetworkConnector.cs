namespace Humidifier.AmplifyGen3
{
    using global::System.Collections.Generic;

    public class NetworkConnector : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveSecurityGroupIds, IHaveSubnetIds
    {
        public class Attributes
        {
            public static string NetworkConnectorArn =  "NetworkConnectorArn" ;
            public static string CreatedAt =  "CreatedAt" ;
        }

        public override string AWSTypeName { get => AWS.AmplifyGen3.NetworkConnector; }
        public dynamic NetworkConnectorName { get => GivenName; set => GivenName = value; }

        /// <summary>
        /// NetworkConnectorRoleArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-networkconnector.html#cfn-amplifygen3-networkconnector-networkconnectorrolearn
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic NetworkConnectorRoleArn { get; set; }

        /// <summary>
        /// SubnetIds
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-networkconnector.html#cfn-amplifygen3-networkconnector-subnetids
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public dynamic SubnetIds { get; set; }

        /// <summary>
        /// SecurityGroupIds
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-networkconnector.html#cfn-amplifygen3-networkconnector-securitygroupids
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public dynamic SecurityGroupIds { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-networkconnector.html#cfn-amplifygen3-networkconnector-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }
}