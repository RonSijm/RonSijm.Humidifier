namespace Humidifier.EventsV2
{
    using global::System.Collections.Generic;
    using EventSourceTypes;

    public class EventSource : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveDescription, IHaveEventBusArn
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
        public Humidifier.EventsV2.EventSourceTypes.EventSourceDetails Details { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-eventsv2-eventsource.html#cfn-eventsv2-eventsource-description
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Description { get; set; }

        /// <summary>
        /// Configuration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-eventsv2-eventsource.html#cfn-eventsv2-eventsource-configuration
        /// Required: True
        /// UpdateType: Mutable
        /// Type: EventSourceConfiguration
        /// </summary>
        [Required]
        public Humidifier.EventsV2.EventSourceTypes.EventSourceConfiguration Configuration { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-eventsv2-eventsource.html#cfn-eventsv2-eventsource-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }

        /// <summary>
        /// EventBusArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-eventsv2-eventsource.html#cfn-eventsv2-eventsource-eventbusarn
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public dynamic EventBusArn { get; set; }
    }

    namespace EventSourceTypes
    {
        public class AwsServiceEventsConfiguration : Humidifier.Base.BaseSubResource, IHavePattern
        {
            /// <summary>
            /// AwsService
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-awsserviceeventsconfiguration.html#cfn-eventsv2-eventsource-awsserviceeventsconfiguration-awsservice
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic AwsService { get; set; }
            /// <summary>
            /// Pattern
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-awsserviceeventsconfiguration.html#cfn-eventsv2-eventsource-awsserviceeventsconfiguration-pattern
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Pattern { get; set; }
            /// <summary>
            /// OnFailureConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-awsserviceeventsconfiguration.html#cfn-eventsv2-eventsource-awsserviceeventsconfiguration-onfailureconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnFailureConfiguration
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.OnFailureConfiguration OnFailureConfiguration { get; set; }
        }

        public class EventSourceConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// AwsServiceEventsConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-eventsourceconfiguration.html#cfn-eventsv2-eventsource-eventsourceconfiguration-awsserviceeventsconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: AwsServiceEventsConfiguration
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.AwsServiceEventsConfiguration AwsServiceEventsConfiguration { get; set; }
            /// <summary>
            /// PartnerEventsConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-eventsourceconfiguration.html#cfn-eventsv2-eventsource-eventsourceconfiguration-partnereventsconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: PartnerEventsConfiguration
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.PartnerEventsConfiguration PartnerEventsConfiguration { get; set; }
            /// <summary>
            /// WebhookEventsConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-eventsourceconfiguration.html#cfn-eventsv2-eventsource-eventsourceconfiguration-webhookeventsconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookEventsConfiguration
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.WebhookEventsConfiguration WebhookEventsConfiguration { get; set; }
        }

        public class EventSourceDetails : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// WebhookDetails
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-eventsourcedetails.html#cfn-eventsv2-eventsource-eventsourcedetails-webhookdetails
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookDetails
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.WebhookDetails WebhookDetails { get; set; }
        }

        public class LogConfiguration : Humidifier.Base.BaseSubResource, IHaveLevel
        {
            /// <summary>
            /// IncludePayload
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-logconfiguration.html#cfn-eventsv2-eventsource-logconfiguration-includepayload
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic IncludePayload { get; set; }
            /// <summary>
            /// Level
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-logconfiguration.html#cfn-eventsv2-eventsource-logconfiguration-level
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Level { get; set; }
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
            public dynamic Arn { get; set; }
        }

        public class PartnerEventsConfiguration : Humidifier.Base.BaseSubResource, IHavePattern
        {
            /// <summary>
            /// Pattern
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-partnereventsconfiguration.html#cfn-eventsv2-eventsource-partnereventsconfiguration-pattern
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Pattern { get; set; }
            /// <summary>
            /// OnFailureConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-partnereventsconfiguration.html#cfn-eventsv2-eventsource-partnereventsconfiguration-onfailureconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: OnFailureConfiguration
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.OnFailureConfiguration OnFailureConfiguration { get; set; }
            /// <summary>
            /// PartnerEventSourceArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-partnereventsconfiguration.html#cfn-eventsv2-eventsource-partnereventsconfiguration-partnereventsourcearn
            /// Required: True
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic PartnerEventSourceArn { get; set; }
            /// <summary>
            /// PartnerBusKmsKeyIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-partnereventsconfiguration.html#cfn-eventsv2-eventsource-partnereventsconfiguration-partnerbuskmskeyidentifier
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic PartnerBusKmsKeyIdentifier { get; set; }
        }

        public class WebhookAuthConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// StaticTokenAuthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookauthconfiguration.html#cfn-eventsv2-eventsource-webhookauthconfiguration-statictokenauthconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookStaticTokenAuthConfiguration
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.WebhookStaticTokenAuthConfiguration StaticTokenAuthConfiguration { get; set; }
            /// <summary>
            /// BasicHttpAuthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookauthconfiguration.html#cfn-eventsv2-eventsource-webhookauthconfiguration-basichttpauthconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookBasicHttpAuthConfiguration
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.WebhookBasicHttpAuthConfiguration BasicHttpAuthConfiguration { get; set; }
            /// <summary>
            /// HmacAuthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookauthconfiguration.html#cfn-eventsv2-eventsource-webhookauthconfiguration-hmacauthconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookHmacAuthConfiguration
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.WebhookHmacAuthConfiguration HmacAuthConfiguration { get; set; }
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
            public dynamic Username { get; set; }
            /// <summary>
            /// Password
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookbasichttpauthconfiguration.html#cfn-eventsv2-eventsource-webhookbasichttpauthconfiguration-password
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Password { get; set; }
        }

        public class WebhookDeduplicationConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// DeduplicationType
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookdeduplicationconfiguration.html#cfn-eventsv2-eventsource-webhookdeduplicationconfiguration-deduplicationtype
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic DeduplicationType { get; set; }
        }

        public class WebhookDetails : Humidifier.Base.BaseSubResource, IHaveSecretArn
        {
            /// <summary>
            /// WebhookUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookdetails.html#cfn-eventsv2-eventsource-webhookdetails-webhookurl
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic WebhookUrl { get; set; }
            /// <summary>
            /// SecretArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookdetails.html#cfn-eventsv2-eventsource-webhookdetails-secretarn
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SecretArn { get; set; }
        }

        public class WebhookEventsConfiguration : Humidifier.Base.BaseSubResource, IHaveRoleArn, IHaveKmsKeyIdentifier
        {
            /// <summary>
            /// KmsKeyIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-kmskeyidentifier
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic KmsKeyIdentifier { get; set; }
            /// <summary>
            /// MetadataHttpHeaders
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-metadatahttpheaders
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// PrimitiveItemType: String
            /// </summary>
            public dynamic MetadataHttpHeaders { get; set; }
            /// <summary>
            /// AuthConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-authconfiguration
            /// Required: True
            /// UpdateType: Mutable
            /// Type: WebhookAuthConfiguration
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.WebhookAuthConfiguration AuthConfiguration { get; set; }
            /// <summary>
            /// DeduplicationConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-deduplicationconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: WebhookDeduplicationConfiguration
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.WebhookDeduplicationConfiguration DeduplicationConfiguration { get; set; }
            /// <summary>
            /// LogConfiguration
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-logconfiguration
            /// Required: False
            /// UpdateType: Mutable
            /// Type: LogConfiguration
            /// </summary>
            public Humidifier.EventsV2.EventSourceTypes.LogConfiguration LogConfiguration { get; set; }
            /// <summary>
            /// RoleArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookeventsconfiguration.html#cfn-eventsv2-eventsource-webhookeventsconfiguration-rolearn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic RoleArn { get; set; }
        }

        public class WebhookHmacAuthConfiguration : Humidifier.Base.BaseSubResource, IHaveDelimiter, IHaveAlgorithm, IHaveEncoding
        {
            /// <summary>
            /// TimestampHttpHeader
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-timestamphttpheader
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TimestampHttpHeader { get; set; }
            /// <summary>
            /// TimestampPrefix
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-timestampprefix
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TimestampPrefix { get; set; }
            /// <summary>
            /// Delimiter
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-delimiter
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Delimiter { get; set; }
            /// <summary>
            /// TimestampToleranceInSeconds
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-timestamptoleranceinseconds
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public dynamic TimestampToleranceInSeconds { get; set; }
            /// <summary>
            /// SignatureHttpHeader
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-signaturehttpheader
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SignatureHttpHeader { get; set; }
            /// <summary>
            /// SignaturePrefix
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-signatureprefix
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SignaturePrefix { get; set; }
            /// <summary>
            /// Encoding
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-encoding
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Encoding { get; set; }
            /// <summary>
            /// SignedMessageComposition
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-signedmessagecomposition
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SignedMessageComposition { get; set; }
            /// <summary>
            /// SecretEncoding
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-secretencoding
            /// Required: False
            /// UpdateType: Immutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SecretEncoding { get; set; }
            /// <summary>
            /// SecretValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-secretvalue
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SecretValue { get; set; }
            /// <summary>
            /// Algorithm
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-algorithm
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Algorithm { get; set; }
            /// <summary>
            /// MessageIdHttpHeader
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookhmacauthconfiguration.html#cfn-eventsv2-eventsource-webhookhmacauthconfiguration-messageidhttpheader
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic MessageIdHttpHeader { get; set; }
        }

        public class WebhookStaticTokenAuthConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// TokenHttpHeader
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookstatictokenauthconfiguration.html#cfn-eventsv2-eventsource-webhookstatictokenauthconfiguration-tokenhttpheader
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TokenHttpHeader { get; set; }
            /// <summary>
            /// SecretValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-eventsv2-eventsource-webhookstatictokenauthconfiguration.html#cfn-eventsv2-eventsource-webhookstatictokenauthconfiguration-secretvalue
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SecretValue { get; set; }
        }
    }
}