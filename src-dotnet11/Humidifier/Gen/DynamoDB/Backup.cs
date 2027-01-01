namespace Humidifier.DynamoDB
{
    using global::System.Collections.Generic;

    public class Backup : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTableName, IHaveBackupName
    {
        public class Attributes
        {
            public static string BackupArn =  "BackupArn" ;
            public static string BackupId =  "BackupId" ;
            public static string BackupType =  "BackupType" ;
            public static string BackupSizeBytes =  "BackupSizeBytes" ;
            public static string BackupStatus =  "BackupStatus" ;
            public static string BackupCreationDateTime =  "BackupCreationDateTime" ;
        }

        public override string AWSTypeName { get => AWS.DynamoDB.Backup; }

        /// <summary>
        /// TableName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-dynamodb-backup.html#cfn-dynamodb-backup-tablename
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? TableName { get; set; }
        public Union<string, BaseFunction>? BackupName { get => GivenName; set => GivenName = value; }
    }
}