namespace Humidifier.IAM
{
    using global::System.Collections.Generic;
    using SAMLProviderTypes;

    public class SAMLProvider : Humidifier.Base.BaseResource, IHaveImpliedResourceName, IHaveName, IHaveTags, IHaveIdentityCenterInstanceArn, IHaveSamlMetadataDocument
    {
        public class Attributes
        {
            public static string IdentityStoreArn =  "IdentityStoreArn" ;
            public static string Arn =  "Arn" ;
            public static string SamlProviderUUID =  "SamlProviderUUID" ;
        }

        public override string AWSTypeName { get => AWS.IAM.SAMLProvider; }
        /// <summary>
        /// AddPrivateKey
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-samlprovider.html#cfn-iam-samlprovider-addprivatekey
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic AddPrivateKey { get; set; }
        /// <summary>
        /// IdentityCenterInstanceArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-samlprovider.html#cfn-iam-samlprovider-identitycenterinstancearn
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic IdentityCenterInstanceArn { get; set; }
        /// <summary>
        /// RemovePrivateKey
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-samlprovider.html#cfn-iam-samlprovider-removeprivatekey
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic RemovePrivateKey { get; set; }
        /// <summary>
        /// AssertionEncryptionMode
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-samlprovider.html#cfn-iam-samlprovider-assertionencryptionmode
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic AssertionEncryptionMode { get; set; }
        /// <summary>
        /// SamlMetadataDocument
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-samlprovider.html#cfn-iam-samlprovider-samlmetadatadocument
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic SamlMetadataDocument { get; set; }
        /// <summary>
        /// ContextProvider
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-samlprovider.html#cfn-iam-samlprovider-contextprovider
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ContextProvider
        /// </summary>
        public Humidifier.IAM.SAMLProviderTypes.ContextProvider ContextProvider { get; set; }
        /// <summary>
        /// PrivateKeyList
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-samlprovider.html#cfn-iam-samlprovider-privatekeylist
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: SAMLPrivateKey
        /// </summary>
        public List<Humidifier.IAM.SAMLProviderTypes.SAMLPrivateKey> PrivateKeyList { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-samlprovider.html#cfn-iam-samlprovider-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
        public dynamic Name { get => GivenName; set => GivenName = value; }
    }

    namespace SAMLProviderTypes
    {
        public class ContextProvider : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// SubjectTypeSourceKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-samlprovider-contextprovider.html#cfn-iam-samlprovider-contextprovider-subjecttypesourcekey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SubjectTypeSourceKey { get; set; }
            /// <summary>
            /// SubjectTypeValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-samlprovider-contextprovider.html#cfn-iam-samlprovider-contextprovider-subjecttypevalue
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SubjectTypeValue { get; set; }
            /// <summary>
            /// SubjectSourceKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-samlprovider-contextprovider.html#cfn-iam-samlprovider-contextprovider-subjectsourcekey
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SubjectSourceKey { get; set; }
            /// <summary>
            /// KeyDefinitionList
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-samlprovider-contextprovider.html#cfn-iam-samlprovider-contextprovider-keydefinitionlist
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: ContextProviderKeyDefinition
            /// </summary>
            public List<Humidifier.IAM.SAMLProviderTypes.ContextProviderKeyDefinition> KeyDefinitionList { get; set; }
        }

        public class ContextProviderKeyDefinition : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// SourceKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-samlprovider-contextproviderkeydefinition.html#cfn-iam-samlprovider-contextproviderkeydefinition-sourcekey
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SourceKey { get; set; }
            /// <summary>
            /// TargetKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-samlprovider-contextproviderkeydefinition.html#cfn-iam-samlprovider-contextproviderkeydefinition-targetkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TargetKey { get; set; }
        }

        public class SAMLPrivateKey : Humidifier.Base.BaseSubResource, IHaveKeyId
        {
            /// <summary>
            /// KeyId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-samlprovider-samlprivatekey.html#cfn-iam-samlprovider-samlprivatekey-keyid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic KeyId { get; set; }
            /// <summary>
            /// Timestamp
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-samlprovider-samlprivatekey.html#cfn-iam-samlprovider-samlprivatekey-timestamp
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic Timestamp { get; set; }
        }
    }
}