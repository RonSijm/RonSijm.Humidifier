namespace Humidifier.CredentialBroker
{
    using global::System.Collections.Generic;
    using CredentialProviderPoolTypes;

    public class CredentialProviderPool : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveTags, IHaveCredentialBrokerCredentialProviderPoolTypesEncryptionConfigurationEncryptionConfiguration, IHaveCredentialBrokerCredentialProviderPoolTypesIdentityCenterConfigurationIdentityCenterConfiguration, IHaveName
    {
        public class Attributes
        {
            public static string Status =  "Status" ;
            public static string IdentityCenterApplicationArn =  "IdentityCenterApplicationArn" ;
            public static string CredentialProviderPoolArn =  "CredentialProviderPoolArn" ;
            public static string CreatedAt =  "CreatedAt" ;
            public static string UpdatedAt =  "UpdatedAt" ;
            public static string CredentialProviderPoolIdentifier =  "CredentialProviderPoolIdentifier" ;
        }

        public override string AWSTypeName { get => AWS.CredentialBroker.CredentialProviderPool; }
        /// <summary>
        /// EncryptionConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-credentialbroker-credentialproviderpool.html#cfn-credentialbroker-credentialproviderpool-encryptionconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: EncryptionConfiguration
        /// </summary>
        public Union<Humidifier.CredentialBroker.CredentialProviderPoolTypes.EncryptionConfiguration, BaseFunction>? EncryptionConfiguration { get; set; }
        /// <summary>
        /// IdentityCenterConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-credentialbroker-credentialproviderpool.html#cfn-credentialbroker-credentialproviderpool-identitycenterconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: IdentityCenterConfiguration
        /// </summary>
        public Union<Humidifier.CredentialBroker.CredentialProviderPoolTypes.IdentityCenterConfiguration, BaseFunction>? IdentityCenterConfiguration { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-credentialbroker-credentialproviderpool.html#cfn-credentialbroker-credentialproviderpool-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
        public Union<string, BaseFunction>? Name { get => GivenName; set => GivenName = value; }
    }

    namespace CredentialProviderPoolTypes
    {
        public class CustomerManagedEncryption : Humidifier.Base.BaseSubResource, IHaveKmsKeyIdentifier
        {
            /// <summary>
            /// KmsKeyIdentifier
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialproviderpool-customermanagedencryption.html#cfn-credentialbroker-credentialproviderpool-customermanagedencryption-kmskeyidentifier
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? KmsKeyIdentifier { get; set; }
        }

        public class EncryptionConfiguration : Humidifier.Base.BaseSubResource, IHaveServiceManaged_Json, IHaveCredentialBrokerCredentialProviderPoolTypesCustomerManagedEncryptionCustomerManaged
        {
            /// <summary>
            /// ServiceManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialproviderpool-encryptionconfiguration.html#cfn-credentialbroker-credentialproviderpool-encryptionconfiguration-servicemanaged
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public Union<object, BaseFunction>? ServiceManaged { get; set; }
            /// <summary>
            /// CustomerManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialproviderpool-encryptionconfiguration.html#cfn-credentialbroker-credentialproviderpool-encryptionconfiguration-customermanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomerManagedEncryption
            /// </summary>
            public Union<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption, BaseFunction>? CustomerManaged { get; set; }
        }

        public class IdentityCenterConfiguration : Humidifier.Base.BaseSubResource, IHaveIdcInstanceArn
        {
            /// <summary>
            /// IdcInstanceArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialproviderpool-identitycenterconfiguration.html#cfn-credentialbroker-credentialproviderpool-identitycenterconfiguration-idcinstancearn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? IdcInstanceArn { get; set; }
        }
    }
}