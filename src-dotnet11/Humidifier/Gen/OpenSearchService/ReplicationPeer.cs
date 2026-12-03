namespace Humidifier.OpenSearchService
{
    using global::System.Collections.Generic;

    public class ReplicationPeer : Humidifier.Base.BaseResource, IHaveDomainName, IHavePeerDomainArn
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string Role =  "Role" ;
            public static string PeerRole =  "PeerRole" ;
            public static string DomainArn =  "DomainArn" ;
        }

        public override string AWSTypeName { get => AWS.OpenSearchService.ReplicationPeer; }

        /// <summary>
        /// DomainName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchservice-replicationpeer.html#cfn-opensearchservice-replicationpeer-domainname
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? DomainName { get; set; }

        /// <summary>
        /// PeerDomainArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-opensearchservice-replicationpeer.html#cfn-opensearchservice-replicationpeer-peerdomainarn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? PeerDomainArn { get; set; }
    }
}