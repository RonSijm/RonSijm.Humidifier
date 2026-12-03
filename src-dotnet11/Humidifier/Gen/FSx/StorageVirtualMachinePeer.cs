namespace Humidifier.FSx
{
    using global::System.Collections.Generic;

    public class StorageVirtualMachinePeer : Humidifier.Base.BaseResource, IHaveTags, IHavePeerSvmAlias, IHaveStorageVirtualMachineId, IHaveStringListOfApplications, IHavePeerClusterName, IHavePeerSvmName
    {
        public class Attributes
        {
            public static string ResourceARN =  "ResourceARN" ;
            public static string State =  "State" ;
            public static string Lifecycle =  "Lifecycle" ;
            public static string FileSystemId =  "FileSystemId" ;
            public static string StorageVirtualMachinePeerId =  "StorageVirtualMachinePeerId" ;
            public static string UUID =  "UUID" ;
        }

        public override string AWSTypeName { get => AWS.FSx.StorageVirtualMachinePeer; }
        /// <summary>
        /// PeerSvmAlias
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-storagevirtualmachinepeer.html#cfn-fsx-storagevirtualmachinepeer-peersvmalias
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? PeerSvmAlias { get; set; }

        /// <summary>
        /// StorageVirtualMachineId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-storagevirtualmachinepeer.html#cfn-fsx-storagevirtualmachinepeer-storagevirtualmachineid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? StorageVirtualMachineId { get; set; }

        /// <summary>
        /// Applications
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-storagevirtualmachinepeer.html#cfn-fsx-storagevirtualmachinepeer-applications
        /// Required: True
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Applications { get; set; }
        /// <summary>
        /// PeerClusterName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-storagevirtualmachinepeer.html#cfn-fsx-storagevirtualmachinepeer-peerclustername
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? PeerClusterName { get; set; }

        /// <summary>
        /// PeerSvmName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-storagevirtualmachinepeer.html#cfn-fsx-storagevirtualmachinepeer-peersvmname
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? PeerSvmName { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-fsx-storagevirtualmachinepeer.html#cfn-fsx-storagevirtualmachinepeer-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }
}