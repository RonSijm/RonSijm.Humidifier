namespace Humidifier.BackupExternal
{
    using global::System.Collections.Generic;

    public class ApplianceNode : Humidifier.Base.BaseResource, IHaveTags, IHaveInstanceId, IHaveApplianceArn
    {
        public class Attributes
        {
            public static string NodeManagementStatus =  "NodeManagementStatus" ;
            public static string EnvironmentType =  "EnvironmentType" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string NodeId =  "NodeId" ;
            public static string HealthStatus =  "HealthStatus" ;
            public static string IpAddress =  "IpAddress" ;
            public static string NodeArn =  "NodeArn" ;
        }

        public override string AWSTypeName { get => AWS.BackupExternal.ApplianceNode; }

        /// <summary>
        /// InstanceId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-appliancenode.html#cfn-backupexternal-appliancenode-instanceid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? InstanceId { get; set; }

        /// <summary>
        /// ApplianceArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-appliancenode.html#cfn-backupexternal-appliancenode-appliancearn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ApplianceArn { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-backupexternal-appliancenode.html#cfn-backupexternal-appliancenode-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }
}