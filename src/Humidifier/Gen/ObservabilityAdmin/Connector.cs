namespace Humidifier.ObservabilityAdmin
{
    using global::System.Collections.Generic;
    using ConnectorTypes;

    public class Connector : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveRoleArn
    {
        public class Attributes
        {
            public static string Arn =  "Arn" ;
            public static string Provider =  "Provider" ;
        }

        public override string AWSTypeName { get => AWS.ObservabilityAdmin.Connector; }
        /// <summary>
        /// TelemetryManifest
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-observabilityadmin-connector.html#cfn-observabilityadmin-connector-telemetrymanifest
        /// Required: False
        /// UpdateType: Mutable
        /// Type: TelemetryManifest
        /// </summary>
        public Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest TelemetryManifest { get; set; }

        /// <summary>
        /// ConnectorConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-observabilityadmin-connector.html#cfn-observabilityadmin-connector-connectorconfiguration
        /// Required: True
        /// UpdateType: Immutable
        /// Type: ConnectorConfiguration
        /// </summary>
        [Required]
        public Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration ConnectorConfiguration { get; set; }

        /// <summary>
        /// RoleArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-observabilityadmin-connector.html#cfn-observabilityadmin-connector-rolearn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic RoleArn { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-observabilityadmin-connector.html#cfn-observabilityadmin-connector-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace ConnectorTypes
    {
        public class AwsManaged : Humidifier.Base.BaseSubResource, IHaveRetentionDays
        {
            /// <summary>
            /// RetentionDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-awsmanaged.html#cfn-observabilityadmin-connector-awsmanaged-retentiondays
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic RetentionDays { get; set; }
        }

        public class AzureConnectorConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// TenantIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureconnectorconfiguration.html#cfn-observabilityadmin-connector-azureconnectorconfiguration-tenantidentifier
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TenantIdentifier { get; set; }
            /// <summary>
            /// ClientIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureconnectorconfiguration.html#cfn-observabilityadmin-connector-azureconnectorconfiguration-clientidentifier
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic ClientIdentifier { get; set; }
        }

        public class AzureEventHubConfiguration : Humidifier.Base.BaseSubResource, IHaveTier
        {
            /// <summary>
            /// Tier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureeventhubconfiguration.html#cfn-observabilityadmin-connector-azureeventhubconfiguration-tier
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Tier { get; set; }
            /// <summary>
            /// PartitionCount
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureeventhubconfiguration.html#cfn-observabilityadmin-connector-azureeventhubconfiguration-partitioncount
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic PartitionCount { get; set; }
        }

        public class AzureFlowLogStorageAccountScope : Humidifier.Base.BaseSubResource, IHaveRegion
        {
            /// <summary>
            /// Region
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureflowlogstorageaccountscope.html#cfn-observabilityadmin-connector-azureflowlogstorageaccountscope-region
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Region { get; set; }
            /// <summary>
            /// StorageAccountIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureflowlogstorageaccountscope.html#cfn-observabilityadmin-connector-azureflowlogstorageaccountscope-storageaccountids
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic StorageAccountIds { get; set; }
        }

        public class AzureFlowLogsInfrastructure : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// CustomerManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureflowlogsinfrastructure.html#cfn-observabilityadmin-connector-azureflowlogsinfrastructure-customermanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomerManaged
            /// </summary>
            public Humidifier.ObservabilityAdmin.ConnectorTypes.CustomerManaged CustomerManaged { get; set; }
            /// <summary>
            /// AwsManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureflowlogsinfrastructure.html#cfn-observabilityadmin-connector-azureflowlogsinfrastructure-awsmanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AwsManaged
            /// </summary>
            public Humidifier.ObservabilityAdmin.ConnectorTypes.AwsManaged AwsManaged { get; set; }
        }

        public class AzureInfrastructure : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// SubscriptionId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureinfrastructure.html#cfn-observabilityadmin-connector-azureinfrastructure-subscriptionid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SubscriptionId { get; set; }
            /// <summary>
            /// FlowLogs
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureinfrastructure.html#cfn-observabilityadmin-connector-azureinfrastructure-flowlogs
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AzureFlowLogsInfrastructure
            /// </summary>
            public Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure FlowLogs { get; set; }
            /// <summary>
            /// EventHubs
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureinfrastructure.html#cfn-observabilityadmin-connector-azureinfrastructure-eventhubs
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: AzureEventHubConfiguration
            /// </summary>
            public List<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureEventHubConfiguration> EventHubs { get; set; }
        }

        public class AzureResourceIdScope : Humidifier.Base.BaseSubResource, IHaveRegion
        {
            /// <summary>
            /// ResourceIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureresourceidscope.html#cfn-observabilityadmin-connector-azureresourceidscope-resourceids
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic ResourceIds { get; set; }
            /// <summary>
            /// Region
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureresourceidscope.html#cfn-observabilityadmin-connector-azureresourceidscope-region
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Region { get; set; }
        }

        public class AzureScope : Humidifier.Base.BaseSubResource, IHaveRegions, IHaveResourceTypes
        {
            /// <summary>
            /// ResourceTypes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescope.html#cfn-observabilityadmin-connector-azurescope-resourcetypes
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic ResourceTypes { get; set; }
            /// <summary>
            /// Subscriptions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescope.html#cfn-observabilityadmin-connector-azurescope-subscriptions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AzureSubscriptionScope
            /// </summary>
            public Humidifier.ObservabilityAdmin.ConnectorTypes.AzureSubscriptionScope Subscriptions { get; set; }
            /// <summary>
            /// TagFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescope.html#cfn-observabilityadmin-connector-azurescope-tagfilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: TagFilter
            /// </summary>
            public List<Humidifier.ObservabilityAdmin.ConnectorTypes.TagFilter> TagFilters { get; set; }
            /// <summary>
            /// Regions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescope.html#cfn-observabilityadmin-connector-azurescope-regions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Regions { get; set; }
            /// <summary>
            /// Resources
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescope.html#cfn-observabilityadmin-connector-azurescope-resources
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: AzureResourceIdScope
            /// </summary>
            public List<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureResourceIdScope> Resources { get; set; }
        }

        public class AzureScopeItem : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Scope
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescopeitem.html#cfn-observabilityadmin-connector-azurescopeitem-scope
            /// Required: True
            /// UpdateType: Mutable
            /// Type: AzureScope
            /// </summary>
            public Humidifier.ObservabilityAdmin.ConnectorTypes.AzureScope Scope { get; set; }
            /// <summary>
            /// TelemetryTypes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescopeitem.html#cfn-observabilityadmin-connector-azurescopeitem-telemetrytypes
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic TelemetryTypes { get; set; }
        }

        public class AzureSubscriptionScope : Humidifier.Base.BaseSubResource, IHaveAll
        {
            /// <summary>
            /// All
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azuresubscriptionscope.html#cfn-observabilityadmin-connector-azuresubscriptionscope-all
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic All { get; set; }
            /// <summary>
            /// Ids
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azuresubscriptionscope.html#cfn-observabilityadmin-connector-azuresubscriptionscope-ids
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Ids { get; set; }
        }

        public class ConnectorConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Azure
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-connectorconfiguration.html#cfn-observabilityadmin-connector-connectorconfiguration-azure
            /// Required: True
            /// UpdateType: Immutable
            /// Type: AzureConnectorConfiguration
            /// </summary>
            public Humidifier.ObservabilityAdmin.ConnectorTypes.AzureConnectorConfiguration Azure { get; set; }
        }

        public class CustomerManaged : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// StorageAccounts
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-customermanaged.html#cfn-observabilityadmin-connector-customermanaged-storageaccounts
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: AzureFlowLogStorageAccountScope
            /// </summary>
            public List<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogStorageAccountScope> StorageAccounts { get; set; }
        }

        public class TagFilter : Humidifier.Base.BaseSubResource, IHaveKey, IHaveValues
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-tagfilter.html#cfn-observabilityadmin-connector-tagfilter-values
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic Values { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-tagfilter.html#cfn-observabilityadmin-connector-tagfilter-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Key { get; set; }
        }

        public class TelemetryManifest : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Infrastructure
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-telemetrymanifest.html#cfn-observabilityadmin-connector-telemetrymanifest-infrastructure
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TelemetryManifestInfrastructure
            /// </summary>
            public Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestInfrastructure Infrastructure { get; set; }
            /// <summary>
            /// Source
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-telemetrymanifest.html#cfn-observabilityadmin-connector-telemetrymanifest-source
            /// Required: True
            /// UpdateType: Mutable
            /// Type: TelemetryManifestSource
            /// </summary>
            public Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestSource Source { get; set; }
        }

        public class TelemetryManifestInfrastructure : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Azure
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-telemetrymanifestinfrastructure.html#cfn-observabilityadmin-connector-telemetrymanifestinfrastructure-azure
            /// Required: True
            /// UpdateType: Mutable
            /// Type: AzureInfrastructure
            /// </summary>
            public Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure Azure { get; set; }
        }

        public class TelemetryManifestSource : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// Azure
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-telemetrymanifestsource.html#cfn-observabilityadmin-connector-telemetrymanifestsource-azure
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: AzureScopeItem
            /// </summary>
            public List<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureScopeItem> Azure { get; set; }
        }
    }
}