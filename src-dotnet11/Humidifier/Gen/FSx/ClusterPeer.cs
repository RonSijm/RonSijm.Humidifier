namespace Humidifier.FSx
{
    using global::System.Collections.Generic;
    using ClusterPeerTypes;

    public class ClusterPeer : Humidifier.Base.BaseResource, IHaveTags, IHaveStringListOfAllowedSvmIds, IHaveAllowedSvmMode, IHavePeerClusterName, IHaveStringListOfPeerAddresses, IHaveFileSystemId, IHavePassphraseSecretArn
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string AuthenticationStatus =  "AuthenticationStatus" ;
            public static string ResourceARN =  "ResourceARN" ;
            public static string ClusterPeerId =  "ClusterPeerId" ;
            public static string Lifecycle =  "Lifecycle" ;
            public static string UUID =  "UUID" ;
        }

        public override string AWSTypeName { get => AWS.FSx.ClusterPeer; }
        /// <summary>
        /// AllowedSvmIds
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-clusterpeer.html#cfn-fsx-clusterpeer-allowedsvmids
        /// Required: False
        /// UpdateType: Immutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? AllowedSvmIds { get; set; }

        /// <summary>
        /// AllowedSvmMode
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-clusterpeer.html#cfn-fsx-clusterpeer-allowedsvmmode
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? AllowedSvmMode { get; set; }
        /// <summary>
        /// PeerClusterName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-clusterpeer.html#cfn-fsx-clusterpeer-peerclustername
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? PeerClusterName { get; set; }

        /// <summary>
        /// PeerAddresses
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-clusterpeer.html#cfn-fsx-clusterpeer-peeraddresses
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? PeerAddresses { get; set; }

        /// <summary>
        /// FileSystemId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-clusterpeer.html#cfn-fsx-clusterpeer-filesystemid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? FileSystemId { get; set; }
        /// <summary>
        /// PassphraseSecretArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-clusterpeer.html#cfn-fsx-clusterpeer-passphrasesecretarn
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? PassphraseSecretArn { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-clusterpeer.html#cfn-fsx-clusterpeer-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace ClusterPeerTypes
    {
        public class AuthenticationStatus : Humidifier.Base.BaseSubResource, IHaveState, IHaveInUse
        {
            /// <summary>
            /// State
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-clusterpeer-authenticationstatus.html#cfn-fsx-clusterpeer-authenticationstatus-state
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? State { get; set; }
            /// <summary>
            /// InUse
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-fsx-clusterpeer-authenticationstatus.html#cfn-fsx-clusterpeer-authenticationstatus-inuse
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? InUse { get; set; }
        }
    }
}