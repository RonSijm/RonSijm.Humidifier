namespace Humidifier.ObservabilityAdmin
{
    using global::System.Collections.Generic;
    using ConnectorTypes;

    public class Connector : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveObservabilityAdminConnectorTypesTelemetryManifestTelemetryManifest, IHaveObservabilityAdminConnectorTypesConnectorConfigurationConnectorConfiguration, IHaveRoleArn, IHaveName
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
        public Union<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest, BaseFunction>? TelemetryManifest { get; set; }

        /// <summary>
        /// ConnectorConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-observabilityadmin-connector.html#cfn-observabilityadmin-connector-connectorconfiguration
        /// Required: True
        /// UpdateType: Immutable
        /// Type: ConnectorConfiguration
        /// </summary>
        [Required]
        public Union<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration, BaseFunction>? ConnectorConfiguration { get; set; }

        /// <summary>
        /// RoleArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-observabilityadmin-connector.html#cfn-observabilityadmin-connector-rolearn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? RoleArn { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-observabilityadmin-connector.html#cfn-observabilityadmin-connector-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace ConnectorTypes
    {
        public class AwsManaged : Humidifier.Base.BaseSubResource, IHaveRetentionDays_Integer
        {
            /// <summary>
            /// RetentionDays
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-awsmanaged.html#cfn-observabilityadmin-connector-awsmanaged-retentiondays
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? RetentionDays { get; set; }
        }

        public class AzureConnectorConfiguration : Humidifier.Base.BaseSubResource, IHaveTenantIdentifier, IHaveClientIdentifier
        {
            /// <summary>
            /// TenantIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureconnectorconfiguration.html#cfn-observabilityadmin-connector-azureconnectorconfiguration-tenantidentifier
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TenantIdentifier { get; set; }
            /// <summary>
            /// ClientIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureconnectorconfiguration.html#cfn-observabilityadmin-connector-azureconnectorconfiguration-clientidentifier
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? ClientIdentifier { get; set; }
        }

        public class AzureEventHubConfiguration : Humidifier.Base.BaseSubResource, IHaveTier, IHavePartitionCount_Integer
        {
            /// <summary>
            /// Tier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureeventhubconfiguration.html#cfn-observabilityadmin-connector-azureeventhubconfiguration-tier
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Tier { get; set; }
            /// <summary>
            /// PartitionCount
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureeventhubconfiguration.html#cfn-observabilityadmin-connector-azureeventhubconfiguration-partitioncount
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? PartitionCount { get; set; }
        }

        public class AzureFlowLogStorageAccountScope : Humidifier.Base.BaseSubResource, IHaveRegion, IHaveStringListOfStorageAccountIds
        {
            /// <summary>
            /// Region
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureflowlogstorageaccountscope.html#cfn-observabilityadmin-connector-azureflowlogstorageaccountscope-region
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Region { get; set; }
            /// <summary>
            /// StorageAccountIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureflowlogstorageaccountscope.html#cfn-observabilityadmin-connector-azureflowlogstorageaccountscope-storageaccountids
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? StorageAccountIds { get; set; }
        }

        public class AzureFlowLogsInfrastructure : Humidifier.Base.BaseSubResource, IHaveObservabilityAdminConnectorTypesCustomerManagedCustomerManaged, IHaveObservabilityAdminConnectorTypesAwsManagedAwsManaged
        {
            /// <summary>
            /// CustomerManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureflowlogsinfrastructure.html#cfn-observabilityadmin-connector-azureflowlogsinfrastructure-customermanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomerManaged
            /// </summary>
            public Union<Humidifier.ObservabilityAdmin.ConnectorTypes.CustomerManaged, BaseFunction>? CustomerManaged { get; set; }
            /// <summary>
            /// AwsManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureflowlogsinfrastructure.html#cfn-observabilityadmin-connector-azureflowlogsinfrastructure-awsmanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AwsManaged
            /// </summary>
            public Union<Humidifier.ObservabilityAdmin.ConnectorTypes.AwsManaged, BaseFunction>? AwsManaged { get; set; }
        }

        public class AzureInfrastructure : Humidifier.Base.BaseSubResource, IHaveSubscriptionId, IHaveObservabilityAdminConnectorTypesAzureFlowLogsInfrastructureFlowLogs, IHaveListOfObservabilityAdminConnectorTypesAzureEventHubConfigurationEventHubs
        {
            /// <summary>
            /// SubscriptionId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureinfrastructure.html#cfn-observabilityadmin-connector-azureinfrastructure-subscriptionid
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SubscriptionId { get; set; }
            /// <summary>
            /// FlowLogs
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureinfrastructure.html#cfn-observabilityadmin-connector-azureinfrastructure-flowlogs
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AzureFlowLogsInfrastructure
            /// </summary>
            public Union<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure, BaseFunction>? FlowLogs { get; set; }
            /// <summary>
            /// EventHubs
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureinfrastructure.html#cfn-observabilityadmin-connector-azureinfrastructure-eventhubs
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: AzureEventHubConfiguration
            /// </summary>
            public Union<IReadOnlyList<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureEventHubConfiguration>, IReadOnlyList<Union<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureEventHubConfiguration, BaseFunction>>, BaseFunction>? EventHubs { get; set; }
        }

        public class AzureResourceIdScope : Humidifier.Base.BaseSubResource, IHaveStringListOfResourceIds, IHaveRegion
        {
            /// <summary>
            /// ResourceIds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureresourceidscope.html#cfn-observabilityadmin-connector-azureresourceidscope-resourceids
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? ResourceIds { get; set; }
            /// <summary>
            /// Region
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azureresourceidscope.html#cfn-observabilityadmin-connector-azureresourceidscope-region
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Region { get; set; }
        }

        public class AzureScope : Humidifier.Base.BaseSubResource, IHaveStringListOfResourceTypes, IHaveObservabilityAdminConnectorTypesAzureSubscriptionScopeSubscriptions, IHaveListOfObservabilityAdminConnectorTypesTagFilterTagFilters, IHaveStringListOfRegions, IHaveListOfObservabilityAdminConnectorTypesAzureResourceIdScopeResources
        {
            /// <summary>
            /// ResourceTypes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescope.html#cfn-observabilityadmin-connector-azurescope-resourcetypes
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? ResourceTypes { get; set; }
            /// <summary>
            /// Subscriptions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescope.html#cfn-observabilityadmin-connector-azurescope-subscriptions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AzureSubscriptionScope
            /// </summary>
            public Union<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureSubscriptionScope, BaseFunction>? Subscriptions { get; set; }
            /// <summary>
            /// TagFilters
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescope.html#cfn-observabilityadmin-connector-azurescope-tagfilters
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: TagFilter
            /// </summary>
            public Union<IReadOnlyList<Humidifier.ObservabilityAdmin.ConnectorTypes.TagFilter>, IReadOnlyList<Union<Humidifier.ObservabilityAdmin.ConnectorTypes.TagFilter, BaseFunction>>, BaseFunction>? TagFilters { get; set; }
            /// <summary>
            /// Regions
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescope.html#cfn-observabilityadmin-connector-azurescope-regions
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Regions { get; set; }
            /// <summary>
            /// Resources
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescope.html#cfn-observabilityadmin-connector-azurescope-resources
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: AzureResourceIdScope
            /// </summary>
            public Union<IReadOnlyList<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureResourceIdScope>, IReadOnlyList<Union<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureResourceIdScope, BaseFunction>>, BaseFunction>? Resources { get; set; }
        }

        public class AzureScopeItem : Humidifier.Base.BaseSubResource, IHaveObservabilityAdminConnectorTypesAzureScopeScope, IHaveStringListOfTelemetryTypes
        {
            /// <summary>
            /// Scope
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescopeitem.html#cfn-observabilityadmin-connector-azurescopeitem-scope
            /// Required: True
            /// UpdateType: Mutable
            /// Type: AzureScope
            /// </summary>
            public Union<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureScope, BaseFunction>? Scope { get; set; }
            /// <summary>
            /// TelemetryTypes
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azurescopeitem.html#cfn-observabilityadmin-connector-azurescopeitem-telemetrytypes
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? TelemetryTypes { get; set; }
        }

        public class AzureSubscriptionScope : Humidifier.Base.BaseSubResource, IHaveAll_Json, IHaveStringListOfIds
        {
            /// <summary>
            /// All
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azuresubscriptionscope.html#cfn-observabilityadmin-connector-azuresubscriptionscope-all
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? All { get; set; }
            /// <summary>
            /// Ids
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-azuresubscriptionscope.html#cfn-observabilityadmin-connector-azuresubscriptionscope-ids
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Ids { get; set; }
        }

        public class ConnectorConfiguration : Humidifier.Base.BaseSubResource, IHaveObservabilityAdminConnectorTypesAzureConnectorConfigurationAzure
        {
            /// <summary>
            /// Azure
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-connectorconfiguration.html#cfn-observabilityadmin-connector-connectorconfiguration-azure
            /// Required: True
            /// UpdateType: Immutable
            /// Type: AzureConnectorConfiguration
            /// </summary>
            public Union<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureConnectorConfiguration, BaseFunction>? Azure { get; set; }
        }

        public class CustomerManaged : Humidifier.Base.BaseSubResource, IHaveListOfObservabilityAdminConnectorTypesAzureFlowLogStorageAccountScopeStorageAccounts
        {
            /// <summary>
            /// StorageAccounts
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-customermanaged.html#cfn-observabilityadmin-connector-customermanaged-storageaccounts
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: AzureFlowLogStorageAccountScope
            /// </summary>
            public Union<IReadOnlyList<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogStorageAccountScope>, IReadOnlyList<Union<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogStorageAccountScope, BaseFunction>>, BaseFunction>? StorageAccounts { get; set; }
        }

        public class TagFilter : Humidifier.Base.BaseSubResource, IHaveStringListOfValues, IHaveKey
        {
            /// <summary>
            /// Values
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-tagfilter.html#cfn-observabilityadmin-connector-tagfilter-values
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? Values { get; set; }
            /// <summary>
            /// Key
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-tagfilter.html#cfn-observabilityadmin-connector-tagfilter-key
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Key { get; set; }
        }

        public class TelemetryManifest : Humidifier.Base.BaseSubResource, IHaveObservabilityAdminConnectorTypesTelemetryManifestInfrastructureInfrastructure, IHaveObservabilityAdminConnectorTypesTelemetryManifestSourceSource
        {
            /// <summary>
            /// Infrastructure
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-telemetrymanifest.html#cfn-observabilityadmin-connector-telemetrymanifest-infrastructure
            /// Required: False
            /// UpdateType: Mutable
            /// Type: TelemetryManifestInfrastructure
            /// </summary>
            public Union<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestInfrastructure, BaseFunction>? Infrastructure { get; set; }
            /// <summary>
            /// Source
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-telemetrymanifest.html#cfn-observabilityadmin-connector-telemetrymanifest-source
            /// Required: True
            /// UpdateType: Mutable
            /// Type: TelemetryManifestSource
            /// </summary>
            public Union<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestSource, BaseFunction>? Source { get; set; }
        }

        public class TelemetryManifestInfrastructure : Humidifier.Base.BaseSubResource, IHaveObservabilityAdminConnectorTypesAzureInfrastructureAzure
        {
            /// <summary>
            /// Azure
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-telemetrymanifestinfrastructure.html#cfn-observabilityadmin-connector-telemetrymanifestinfrastructure-azure
            /// Required: True
            /// UpdateType: Mutable
            /// Type: AzureInfrastructure
            /// </summary>
            public Union<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure, BaseFunction>? Azure { get; set; }
        }

        public class TelemetryManifestSource : Humidifier.Base.BaseSubResource, IHaveListOfObservabilityAdminConnectorTypesAzureScopeItemAzure
        {
            /// <summary>
            /// Azure
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-observabilityadmin-connector-telemetrymanifestsource.html#cfn-observabilityadmin-connector-telemetrymanifestsource-azure
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: AzureScopeItem
            /// </summary>
            public Union<IReadOnlyList<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureScopeItem>, IReadOnlyList<Union<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureScopeItem, BaseFunction>>, BaseFunction>? Azure { get; set; }
        }
    }
}