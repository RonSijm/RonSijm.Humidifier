namespace Humidifier.AmplifyGen3
{
    using global::System.Collections.Generic;
    using DeploymentTypes;

    public class Deployment : Humidifier.Base.BaseResource
    {
        public class Attributes
        {
            public static string DeploymentId =  "DeploymentId" ;
            public static string Description =  "Description" ;
            public static string SourceConfig =  "SourceConfig" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string AppName =  "AppName" ;
            public static string DeploymentArn =  "DeploymentArn" ;
            public static string EndedAt =  "EndedAt" ;
            public static string Tags =  "Tags" ;
            public static string EnvironmentName =  "EnvironmentName" ;
            public static string DomainName =  "DomainName" ;
            public static string Backend =  "Backend" ;
            public static string SessionPolicy =  "SessionPolicy" ;
            public static string StartedAt =  "StartedAt" ;
        }

        public override string AWSTypeName { get => AWS.AmplifyGen3.Deployment; }
    }

    namespace DeploymentTypes
    {
        public class DatabaseConfig : Humidifier.Base.BaseSubResource, IHaveMaxBackendCapacityUnits_Integer, IHaveBackupRetentionDays_Integer
        {
            /// <summary>
            /// MaxBackendCapacityUnits
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-databaseconfig.html#cfn-amplifygen3-deployment-databaseconfig-maxbackendcapacityunits
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? MaxBackendCapacityUnits { get; set; }
            /// <summary>
            /// BackupRetentionDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-databaseconfig.html#cfn-amplifygen3-deployment-databaseconfig-backupretentiondays
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? BackupRetentionDays { get; set; }
        }

        public class DeploymentBackend : Humidifier.Base.BaseSubResource, IHaveMigrationsDirectory, IHaveAuth_Json, IHaveAmplifyGen3DeploymentTypesDatabaseConfigDatabase
        {
            /// <summary>
            /// MigrationsDirectory
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentbackend.html#cfn-amplifygen3-deployment-deploymentbackend-migrationsdirectory
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MigrationsDirectory { get; set; }
            /// <summary>
            /// Auth
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentbackend.html#cfn-amplifygen3-deployment-deploymentbackend-auth
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? Auth { get; set; }
            /// <summary>
            /// Database
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentbackend.html#cfn-amplifygen3-deployment-deploymentbackend-database
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DatabaseConfig
            /// </summary>
            public Union<Humidifier.AmplifyGen3.DeploymentTypes.DatabaseConfig, BaseFunction>? Database { get; set; }
        }

        public class DeploymentGitSource : Humidifier.Base.BaseSubResource, IHaveGitRef, IHaveCommitMessage, IHaveCommitId, IHaveAuthor, IHaveRepositoryUrl
        {
            /// <summary>
            /// GitRef
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentgitsource.html#cfn-amplifygen3-deployment-deploymentgitsource-gitref
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? GitRef { get; set; }
            /// <summary>
            /// CommitMessage
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentgitsource.html#cfn-amplifygen3-deployment-deploymentgitsource-commitmessage
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CommitMessage { get; set; }
            /// <summary>
            /// CommitId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentgitsource.html#cfn-amplifygen3-deployment-deploymentgitsource-commitid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CommitId { get; set; }
            /// <summary>
            /// Author
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentgitsource.html#cfn-amplifygen3-deployment-deploymentgitsource-author
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Author { get; set; }
            /// <summary>
            /// RepositoryUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentgitsource.html#cfn-amplifygen3-deployment-deploymentgitsource-repositoryurl
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RepositoryUrl { get; set; }
        }

        public class DeploymentManualUploadSource : Humidifier.Base.BaseSubResource, IHaveSourceType, IHaveSourceUploadId
        {
            /// <summary>
            /// SourceType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentmanualuploadsource.html#cfn-amplifygen3-deployment-deploymentmanualuploadsource-sourcetype
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourceType { get; set; }
            /// <summary>
            /// SourceUploadId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentmanualuploadsource.html#cfn-amplifygen3-deployment-deploymentmanualuploadsource-sourceuploadid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourceUploadId { get; set; }
        }

        public class DeploymentSourceConfig : Humidifier.Base.BaseSubResource, IHaveAmplifyGen3DeploymentTypesDeploymentGitSourceGitSource, IHaveAmplifyGen3DeploymentTypesDeploymentManualUploadSourceManualUploadSource
        {
            /// <summary>
            /// GitSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentsourceconfig.html#cfn-amplifygen3-deployment-deploymentsourceconfig-gitsource
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DeploymentGitSource
            /// </summary>
            public Union<Humidifier.AmplifyGen3.DeploymentTypes.DeploymentGitSource, BaseFunction>? GitSource { get; set; }
            /// <summary>
            /// ManualUploadSource
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-amplifygen3-deployment-deploymentsourceconfig.html#cfn-amplifygen3-deployment-deploymentsourceconfig-manualuploadsource
            /// Required: False
            /// UpdateType: Mutable
            /// Type: DeploymentManualUploadSource
            /// </summary>
            public Union<Humidifier.AmplifyGen3.DeploymentTypes.DeploymentManualUploadSource, BaseFunction>? ManualUploadSource { get; set; }
        }
    }
}