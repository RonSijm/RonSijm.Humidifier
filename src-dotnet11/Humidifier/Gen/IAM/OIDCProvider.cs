namespace Humidifier.IAM
{
    using global::System.Collections.Generic;
    using OIDCProviderTypes;

    public class OIDCProvider : Humidifier.Base.BaseResource, IHaveTags, IHaveStringListOfClientIdList, IHaveIdentityCenterInstanceArn, IHaveStringListOfThumbprintList, IHaveIAMOIDCProviderTypesContextProviderContextProvider, IHaveUrl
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
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? ClientIdList { get; set; }
        /// <summary>
        /// IdentityCenterInstanceArn
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-oidcprovider.html#cfn-iam-oidcprovider-identitycenterinstancearn
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? IdentityCenterInstanceArn { get; set; }
        /// <summary>
        /// ThumbprintList
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-oidcprovider.html#cfn-iam-oidcprovider-thumbprintlist
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? ThumbprintList { get; set; }
        /// <summary>
        /// ContextProvider
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-oidcprovider.html#cfn-iam-oidcprovider-contextprovider
        /// Required: False
        /// UpdateType: Mutable
        /// Type: ContextProvider
        /// </summary>
        public Union<Humidifier.IAM.OIDCProviderTypes.ContextProvider, BaseFunction>? ContextProvider { get; set; }
        /// <summary>
        /// Url
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-oidcprovider.html#cfn-iam-oidcprovider-url
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Url { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-oidcprovider.html#cfn-iam-oidcprovider-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace OIDCProviderTypes
    {
        public class ContextProvider : Humidifier.Base.BaseSubResource, IHaveSubjectTypeSourceKey, IHaveSubjectTypeValue, IHaveSubjectSourceKey, IHaveListOfIAMOIDCProviderTypesContextProviderKeyDefinitionKeyDefinitionList
        {
            /// <summary>
            /// SubjectTypeSourceKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextprovider.html#cfn-iam-oidcprovider-contextprovider-subjecttypesourcekey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SubjectTypeSourceKey { get; set; }
            /// <summary>
            /// SubjectTypeValue
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextprovider.html#cfn-iam-oidcprovider-contextprovider-subjecttypevalue
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SubjectTypeValue { get; set; }
            /// <summary>
            /// SubjectSourceKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextprovider.html#cfn-iam-oidcprovider-contextprovider-subjectsourcekey
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SubjectSourceKey { get; set; }
            /// <summary>
            /// KeyDefinitionList
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextprovider.html#cfn-iam-oidcprovider-contextprovider-keydefinitionlist
            /// Required: False
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: ContextProviderKeyDefinition
            /// </summary>
            public Union<IReadOnlyList<Humidifier.IAM.OIDCProviderTypes.ContextProviderKeyDefinition>, IReadOnlyList<Union<Humidifier.IAM.OIDCProviderTypes.ContextProviderKeyDefinition, BaseFunction>>, BaseFunction>? KeyDefinitionList { get; set; }
        }

        public class ContextProviderKeyDefinition : Humidifier.Base.BaseSubResource, IHaveSourceKey, IHaveTargetKey
        {
            /// <summary>
            /// SourceKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextproviderkeydefinition.html#cfn-iam-oidcprovider-contextproviderkeydefinition-sourcekey
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? SourceKey { get; set; }
            /// <summary>
            /// TargetKey
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-oidcprovider-contextproviderkeydefinition.html#cfn-iam-oidcprovider-contextproviderkeydefinition-targetkey
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? TargetKey { get; set; }
        }
    }
}