namespace Humidifier.CredentialBroker
{
    using global::System.Collections.Generic;
    using CredentialProviderPoolTypes;

    public class CredentialProviderPool : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags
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
        public Humidifier.CredentialBroker.CredentialProviderPoolTypes.EncryptionConfiguration EncryptionConfiguration { get; set; }
        /// <summary>
        /// IdentityCenterConfiguration
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-credentialbroker-credentialproviderpool.html#cfn-credentialbroker-credentialproviderpool-identitycenterconfiguration
        /// Required: False
        /// UpdateType: Mutable
        /// Type: IdentityCenterConfiguration
        /// </summary>
        public Humidifier.CredentialBroker.CredentialProviderPoolTypes.IdentityCenterConfiguration IdentityCenterConfiguration { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-credentialbroker-credentialproviderpool.html#cfn-credentialbroker-credentialproviderpool-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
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
            public dynamic KmsKeyIdentifier { get; set; }
        }

        public class EncryptionConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// ServiceManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialproviderpool-encryptionconfiguration.html#cfn-credentialbroker-credentialproviderpool-encryptionconfiguration-servicemanaged
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Json
            /// </summary>
            public dynamic ServiceManaged { get; set; }
            /// <summary>
            /// CustomerManaged
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialproviderpool-encryptionconfiguration.html#cfn-credentialbroker-credentialproviderpool-encryptionconfiguration-customermanaged
            /// Required: False
            /// UpdateType: Mutable
            /// Type: CustomerManagedEncryption
            /// </summary>
            public Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption CustomerManaged { get; set; }
        }

        public class IdentityCenterConfiguration : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// IdcInstanceArn
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-credentialbroker-credentialproviderpool-identitycenterconfiguration.html#cfn-credentialbroker-credentialproviderpool-identitycenterconfiguration-idcinstancearn
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic IdcInstanceArn { get; set; }
        }
    }
}