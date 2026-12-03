namespace Humidifier.RedshiftServerless
{
    using global::System.Collections.Generic;
    using ExpressConfigurationTypes;

    public class ExpressConfiguration : Humidifier.Base.BaseResource, IHaveMaxCapacity
    {
        public class Attributes
        {
            public static string Endpoint =  "Endpoint" ;
            public static string WorkgroupName =  "WorkgroupName" ;
            public static string WorkgroupArn =  "WorkgroupArn" ;
            public static string DbName =  "DbName" ;
        }

        public override string AWSTypeName { get => AWS.RedshiftServerless.ExpressConfiguration; }
        /// <summary>
        /// ConfigParameters
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-redshiftserverless-expressconfiguration.html#cfn-redshiftserverless-expressconfiguration-configparameters
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: ConfigParameter
        /// </summary>
        public List<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> ConfigParameters { get; set; }
        /// <summary>
        /// LoggingConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-redshiftserverless-expressconfiguration.html#cfn-redshiftserverless-expressconfiguration-loggingconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: LoggingConfiguration
        /// </summary>
        public Humidifier.RedshiftServerless.ExpressConfigurationTypes.LoggingConfiguration LoggingConfiguration { get; set; }
        /// <summary>
        /// MaxCapacity
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-redshiftserverless-expressconfiguration.html#cfn-redshiftserverless-expressconfiguration-maxcapacity
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Integer
        /// </summary>
        public dynamic MaxCapacity { get; set; }
    }

    namespace ExpressConfigurationTypes
    {
        public class ConfigParameter : Humidifier.Base.BaseSubResource, IHaveParameterValue, IHaveParameterKey
        {
            /// <summary>
            /// ParameterValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-configparameter.html#cfn-redshiftserverless-expressconfiguration-configparameter-parametervalue
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ParameterValue { get; set; }
            /// <summary>
            /// ParameterKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-configparameter.html#cfn-redshiftserverless-expressconfiguration-configparameter-parameterkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ParameterKey { get; set; }
        }

        public class Endpoint : Humidifier.Base.BaseSubResource, IHavePort, IHaveAddress
        {
            /// <summary>
            /// Address
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-endpoint.html#cfn-redshiftserverless-expressconfiguration-endpoint-address
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Address { get; set; }
            /// <summary>
            /// Port
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-endpoint.html#cfn-redshiftserverless-expressconfiguration-endpoint-port
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic Port { get; set; }
        }

        public class LoggingConfiguration : Humidifier.Base.BaseSubResource, IHaveLogDestinationType, IHaveLogExports
        {
            /// <summary>
            /// S3TableKmsKeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-loggingconfiguration.html#cfn-redshiftserverless-expressconfiguration-loggingconfiguration-s3tablekmskeyid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic S3TableKmsKeyId { get; set; }
            /// <summary>
            /// S3TablePublishStatus
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-loggingconfiguration.html#cfn-redshiftserverless-expressconfiguration-loggingconfiguration-s3tablepublishstatus
            /// Required: False
            /// UpdateType: Mutable
            /// Type: S3TablePublishStatus
            /// </summary>
            public Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus S3TablePublishStatus { get; set; }
            /// <summary>
            /// S3TableGranularity
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-loggingconfiguration.html#cfn-redshiftserverless-expressconfiguration-loggingconfiguration-s3tablegranularity
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic S3TableGranularity { get; set; }
            /// <summary>
            /// S3TableAction
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-loggingconfiguration.html#cfn-redshiftserverless-expressconfiguration-loggingconfiguration-s3tableaction
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic S3TableAction { get; set; }
            /// <summary>
            /// LogDestinationType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-loggingconfiguration.html#cfn-redshiftserverless-expressconfiguration-loggingconfiguration-logdestinationtype
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic LogDestinationType { get; set; }
            /// <summary>
            /// LogExports
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-loggingconfiguration.html#cfn-redshiftserverless-expressconfiguration-loggingconfiguration-logexports
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic LogExports { get; set; }
            /// <summary>
            /// S3TableNames
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-loggingconfiguration.html#cfn-redshiftserverless-expressconfiguration-loggingconfiguration-s3tablenames
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic S3TableNames { get; set; }
        }

        public class S3TablePublishStatus : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// EnabledAll
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-s3tablepublishstatus.html#cfn-redshiftserverless-expressconfiguration-s3tablepublishstatus-enabledall
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public dynamic EnabledAll { get; set; }
            /// <summary>
            /// S3TableNamespace
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-s3tablepublishstatus.html#cfn-redshiftserverless-expressconfiguration-s3tablepublishstatus-s3tablenamespace
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic S3TableNamespace { get; set; }
            /// <summary>
            /// LastIngestionTimes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-s3tablepublishstatus.html#cfn-redshiftserverless-expressconfiguration-s3tablepublishstatus-lastingestiontimes
            /// Required: False
            /// UpdateType: Mutable
            /// Type: Map
            /// PrimitiveItemType: String
            /// </summary>
            public Dictionary<string, dynamic> LastIngestionTimes { get; set; }
            /// <summary>
            /// S3Tables
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-redshiftserverless-expressconfiguration-s3tablepublishstatus.html#cfn-redshiftserverless-expressconfiguration-s3tablepublishstatus-s3tables
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic S3Tables { get; set; }
        }
    }
}