namespace Humidifier.Cognito
{
    using global::System.Collections.Generic;
    using UserPoolIdentityProviderTypes;

    public class UserPoolIdentityProvider : Humidifier.Base.BaseResource, IHaveProviderName, IHaveUserPoolId, IHaveStringDictionaryOfAttributeMapping, IHaveCognitoUserPoolIdentityProviderTypesAcrMappingAcrMapping, IHaveStringDictionaryOfProviderDetails, IHaveProviderType, IHaveStringListOfIdpIdentifiers
    {
        public override string AWSTypeName { get => AWS.Cognito.UserPoolIdentityProvider; }

        /// <summary>
        /// ProviderName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-userpoolidentityprovider.html#cfn-cognito-userpoolidentityprovider-providername
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ProviderName { get; set; }

        /// <summary>
        /// UserPoolId
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-userpoolidentityprovider.html#cfn-cognito-userpoolidentityprovider-userpoolid
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? UserPoolId { get; set; }
        /// <summary>
        /// AttributeMapping
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-userpoolidentityprovider.html#cfn-cognito-userpoolidentityprovider-attributemapping
        /// Required: False
        /// UpdateType: Mutable
        /// Type: Map
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyDictionary<string, string>, IReadOnlyDictionary<string, Union<string, BaseFunction>>, BaseFunction>? AttributeMapping { get; set; }
        /// <summary>
        /// AcrMapping
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-userpoolidentityprovider.html#cfn-cognito-userpoolidentityprovider-acrmapping
        /// Required: False
        /// UpdateType: Mutable
        /// Type: AcrMapping
        /// </summary>
        public Union<Humidifier.Cognito.UserPoolIdentityProviderTypes.AcrMapping, BaseFunction>? AcrMapping { get; set; }

        /// <summary>
        /// ProviderDetails
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-userpoolidentityprovider.html#cfn-cognito-userpoolidentityprovider-providerdetails
        /// Required: True
        /// UpdateType: Mutable
        /// Type: Map
        /// PrimitiveItemType: String
        /// </summary>
        [Required]
        public Union<IReadOnlyDictionary<string, string>, IReadOnlyDictionary<string, Union<string, BaseFunction>>, BaseFunction>? ProviderDetails { get; set; }

        /// <summary>
        /// ProviderType
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-userpoolidentityprovider.html#cfn-cognito-userpoolidentityprovider-providertype
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        [Required]
        public Union<string, BaseFunction>? ProviderType { get; set; }
        /// <summary>
        /// IdpIdentifiers
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-cognito-userpoolidentityprovider.html#cfn-cognito-userpoolidentityprovider-idpidentifiers
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// PrimitiveItemType: String
        /// </summary>
        public Union<IReadOnlyList<string>, IReadOnlyList<Union<string, BaseFunction>>, BaseFunction>? IdpIdentifiers { get; set; }
    }

    namespace UserPoolIdentityProviderTypes
    {
        public class AcrMapping : Humidifier.Base.BaseSubResource, IHaveLevel4, IHaveLevel2, IHaveLevel3, IHaveLevel1
        {
            /// <summary>
            /// Level4
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cognito-userpoolidentityprovider-acrmapping.html#cfn-cognito-userpoolidentityprovider-acrmapping-level4
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Level4 { get; set; }
            /// <summary>
            /// Level2
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cognito-userpoolidentityprovider-acrmapping.html#cfn-cognito-userpoolidentityprovider-acrmapping-level2
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Level2 { get; set; }
            /// <summary>
            /// Level3
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cognito-userpoolidentityprovider-acrmapping.html#cfn-cognito-userpoolidentityprovider-acrmapping-level3
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Level3 { get; set; }
            /// <summary>
            /// Level1
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-cognito-userpoolidentityprovider-acrmapping.html#cfn-cognito-userpoolidentityprovider-acrmapping-level1
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? Level1 { get; set; }
        }
    }
}