namespace Humidifier.EventsV2
{
    using global::System.Collections.Generic;
    using EventSourceTypes;

    public class EventSource : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveEventsV2EventSourceTypesEventSourceDetailsDetails, IHaveDescription, IHaveEventsV2EventSourceTypesEventSourceConfigurationConfiguration, IHaveName, IHaveEventBusArn
    {
        public class Attributes
        {
            public static string Revoked =  "Revoked" ;
            public static string State =  "State" ;
            public static string CreationTime =  "CreationTime" ;
            public static string LastModifiedTime =  "LastModifiedTime" ;
            public static string EventSourceArn =  "EventSourceArn" ;
        }

        public override string AWSTypeName { get => AWS.EventsV2.EventSource; }
        /// <summary>
        /// Details
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-eventsv2-eventsource.html#cfn-eventsv2-eventsource-details
        /// Required: False
        /// UpdateType: Mutable
        /// Type: EventSourceDetails
        /// </summary>
        public Union<Humidifier.EventsV2.EventSourceTypes.EventSourceDetails, BaseFunction>? Details { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-eventsv2-eventsource.html#cfn-eventsv2-eventsource-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }

        /// <summary>
        /// Configuration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-eventsv2-eventsource.html#cfn-eventsv2-eventsource-configuration
        /// Required: True
        /// UpdateType: Mutable
        /// Type: EventSourceConfiguration
        /// </summary>
        [Required]
        public Union<Humidifier.EventsV2.EventSourceTypes.EventSourceConfiguration, BaseFunction>? Configuration { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-eventsv2-eventsource.html#cfn-eventsv2-eventsource-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }

        /// <summary>
        /// EventBusArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-eventsv2-eventsource.html#cfn-eventsv2-eventsource-eventbusarn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? EventBusArn { get; set; }
    }

    namespace EventSourceTypes
    {
        public class AwsServiceEventsConfiguration : Humidifier.Base.BaseSubResource, IHaveAwsService, IHavePattern, IHaveEventsV2EventSourceTypesOnFailureConfigurationOnFailureConfiguration
        {
            /// <summary>
            /// AwsService
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-awsserviceeventsconfiguration.html#cfn-eventsv2-eventsource-awsserviceeventsconfiguration-awsservice
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AwsService { get; set; }
            /// <summary>
            /// Pattern
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-awsserviceeventsconfiguration.html#cfn-eventsv2-eventsource-awsserviceeventsconfiguration-pattern
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Pattern { get; set; }
            /// <summary>
            /// OnFailureConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-awsserviceeventsconfiguration.html#cfn-eventsv2-eventsource-awsserviceeventsconfiguration-onfailureconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnFailureConfiguration
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.OnFailureConfiguration, BaseFunction>? OnFailureConfiguration { get; set; }
        }

        public class EventSourceConfiguration : Humidifier.Base.BaseSubResource, IHaveEventsV2EventSourceTypesAwsServiceEventsConfigurationAwsServiceEventsConfiguration, IHaveEventsV2EventSourceTypesPartnerEventsConfigurationPartnerEventsConfiguration, IHaveEventsV2EventSourceTypesWebhookEventsConfigurationWebhookEventsConfiguration
        {
            /// <summary>
            /// AwsServiceEventsConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-eventsourceconfiguration.html#cfn-eventsv2-eventsource-eventsourceconfiguration-awsserviceeventsconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AwsServiceEventsConfiguration
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.AwsServiceEventsConfiguration, BaseFunction>? AwsServiceEventsConfiguration { get; set; }
            /// <summary>
            /// PartnerEventsConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-eventsourceconfiguration.html#cfn-eventsv2-eventsource-eventsourceconfiguration-partnereventsconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: PartnerEventsConfiguration
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.PartnerEventsConfiguration, BaseFunction>? PartnerEventsConfiguration { get; set; }
            /// <summary>
            /// WebhookEventsConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-eventsourceconfiguration.html#cfn-eventsv2-eventsource-eventsourceconfiguration-webhookeventsconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookEventsConfiguration
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.WebhookEventsConfiguration, BaseFunction>? WebhookEventsConfiguration { get; set; }
        }

        public class EventSourceDetails : Humidifier.Base.BaseSubResource, IHaveEventsV2EventSourceTypesWebhookDetailsWebhookDetails
        {
            /// <summary>
            /// WebhookDetails
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-eventsourcedetails.html#cfn-eventsv2-eventsource-eventsourcedetails-webhookdetails
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookDetails
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.WebhookDetails, BaseFunction>? WebhookDetails { get; set; }
        }

        public class LogConfiguration : Humidifier.Base.BaseSubResource, IHaveIncludePayload, IHaveLevel
        {
            /// <summary>
            /// IncludePayload
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-logconfiguration.html#cfn-eventsv2-eventsource-logconfiguration-includepayload
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? IncludePayload { get; set; }
            /// <summary>
            /// Level
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-logconfiguration.html#cfn-eventsv2-eventsource-logconfiguration-level
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Level { get; set; }
        }

        public class OnFailureConfiguration : Humidifier.Base.BaseSubResource, IHaveArn
        {
            /// <summary>
            /// Arn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-onfailureconfiguration.html#cfn-eventsv2-eventsource-onfailureconfiguration-arn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Arn { get; set; }
        }

        public class PartnerEventsConfiguration : Humidifier.Base.BaseSubResource, IHavePattern, IHaveEventsV2EventSourceTypesOnFailureConfigurationOnFailureConfiguration, IHavePartnerEventSourceArn, IHavePartnerBusKmsKeyIdentifier
        {
            /// <summary>
            /// Pattern
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-partnereventsconfiguration.html#cfn-eventsv2-eventsource-partnereventsconfiguration-pattern
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Pattern { get; set; }
            /// <summary>
            /// OnFailureConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-partnereventsconfiguration.html#cfn-eventsv2-eventsource-partnereventsconfiguration-onfailureconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnFailureConfiguration
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.OnFailureConfiguration, BaseFunction>? OnFailureConfiguration { get; set; }
            /// <summary>
            /// PartnerEventSourceArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-partnereventsconfiguration.html#cfn-eventsv2-eventsource-partnereventsconfiguration-partnereventsourcearn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? PartnerEventSourceArn { get; set; }
            /// <summary>
            /// PartnerBusKmsKeyIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-partnereventsconfiguration.html#cfn-eventsv2-eventsource-partnereventsconfiguration-partnerbuskmskeyidentifier
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? PartnerBusKmsKeyIdentifier { get; set; }
        }

        public class WebhookAuthConfiguration : Humidifier.Base.BaseSubResource, IHaveEventsV2EventSourceTypesWebhookStaticTokenAuthConfigurationStaticTokenAuthConfiguration, IHaveEventsV2EventSourceTypesWebhookBasicHttpAuthConfigurationBasicHttpAuthConfiguration, IHaveEventsV2EventSourceTypesWebhookHmacAuthConfigurationHmacAuthConfiguration
        {
            /// <summary>
            /// StaticTokenAuthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookauthconfiguration.html#cfn-eventsv2-eventsource-webhookauthconfiguration-statictokenauthconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookStaticTokenAuthConfiguration
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.WebhookStaticTokenAuthConfiguration, BaseFunction>? StaticTokenAuthConfiguration { get; set; }
            /// <summary>
            /// BasicHttpAuthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookauthconfiguration.html#cfn-eventsv2-eventsource-webhookauthconfiguration-basichttpauthconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookBasicHttpAuthConfiguration
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.WebhookBasicHttpAuthConfiguration, BaseFunction>? BasicHttpAuthConfiguration { get; set; }
            /// <summary>
            /// HmacAuthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookauthconfiguration.html#cfn-eventsv2-eventsource-webhookauthconfiguration-hmacauthconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookHmacAuthConfiguration
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.WebhookHmacAuthConfiguration, BaseFunction>? HmacAuthConfiguration { get; set; }
        }

        public class WebhookBasicHttpAuthConfiguration : Humidifier.Base.BaseSubResource, IHaveUsername, IHavePassword
        {
            /// <summary>
            /// Username
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookbasichttpauthconfiguration.html#cfn-eventsv2-eventsource-webhookbasichttpauthconfiguration-username
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Username { get; set; }
            /// <summary>
            /// Password
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookbasichttpauthconfiguration.html#cfn-eventsv2-eventsource-webhookbasichttpauthconfiguration-password
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Password { get; set; }
        }

        public class WebhookDeduplicationConfiguration : Humidifier.Base.BaseSubResource, IHaveDeduplicationType
        {
            /// <summary>
            /// DeduplicationType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookdeduplicationconfiguration.html#cfn-eventsv2-eventsource-webhookdeduplicationconfiguration-deduplicationtype
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? DeduplicationType { get; set; }
        }

        public class WebhookDetails : Humidifier.Base.BaseSubResource, IHaveWebhookUrl, IHaveSecretArn
        {
            /// <summary>
            /// WebhookUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookdetails.html#cfn-eventsv2-eventsource-webhookdetails-webhookurl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? WebhookUrl { get; set; }
            /// <summary>
            /// SecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookdetails.html#cfn-eventsv2-eventsource-webhookdetails-secretarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SecretArn { get; set; }
        }

        public class WebhookEventsConfiguration : Humidifier.Base.BaseSubResource, IHaveKmsKeyIdentifier, IHaveStringListOfMetadataHttpHeaders, IHaveEventsV2EventSourceTypesWebhookAuthConfigurationAuthConfiguration, IHaveEventsV2EventSourceTypesWebhookDeduplicationConfigurationDeduplicationConfiguration, IHaveEventsV2EventSourceTypesLogConfigurationLogConfiguration, IHaveRoleArn
        {
            /// <summary>
            /// KmsKeyIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-kmskeyidentifier
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? KmsKeyIdentifier { get; set; }
            /// <summary>
            /// MetadataHttpHeaders
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-metadatahttpheaders
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? MetadataHttpHeaders { get; set; }
            /// <summary>
            /// AuthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-authconfiguration
            /// Required: True
            /// UpdateType: Mutable
            /// Type: WebhookAuthConfiguration
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.WebhookAuthConfiguration, BaseFunction>? AuthConfiguration { get; set; }
            /// <summary>
            /// DeduplicationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-deduplicationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookDeduplicationConfiguration
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.WebhookDeduplicationConfiguration, BaseFunction>? DeduplicationConfiguration { get; set; }
            /// <summary>
            /// LogConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-logconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: LogConfiguration
            /// </summary>
            public Union<Humidifier.EventsV2.EventSourceTypes.LogConfiguration, BaseFunction>? LogConfiguration { get; set; }
            /// <summary>
            /// RoleArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-rolearn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? RoleArn { get; set; }
        }

        public class WebhookHmacAuthConfiguration : Humidifier.Base.BaseSubResource, IHaveTimestampHttpHeader, IHaveTimestampPrefix, IHaveDelimiter, IHaveTimestampToleranceInSeconds_Integer, IHaveSignatureHttpHeader, IHaveSignaturePrefix, IHaveEncoding, IHaveSignedMessageComposition, IHaveSecretEncoding, IHaveSecretValue, IHaveAlgorithm, IHaveMessageIdHttpHeader
        {
            /// <summary>
            /// TimestampHttpHeader
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-timestamphttpheader
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TimestampHttpHeader { get; set; }
            /// <summary>
            /// TimestampPrefix
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-timestampprefix
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TimestampPrefix { get; set; }
            /// <summary>
            /// Delimiter
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-delimiter
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Delimiter { get; set; }
            /// <summary>
            /// TimestampToleranceInSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-timestamptoleranceinseconds
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? TimestampToleranceInSeconds { get; set; }
            /// <summary>
            /// SignatureHttpHeader
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-signaturehttpheader
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SignatureHttpHeader { get; set; }
            /// <summary>
            /// SignaturePrefix
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-signatureprefix
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SignaturePrefix { get; set; }
            /// <summary>
            /// Encoding
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-encoding
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Encoding { get; set; }
            /// <summary>
            /// SignedMessageComposition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-signedmessagecomposition
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SignedMessageComposition { get; set; }
            /// <summary>
            /// SecretEncoding
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-secretencoding
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SecretEncoding { get; set; }
            /// <summary>
            /// SecretValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-secretvalue
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SecretValue { get; set; }
            /// <summary>
            /// Algorithm
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-algorithm
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Algorithm { get; set; }
            /// <summary>
            /// MessageIdHttpHeader
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-messageidhttpheader
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? MessageIdHttpHeader { get; set; }
        }

        public class WebhookStaticTokenAuthConfiguration : Humidifier.Base.BaseSubResource, IHaveTokenHttpHeader, IHaveSecretValue
        {
            /// <summary>
            /// TokenHttpHeader
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookstatictokenauthconfiguration.html#cfn-eventsv2-eventsource-webhookstatictokenauthconfiguration-tokenhttpheader
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TokenHttpHeader { get; set; }
            /// <summary>
            /// SecretValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookstatictokenauthconfiguration.html#cfn-eventsv2-eventsource-webhookstatictokenauthconfiguration-secretvalue
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SecretValue { get; set; }
        }
    }
}