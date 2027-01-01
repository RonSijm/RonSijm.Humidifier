namespace Humidifier.IAM
{
    using global::System.Collections.Generic;
    using WorkloadIdentityProviderTypes;

    public class WorkloadIdentityProvider : Humidifier.Base.BaseResource, IHaveTags, IHaveProviderName, IHaveIAMWorkloadIdentityProviderTypesOutboundSignersOutboundSigners, IHaveDescription, IHaveScheme_Json, IHaveResourceScope, IHaveWorkloadIdentityDomain, IHavePolicyDocument_Json
    {
        public class Attributes
        {
            public static string ProviderId =  "ProviderId" ;
            public static string Verifiers =  "Verifiers" ;
            public static string Arn =  "Arn" ;
        }

        public override string AWSTypeName { get => AWS.IAM.WorkloadIdentityProvider; }
        /// <summary>
        /// ProviderName
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-providername
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? ProviderName { get; set; }
        /// <summary>
        /// OutboundSigners
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-outboundsigners
        /// Required: False
        /// UpdateType: Mutable
        /// Type: OutboundSigners
        /// </summary>
        public Union<Humidifier.IAM.WorkloadIdentityProviderTypes.OutboundSigners, BaseFunction>? OutboundSigners { get; set; }
        /// <summary>
        /// Description
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-description
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? Description { get; set; }

        /// <summary>
        /// Scheme
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-scheme
        /// Required: True
        /// UpdateType: Immutable
        /// PrimitiveType: Json
        /// </summary>
        [Required]
        public Union<object, BaseFunction>? Scheme { get; set; }
        /// <summary>
        /// ResourceScope
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-resourcescope
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? ResourceScope { get; set; }
        /// <summary>
        /// WorkloadIdentityDomain
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-workloadidentitydomain
        /// Required: False
        /// UpdateType: Immutable
        /// PrimitiveType: String
        /// </summary>
        public Union<string, BaseFunction>? WorkloadIdentityDomain { get; set; }
        /// <summary>
        /// PolicyDocument
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-policydocument
        /// Required: False
        /// UpdateType: Mutable
        /// PrimitiveType: Json
        /// </summary>
        public Union<object, BaseFunction>? PolicyDocument { get; set; }
        /// <summary>
        /// Tags
        /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-resource-iam-workloadidentityprovider.html#cfn-iam-workloadidentityprovider-tags
        /// Required: False
        /// UpdateType: Mutable
        /// Type: List
        /// ItemType: Tag
        /// </summary>
        public Union<IReadOnlyList<Humidifier.Tag>, IReadOnlyList<Union<Humidifier.Tag, BaseFunction>>, BaseFunction>? Tags { get; set; }
    }

    namespace WorkloadIdentityProviderTypes
    {
        public class JwtVerifier : Humidifier.Base.BaseSubResource, IHaveJwksUri, IHaveOidcIssuerUri, IHaveOidcDiscoveryUri
        {
            /// <summary>
            /// JwksUri
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-jwtverifier.html#cfn-iam-workloadidentityprovider-jwtverifier-jwksuri
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? JwksUri { get; set; }
            /// <summary>
            /// OidcIssuerUri
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-jwtverifier.html#cfn-iam-workloadidentityprovider-jwtverifier-oidcissueruri
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? OidcIssuerUri { get; set; }
            /// <summary>
            /// OidcDiscoveryUri
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-jwtverifier.html#cfn-iam-workloadidentityprovider-jwtverifier-oidcdiscoveryuri
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? OidcDiscoveryUri { get; set; }
        }

        public class OutboundSigners : Humidifier.Base.BaseSubResource, IHaveIAMWorkloadIdentityProviderTypesX509X509
        {
            /// <summary>
            /// X509
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-outboundsigners.html#cfn-iam-workloadidentityprovider-outboundsigners-x509
            /// Required: False
            /// UpdateType: Mutable
            /// Type: X509
            /// </summary>
            public Union<Humidifier.IAM.WorkloadIdentityProviderTypes.X509, BaseFunction>? X509 { get; set; }
        }

        public class Verifiers : Humidifier.Base.BaseSubResource, IHaveIAMWorkloadIdentityProviderTypesJwtVerifierJWT, IHaveIAMWorkloadIdentityProviderTypesX509VerifierX509
        {
            /// <summary>
            /// JWT
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-verifiers.html#cfn-iam-workloadidentityprovider-verifiers-jwt
            /// Required: False
            /// UpdateType: Mutable
            /// Type: JwtVerifier
            /// </summary>
            public Union<Humidifier.IAM.WorkloadIdentityProviderTypes.JwtVerifier, BaseFunction>? JWT { get; set; }
            /// <summary>
            /// X509
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-verifiers.html#cfn-iam-workloadidentityprovider-verifiers-x509
            /// Required: False
            /// UpdateType: Mutable
            /// Type: X509Verifier
            /// </summary>
            public Union<Humidifier.IAM.WorkloadIdentityProviderTypes.X509Verifier, BaseFunction>? X509 { get; set; }
        }

        public class X509 : Humidifier.Base.BaseSubResource, IHaveListOfIAMWorkloadIdentityProviderTypesX509SignerSigners, IHaveEnabled_Boolean
        {
            /// <summary>
            /// Signers
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509.html#cfn-iam-workloadidentityprovider-x509-signers
            /// Required: True
            /// UpdateType: Mutable
            /// Type: List
            /// ItemType: X509Signer
            /// </summary>
            public Union<IReadOnlyList<Humidifier.IAM.WorkloadIdentityProviderTypes.X509Signer>, IReadOnlyList<Union<Humidifier.IAM.WorkloadIdentityProviderTypes.X509Signer, BaseFunction>>, BaseFunction>? Signers { get; set; }
            /// <summary>
            /// Enabled
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509.html#cfn-iam-workloadidentityprovider-x509-enabled
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Boolean
            /// </summary>
            public Union<bool, BaseFunction>? Enabled { get; set; }
        }

        public class X509Signer : Humidifier.Base.BaseSubResource, IHaveAccountId, IHaveSigningDelayInHours_Integer, IHaveCertificateAuthorityId, IHaveKeyAlgorithm
        {
            /// <summary>
            /// AccountId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509signer.html#cfn-iam-workloadidentityprovider-x509signer-accountid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? AccountId { get; set; }
            /// <summary>
            /// SigningDelayInHours
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509signer.html#cfn-iam-workloadidentityprovider-x509signer-signingdelayinhours
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: Integer
            /// </summary>
            public Union<int, BaseFunction>? SigningDelayInHours { get; set; }
            /// <summary>
            /// CertificateAuthorityId
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509signer.html#cfn-iam-workloadidentityprovider-x509signer-certificateauthorityid
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? CertificateAuthorityId { get; set; }
            /// <summary>
            /// KeyAlgorithm
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509signer.html#cfn-iam-workloadidentityprovider-x509signer-keyalgorithm
            /// Required: False
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? KeyAlgorithm { get; set; }
        }

        public class X509Verifier : Humidifier.Base.BaseSubResource, IHaveBundleEndpointUrl
        {
            /// <summary>
            /// BundleEndpointUrl
            /// http://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/aws-properties-iam-workloadidentityprovider-x509verifier.html#cfn-iam-workloadidentityprovider-x509verifier-bundleendpointurl
            /// Required: True
            /// UpdateType: Mutable
            /// PrimitiveType: String
            /// </summary>
            public Union<string, BaseFunction>? BundleEndpointUrl { get; set; }
        }
    }
}