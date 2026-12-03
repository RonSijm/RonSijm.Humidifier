namespace Humidifier.AmplifyGen3
{
    using global::System.Collections.Generic;

    public class NetworkConnector : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveNetworkConnectorName, IHaveNetworkConnectorRoleArn, IHaveStringListOfSubnetIds, IHaveStringListOfSecurityGroupIds
    {
        public class Attributes
        {
            public static string NetworkConnectorArn =  "NetworkConnectorArn" ;
            public static string CreatedAt =  "CreatedAt" ;
        }

        public override string AWSTypeName { get => AWS.AmplifyGen3.NetworkConnector; }
        public Union<string, BaseFunction>? NetworkConnectorName { get => GivenName; set => GivenName = value; }

        /// <summary>
        /// NetworkConnectorRoleArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-networkconnector.html#cfn-amplifygen3-networkconnector-networkconnectorrolearn
        /// Required: True
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? NetworkConnectorRoleArn { get; set; }

        /// <summary>
        /// SubnetIds
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-networkconnector.html#cfn-amplifygen3-networkconnector-subnetids
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? SubnetIds { get; set; }

        /// <summary>
        /// SecurityGroupIds
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-networkconnector.html#cfn-amplifygen3-networkconnector-securitygroupids
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? SecurityGroupIds { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-amplifygen3-networkconnector.html#cfn-amplifygen3-networkconnector-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }
}