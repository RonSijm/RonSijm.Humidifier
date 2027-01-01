namespace Humidifier.IAM
{
    using global::System.Collections.Generic;
    using OIDCProviderTypes;

    public class OIDCProvider : Humidifier.Base.BaseResource, IHaveTags, IHaveUrl, IHaveIdentityCenterInstanceArn
    {
        public class Attributes
        {
            public static string IdentityStoreArn =  "IdentityStoreArn" ;
            public static string Arn =  "Arn" ;
        }

        public override string AWSTypeName { get => AWS.IAM.OIDCProvider; }
        /// <summary>
        /// ClientIdList
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-oidcprovider.html#cfn-iam-oidcprovider-clientidlist
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public dynamic ClientIdList { get; set; }
        /// <summary>
        /// IdentityCenterInstanceArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-oidcprovider.html#cfn-iam-oidcprovider-identitycenterinstancearn
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic IdentityCenterInstanceArn { get; set; }
        /// <summary>
        /// ThumbprintList
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-oidcprovider.html#cfn-iam-oidcprovider-thumbprintlist
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public dynamic ThumbprintList { get; set; }
        /// <summary>
        /// ContextProvider
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-oidcprovider.html#cfn-iam-oidcprovider-contextprovider
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ContextProvider
        /// </summary>
        public Humidifier.IAM.OIDCProviderTypes.ContextProvider ContextProvider { get; set; }
        /// <summary>
        /// Url
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-oidcprovider.html#cfn-iam-oidcprovider-url
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public dynamic Url { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-oidcprovider.html#cfn-iam-oidcprovider-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public List<Humidifier.Tag> Tags { get; set; }
    }

    namespace OIDCProviderTypes
    {
        public class ContextProvider : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// SubjectTypeSourceKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextprovider.html#cfn-iam-oidcprovider-contextprovider-subjecttypesourcekey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SubjectTypeSourceKey { get; set; }
            /// <summary>
            /// SubjectTypeValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextprovider.html#cfn-iam-oidcprovider-contextprovider-subjecttypevalue
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SubjectTypeValue { get; set; }
            /// <summary>
            /// SubjectSourceKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextprovider.html#cfn-iam-oidcprovider-contextprovider-subjectsourcekey
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SubjectSourceKey { get; set; }
            /// <summary>
            /// KeyDefinitionList
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextprovider.html#cfn-iam-oidcprovider-contextprovider-keydefinitionlist
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: ContextProviderKeyDefinition
            /// </summary>
            public List<Humidifier.IAM.OIDCProviderTypes.ContextProviderKeyDefinition> KeyDefinitionList { get; set; }
        }

        public class ContextProviderKeyDefinition : Humidifier.Base.BaseSubResource
        {
            /// <summary>
            /// SourceKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextproviderkeydefinition.html#cfn-iam-oidcprovider-contextproviderkeydefinition-sourcekey
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic SourceKey { get; set; }
            /// <summary>
            /// TargetKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextproviderkeydefinition.html#cfn-iam-oidcprovider-contextproviderkeydefinition-targetkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public dynamic TargetKey { get; set; }
        }
    }
}