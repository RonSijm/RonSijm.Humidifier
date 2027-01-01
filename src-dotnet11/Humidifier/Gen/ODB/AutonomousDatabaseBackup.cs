namespace Humidifier.ODB
{
    using global::System.Collections.Generic;

    public class AutonomousDatabaseBackup : Humidifier.Base.BaseResource, IHaveTags, IHaveAutonomousDatabaseId, IHaveRetentionPeriodInDays_Integer, IHaveDisplayName
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string TimeAvailableTill =  "TimeAvailableTill" ;
            public static string Type =  "Type" ;
            public static string TimeStarted =  "TimeStarted" ;
            public static string DbVersion =  "DbVersion" ;
            public static string IsAutomatic =  "IsAutomatic" ;
            public static string AutonomousDatabaseBackupArn =  "AutonomousDatabaseBackupArn" ;
            public static string Ocid =  "Ocid" ;
            public static string SizeInTBs =  "SizeInTBs" ;
            public static string TimeEnded =  "TimeEnded" ;
            public static string AutonomousDatabaseBackupId =  "AutonomousDatabaseBackupId" ;
        }

        public override string AWSTypeName { get => AWS.ODB.AutonomousDatabaseBackup; }

        /// <summary>
        /// AutonomousDatabaseId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabasebackup.html#cfn-odb-autonomousdatabasebackup-autonomousdatabaseid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? AutonomousDatabaseId { get; set; }
        /// <summary>
        /// RetentionPeriodInDays
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabasebackup.html#cfn-odb-autonomousdatabasebackup-retentionperiodindays
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public Union<int, BaseFunction>? RetentionPeriodInDays { get; set; }
        /// <summary>
        /// DisplayName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabasebackup.html#cfn-odb-autonomousdatabasebackup-displayname
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? DisplayName { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-odb-autonomousdatabasebackup.html#cfn-odb-autonomousdatabasebackup-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }
}